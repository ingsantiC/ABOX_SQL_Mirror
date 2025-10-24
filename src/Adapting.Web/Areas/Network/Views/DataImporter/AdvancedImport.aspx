<%@ Import Namespace="System.Web.Helpers" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="Adapting.Document.Helpers" %>

<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master"
    AutoEventWireup="true" Inherits="System.Web.Mvc.ViewPage<Adapting.Network.Models.AdvancedImportModel>" %>

<asp:Content ID="ContentHeader" ContentPlaceHolderID="Head" runat="server">
 <script type="text/javascript" src="<%=Url.Content("~/Content/Javascript/PopupRebuildDocumentLib.js")%>"></script>  
<script type="text/javascript">

    $(document).ready(function () {

        var numReload = 1;

        var ajaxEntities = JSON.parse('<%= Json.Encode(Model.AjaxEntities.Select(x=> x.Key).ToList())%>');

            function isAjaxAdvancedImport() {
                return $.inArray($("#entity").val(), ajaxEntities) != -1;
            }

            $('.ajaxFields').prop('hidden', !isAjaxAdvancedImport());

            function AdvancedImport(init, batchSize, data, complete, LastId, LastImportId) {
                if (!complete) {
                    $('#init').val(init);
                    $('#batchSize').val(batchSize);
                    $('#LastId').val(LastId);
                    $('#LastImportId').val(LastImportId);
                    var formData = new FormData(data[0]);
                    $.ajax({
                        url: AppConfig.baseUrl + 'Core/DataImporter/AdvancedImport',
                        dataType: 'json',
                        type: 'POST',
                        data: formData,
                        timeout: 300000,
                        //async: false,
                        success: function (value) {
                            numReload = 1;
                            MessageAndValidate(value.message, value.final, $('#isTest').val());
                            AdvancedImport(value.initial, value.batchSizeValue, data, value.final, value.LastId, value.LastImportId);
                        },
                        error: function (x, t, m) {
                            if (numReload < 120) {
                                $("#resultMessages").append("<p>" + (new Date()).toLocaleString() + "Recarga #" + numReload + " (" + x.status +" - " +t+ " - " +")</p>");
                                numReload++;
                                if (numReload > 15) {
                                    setTimeout(function () {
                                        AdvancedImport(init, batchSize, data, false, $('#LastId').val(), $('#LastImportId').val());
                                    }, 300000);
                                } else {
                                    AdvancedImport(init, batchSize, data, false, $('#LastId').val(), $('#LastImportId').val());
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

            $("#validateAdvancedImport").click(function (event) {
                $('#AdvancedImport').show();
                //event.preventDefault();
                $('#validateAdvancedImport').val('Validando...');
                $('#validateAdvancedImport').prop('disabled', true);
                $('#resultMessages').html("");
                $('#isTest').val('true');
                $("form#form").submit();
                //return false;
            });

            $("#AdvancedImport").click(function (event) {
                if ($('#TempFileTemplateLabel').text() == "") {
                    $('#AdvancedImportTemplateBtn').prop('disabled', false);
                    $('#AdvancedImportTemplate').html("");
                    $('#AdvancedImportTemplate').prepend("<span class=\"field-validation-error\">Debe cargar una plantilla </span>");
                    // 
                    event.preventDefault();
                    return false;
                } else {
                    $('#AdvancedImportTemplate').html("");
                    $('#AdvancedImport').val('Importando...');
                    $('#AdvancedImport').prop('disabled', true);
                    $('#resultMessages').html("");
                    $('#isTest').val('false');
                    $("form#form").submit();
                }
            });

            $("form#form").submit(function () {
                $("#tests").val(CKEDITOR.instances["es-ES-xd"].getData());
                if (isAjaxAdvancedImport()) {
                    AdvancedImport($('#init').val(), $('#batchSize').val(), $(this), false, $('#LastId').val(), $('#LastImportId').val());
                    return false;
                } else {
                    return true;
                }
            });

            $("#entity").change(function () {
                $('.ajaxFields').prop('hidden', !isAjaxAdvancedImport());
            });
        });

    function MessageAndValidate(message, last, test) {

        if (!$('#AdvancedImport').is(':disabled') || !$('#validateAdvancedImport').is(':disabled')) {
            $('#AdvancedImport').prop('disabled', true);
            $('#validateAdvancedImport').prop('disabled', true);

            if (test) {
                $('#validateAdvancedImport').val('Validando...');
            } else {
                $('#AdvancedImport').val('Importando...');
            }
        }

        //Guardar mensajes en input para el fichero de log de las importaciones que se almacena en abox
        $("#resultMessages").append(message);
        if ($("#totalResultMessages").val()) {
            $("#totalResultMessages").val($("#totalResultMessages").val() + "|" + message);
        } else {
            $("#totalResultMessages").val(message);
        }

        if (last) {
            $('#validateAdvancedImport').prop('disabled', false);
            $('#validateAdvancedImport').val('Validar Importación');
            $('#AdvancedImport').prop('disabled', false);
            $('#AdvancedImport').val('Importar');
        }
    };

</script>
</asp:Content>
<asp:Content ID="ContentViewUser" ContentPlaceHolderID="MainContent" runat="server">
    <%
        using (Html.BeginForm("AdvancedImport", "DataImporter", FormMethod.Post, new { Id = "form", name = "form", enctype = "multipart/form-data" }))
        {

%>
    <%= Html.Hidden("selected") %>
    <%= Html.Hidden("isTest", "false") %>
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
                    <tr hidden="true">
                        <td class="tcolumna1">
                            <%= Html.Resource("Core, Overwrite") %>:
                        </td>
                        <td class="tcolumna2">
                            <%= Html.CheckBox("overwrite", Model.Overwrite) %>
                            <%= Html.HelpTooltip("AdvancedImportEntitiesOverwrite", 0) %>
                        </td>
                    </tr>
                    <tr class="" hidden="true">
                        <td class="tcolumna1">
                            <%= Html.Resource("Core, StartsWith") %>:
                        </td>
                        <td class="tcolumna2">
                            <input id="init" type="number" size="5" name="init" value="1" />
                        </td>
                    </tr>
                    <tr class="" hidden="true">
                        <td class="tcolumna1">
                            <%= Html.Resource("Core, ElementsByBatch") %>:
                        </td>
                        <td class="tcolumna2">
                            <%=Html.TextBox("batchSize", Model.batchSizeAdvancedImport, new{type="number", size="5"}) %>
                        </td>
                    </tr>
                     </tr>
                    <tr class="ajaxFields">
                       <td class="tcolumna1">
                            <%= Html.Resource("Core, FileName") %> 
                        </td>
                        <td class="tcolumna2" >
                            <div id="AdvancedImportTemplate"></div>
                            <input type="button" id="AdvancedImportTemplateBtn" value=" <%= Html.Resource("Core, AdvancedImportTemplate") %> " onclick="openPopupRebuildDocumentImport()" />
                            <div id="PopupRebuildDocument" title="Generar anexo"></div>
                            <%--<input type="text" name="name" id="Code" value="21.10.4073" hidden="true" />
                            <input type="text" name="name" id="hDocumentTypeId" value="aa78dfd7-d166-4596-ba71-fe2748dae5ac" hidden="true" />--%>
                             <input type="text" name="TempFileTemplate" id="TempFileTemplate" value="" hidden="true" />
                            <label id="TempFileTemplateLabel"></label>
                            <input type="text" name="LastId" id="LastId" value="" hidden="true" />
                            <input type="text" name="LastImportId" id="LastImportId" value="" hidden="true" />
                            <input type="text" name="totalResultMessages" id="totalResultMessages" value="" hidden="true" />

                        </td>
                    </tr>
                    <tr class="ajaxFields" hidden="true">
                    <td colspan="1" class="tcolumna1" >
                        <strong><%= Html.Label(Model.Entities, "Body", Html.Resource("Core, Body"))%>:</strong><br />
                        <%= Html.HelpTooltip(Html.Resource("Core,BodyHelp"), 50, false,"helpFieldHelp",Html.Resource("Core,BodyHelp"))%>
                    </td>
                    <td  colspan="2" class="tcolumna2">                  
                           <input id="tests" type="type" name="body" value="" hidden="true" />
                        <%= Html.LocalizedContent("xd",Model.Body , Model.Cultures)%>
                      
                    </td>
               
				   <tr class="" >
                        <td class="tcolumna1">
								<%= Html.Resource("Core, Tags") %> 
                        </td>
                        <td  id="Tags"class="tcolumna2">
								<em class="texto-nuevo">
								
								<a title="{InfoField1}" href="#">InfoField1</a>, <a title="{InfoField2}" href="#">InfoField2</a>, <a title="{InfoField3}" href="#">InfoField3</a>, <a title="{InfoField4}" href="#">InfoField4</a>, <a title="{InfoField5}" href="#">InfoField5</a>, <a title="{InfoField6}" href="#">InfoField6</a>, <a title="{InfoField7}" href="#">InfoField7</a>, <a title="{InfoField8}" href="#">InfoField8</a>, <a title="{InfoField9}" href="#">InfoField9</a>, <a title="{InfoField10}" href="#">InfoField10</a>, <a title="{InfoField11}" href="#">InfoField11</a>, <a title="{InfoField12}" href="#">InfoField12</a>, <a title="{InfoField13}" href="#">InfoField13</a>, <a title="{InfoField14}" href="#">InfoField14</a>, <a title="{InfoField15}" href="#">InfoField15</a>,
								
								<a title="{InfoField16}" href="#">InfoField16</a>, <a title="{InfoField17}" href="#">InfoField17</a>, <a title="{InfoField18}" href="#">InfoField18</a>, <a title="{InfoField19}" href="#">InfoField19</a>, <a title="{InfoField20}" href="#">InfoField20</a>, <a title="{InfoField21}" href="#">InfoField21</a>,<a title="{InfoField22}" href="#">InfoField22</a>, <a title="{InfoField23}" href="#">InfoField23</a>, <a title="{InfoField24}" href="#">InfoField24</a>, <a title="{InfoField25}" href="#">InfoField25</a>, <a title="{InfoField26}" href="#">InfoField26</a>, <a title="{InfoField27}" href="#">InfoField27</a>, <a title="{InfoField28}" href="#">InfoField28</a>, <a title="{InfoField29}" href="#">InfoField29</a>, <a title="{InfoField30}" href="#">InfoField30</a>, <a title="{InfoField31}" href="#">InfoField31</a>, <a title="{InfoField32}" href="#">InfoField32</a>, <a title="{InfoField333}" href="#">InfoField33</a>, <a title="{InfoField34}" href="#">InfoField34</a>, <a title="{InfoField35}" href="#">InfoField35</a>, <a title="{InfoField36}" href="#">InfoField36</a>, <a title="{InfoField38}" href="#">InfoField37</a>,
								
								<a title="{InfoField38}" href="#">InfoField38</a>
								
								</em>
                        </td>
                    </tr>
                    <tr class="ajaxFields">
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
                            <%= Html.Resource("Core, FileName") %> (Data/Import/):
                        </td>
                        <td class="tcolumna2">
                            <input id="xmlPath" type="text" size="70" name="xmlPath" />
                        </td>
                    </tr>
                </tbody>
               
            </table>
		   <script>
               $(document).ready(function () {
                   $("#Tags").css({ "border": "#0000007a 0.5px solid", "border-radius": "5px", "background-color": "lightyellow" });
                   $("#validateAdvancedImport").css({ "margin-top": "5px" });
                   $(".texto-nuevo a").click(function () {
                       var texto = $(this).attr("title");
                       console.log(texto);
                       CKEDITOR.instances["es-ES-xd"].insertText(texto);
                   });

               });
           </script>
			
            <div class="ajaxFields" hidden="true">
                <br />
                 <%=Html.SubmitButton("validateAdvancedImport", Html.Resource("Core, ValidateImportation"))%> &nbsp;
            <%= Html.SubmitButton("AdvancedImport", Html.Resource("Core, AdvancedImport"),new { hidden="true"}) %>   
            </div>
                     
            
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