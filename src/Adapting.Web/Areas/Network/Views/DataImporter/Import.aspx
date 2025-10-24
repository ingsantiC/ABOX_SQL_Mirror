<%@ Import Namespace="System.Web.Helpers" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>

<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master"
    AutoEventWireup="true" Inherits="System.Web.Mvc.ViewPage<Adapting.Network.Models.ImportModel>" %>

<asp:Content ID="ContentHeader" ContentPlaceHolderID="Head" runat="server">
<script type="text/javascript">

    $(document).ready(function () {
        document.getElementById("import").style.display = "None";
       
        var numReload = 1;
        var json = JSON.parse('[\"aboxreport\",\"container\",\"casefolderelement\",\"folder\",\"document\",\"documenttype\",\"casefolder\",\"casefoldertype\",\"keyword\",\"documentcompressed\",\"masterlist\",\"foldercompressed\",\"savedsearch\",\"actionmenuentry\",\"field\",\"organization\",\"aclcacheentry\",\"file\"]');
        var ajaxEntities = JSON.parse('<%= Json.Encode(Model.AjaxEntities.Select(x=> x.Key).ToList())%>');
            console.log(ajaxEntities);
            console.log(json)
            function isAjaxImport() {
                return $.inArray($("#entity").val(), ajaxEntities) != -1;
            }

            $('.ajaxFields').prop('hidden', !isAjaxImport());

        function Import(init, batchSize, data, complete, isFirst = false) {
                if (!complete) {
                    $('#init').val(init);
                    $('#batchSize').val(batchSize);
                    if (isFirst) {
                        $('#isFirst').val('true');
                    } else {
                        $('#isFirst').val('false');
                    }

                    var formData = new FormData(data[0]);
                    var IsSuccess = true;
                    formData.append('IsSuccess', IsSuccess.toString());
                    //formData.append("init", init);
                    console.log(formData);
                    $.ajax({
                        url: AppConfig.baseUrl + 'Core/DataImporter/Import',
                        dataType: 'json',
                        type: 'POST',
                        data: formData,
                        timeout: 300000,
                        //async: false,
                        success: function (value) {
                            numReload = 1;
                            MessageAndValidate(value.message, value.final, $('#isTest').val());
                            Import(value.initial, value.batchSizeValue, data, value.final);
                            ValidateImport(value.IsSuccess);
                        },
                        error: function (x, t, m) {
                            if (numReload < 120) {
                                $("#resultMessages").append("<p style='color:red'>" + (new Date()).toLocaleString() + "Recarga #" + numReload + " (" + m + ")</p>");
                                numReload++;
                                if (numReload > 15) {
                                    setTimeout(function () { Import(init, batchSize, data, false); }, 300000);
                                } else {
                                    Import(init, batchSize, data, false);
                                }
                            } else {
                                $("#resultMessages").append("<p>" + (new Date()).toLocaleString() + "Fin Recarga #" + numReload + "</p>");

                            }
                        },
                        cache: false,
                        contentType: false,
                        processData: false
                    });
                }
            }

            $("#validateImport").click(function (event) {
                //event.preventDefault();
                document.getElementById("import").style.display = "none";
                $('#validateImport').val('Validando...');
                $('#validateImport').prop('disabled', true);
                $('#resultMessages').html("");
                $('#isTest').val('true');
                $("form#form").submit();
                //return false;
            });

            $("#import").click(function (event) {
                //event.preventDefault();
                $('#import').val('Importando...');
                $('#import').prop('disabled', true);
                $('#resultMessages').html("");
                $('#isTest').val('false');
                $("form#form").submit();
                //return false;
            });

        $("form#form").submit(function () {
                if (isAjaxImport()) {
                    Import($('#init').val(), $('#batchSize').val(), $(this), false, true);
                    return false;
                } else {
                    return true;
                }
            });

            $("#entity").change(function () {
                $('#resultMessages').html("");
                document.getElementById("import").style.display = "none";
                $('.ajaxFields').prop('hidden', !isAjaxImport());

                if ($(this).val() == "casefolder") {
                    $('#updateClosedField').prop('hidden', false);
                } else {
                    $('#updateClosedField').prop('hidden', true);
                }

                if ($("#entity").val() == "basecontact") {
                    document.getElementById("import").style.display = "none";
                    document.getElementById("showOverwrite").style.display = "none";
                }
                else {
                    document.getElementById("showOverwrite").style.display = "";
                }

            });

            <% if (Model.Entity != null && !Model.Entity.Name.IsNullOrEmpty() && Model.Entity.Name.ToLower() == "casefolder")
                { %>
                    $('#updateClosedField').prop('hidden', false);
             <% }%> 

            if ($("#entity").val() == "basecontact") {
                document.getElementById("import").style.display = "none";
                document.getElementById("showOverwrite").style.display = "none";
            }
            else {
                document.getElementById("showOverwrite").style.display = "";
            }

    });

    function ValidateImport(IsSuccess) {
        if (IsSuccess) {

            document.getElementById("import").style.display = "";
        }
    }

    function MessageAndValidate(message, last, test) {

        if (!$('#import').is(':disabled') || !$('#validateImport').is(':disabled')) {
            $('#import').prop('disabled', true);
            $('#validateImport').prop('disabled', true);

            if (test) {
                $('#validateImport').val('Validando...');
            } else {
                $('#import').val('Importando...');
            }
        }

        $("#resultMessages").append(message);

        if (last) {
            $('#validateImport').prop('disabled', false);
            $('#validateImport').val('Validar Importación');
            $('#import').prop('disabled', false);
            $('#import').val('Importar');
        }
    };


