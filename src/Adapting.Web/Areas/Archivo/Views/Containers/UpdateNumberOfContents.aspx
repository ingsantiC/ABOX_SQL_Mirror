<%@ Import Namespace="System.Web.Helpers" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>

<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master"
    AutoEventWireup="true" Inherits="System.Web.Mvc.ViewPage<Adapting.Archivo.Models.ContainerViewModel>" %>

<asp:Content ID="ContentHeader" ContentPlaceHolderID="Head" runat="server">
    <script type="text/javascript">

        $(document).ready(function () {

           
            function Import(init, batchSize, data, complete) {
                if (!complete) {
                    $('#init').val(init);
                    $('#batchSize').val(batchSize);
                    var formData = new FormData(data[0]);
                    //formData.append("init", init);

                    $.ajax({
                        url: AppConfig.baseUrl + 'Archivo/Containers/UpdateNumberOfContents',
                        dataType: 'json',
                        type: 'POST',
                        data: formData,
                        async: false,
                        success: function (value) {
                            Import(value.initial, value.batchSizeValue, data, value.finn);
                        },
                        cache: false,
                        contentType: false,
                        processData: false
                    });
                }
            }

           $("#import").click(function (event) {
                //event.preventDefault();
                $('#import').val('Importando...');
                $('#import').prop('disabled', true);
                $('#resultMessages').html("");
                $('#isTest').val('false');
                //return false;
            });

            $("form#form").submit(function () {

                
                    Import($('#init').val(), $('#batchSize').val(), $(this), false);
                    return false;
                
            });

           
        });

      
    </script>
</asp:Content>
<asp:Content ID="ContentViewUser" ContentPlaceHolderID="MainContent" runat="server">
    <%
        using (Html.BeginForm("UpdateNumberOfContents", "Containers", FormMethod.Post, new { Id = "form", name = "form", enctype = "multipart/form-data" }))
        {

%>

    <div>
     <div id="Filtros">
        <fieldset id="Filtroscampos1">
            <table id="filterTable" class="grid">
                <tbody>
                    <tr>
                        <td class="tcolumna1">
                            <%= Html.Resource("Core, StartsWith") %>:
                        </td>
                        <td class="tcolumna2">
                            <input id="init" type="number" size="5" name="init" value="1" />
                        </td>
                    </tr>
                    <tr>
                        <td class="tcolumna1">
                            <%= Html.Resource("Core, ElementsByBatch") %>:
                        </td>
                        <td class="tcolumna2">
                            <input id="batchSize" type="number" size="5" name="batchSize" value="20" />
                        </td>
                    </tr>
                </tbody>
            </table>
            <%= Html.SubmitButton("import", Html.Resource("Core, Import")) %>            
            
          </fieldset>
        </div>        
    </div>
    <% } %>

        <br /><br />
        <ul id="resultMessages">
        <%--<% if (Model.ResultMessages != null && Model.ResultMessages.Count > 0)
           {
               foreach (var message in Model.ResultMessages)
               { %>
                    <li><%= message %></li>
             <% }
           } %>--%>
        </ul>
</asp:Content>