</script>
</asp:Content>
<asp:Content ID="ContentViewUser" ContentPlaceHolderID="MainContent" runat="server">
    <%
        using (Html.BeginForm("Import", "DataImporter", FormMethod.Post, new { Id = "form", name = "form", enctype = "multipart/form-data" }))
        {

%>
    <%= Html.Hidden("selected") %>
    <%= Html.Hidden("isTest", "false") %>
    <%= Html.Hidden("isFirst", "false") %>
    <div>
     <div id="Filtros">
        <fieldset id="Filtroscampos1">
            <table id="filterTable" class="grid">
                <tbody>
                    <tr>
                        <td class="tcolumna1">
                            <label for="filterString">
                                <%= Html.Resource("Core, Entity") %></label>
                        </td>
                        <td class="tcolumna2">
                            <% if (Model.Entity == null)
                               { %>
                            <%= Html.DropDownList("entity",
                                    new SelectList(Model.Entities, "Key", "Value",
                                        Model.Entity != null ? Model.Entity.Name : string.Empty),
                                    Html.Resource("Core, SelectEntityF", Html.Resource("Core, Entity"))) %>
                            <% } else{%>
                                 <%= Model.Entities[Model.Entity.Name.ToLower()] %>
                                <%=Html.Hidden("entity", Model.Entity.Name) %>
                            <% }%>
                            <%= Html.ValidationMessage("entity") %>
                        </td>
                    </tr>
                    <tr id="showOverwrite">
                        <td class="tcolumna1">
                            <%= Html.Resource("Core, Overwrite") %>:
                        </td>
                        <td class="tcolumna2">
                            <%= Html.CheckBox("overwrite", Model.Overwrite) %>
                            <%= Html.HelpTooltip("ImportEntitiesOverwrite", 0) %>
                        </td>
                    </tr>
                    <tr id="updateClosedField" hidden="true">
                          <td class="tcolumna1">
                             <%= Html.Resource("Core, UpdateClosed") %>:
                          </td>
                          <td class="tcolumna2">
                             <%= Html.CheckBox("updateClosed", Model.UpdateClosed) %>
                             <%= Html.HelpTooltip("UpdateClosedCasefolder", 0) %>
                           </td>      
                     </tr>                                                                                
                     <tr>
                        <td class="tcolumna1">
                            <%= Html.Resource("Core, XmlFile") %>:
                        </td>
                        <td class="tcolumna2">
                            <input id="xmlFile" type="file" size="70" name="xmlFile" />
                            <%= Html.ValidationMessage("xmlFile") %>
                        </td>
                    </tr>
                    <tr class="ajaxFields" hidden="true">
                        <td class="tcolumna1">
                            <%= Html.Resource("Core, StartsWith") %>:
                        </td>
                        <td class="tcolumna2">
                            <input id="init" type="number" size="5" name="init" value="1" />
                        </td>
                    </tr>
                    <tr class="ajaxFields" hidden="true">
                        <td class="tcolumna1">
                            <%= Html.Resource("Core, ElementsByBatch") %>:
                        </td>
                        <td class="tcolumna2">
                            <%=Html.TextBox("batchSize", Model.batchSizeImport, new{type="number", size="5"}) %>
                        </td>
                    </tr>
                    <tr class="ajaxFields" hidden="true">
                        <td class="tcolumna1">
                            <%= Html.Resource("Core, FileName") %> (Data/Import/):
                        </td>
                        <td class="tcolumna2">
                            <input id="xmlPath" type="text" size="70" name="xmlPath" />
                        </td>
                    </tr>
                </tbody>
            </table>
             <%=Html.SubmitButton("validateImport", Html.Resource("Core, ValidateImportation"))%> &nbsp;
            <%= Html.SubmitButton("import", Html.Resource("Core, Import")) %>            
            
          </fieldset>
        </div>        
    </div>
    <% } %>
    <br /><br />
        <ul id="resultMessages">
        <% if (Model.ResultMessages != null && Model.ResultMessages.Count > 0)
           {
               foreach (var message in Model.ResultMessages)
               { %>
            <li><%= message %></li>
             <% }
           } %>
        </ul>
</asp:Content>

