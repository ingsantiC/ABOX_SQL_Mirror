<%@ Import Namespace="Adapting.Document.Models"%>
<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/SelectPopup.Master" Inherits="System.Web.Mvc.ViewPage<FolderFormViewModel>" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ScriptSetup" runat="server">
    <script type="text/javascript">
       $(document).ready(function () {
           $("#reportCsvFolder").val($("#currentFolder").val());

           var fromDate = new Date();
           fromDate.setMonth(fromDate.getMonth() - 12);
           $("#reportCsvFromDate").ejDateTimePicker({
               width: "80%",
               value: fromDate,
               dateTimeFormat: "d/M/yyyy h:mm tt",
               locale: "es-ES",
               buttonText: { today: "Hoy", timeNow: "Ahora", done: "Hecho", timeTitle: "Hora" },
               watermarkText: "Seleccione fecha y hora"
           });

           $("#reportCsvToDate").ejDateTimePicker({
               width: "80%",
               value: new Date(),
               dateTimeFormat: "d/M/yyyy h:mm tt",
               locale: "es-ES",
               buttonText: { today: "Hoy", timeNow: "Ahora", done: "Hecho", timeTitle: "Hora" },
               watermarkText: "Seleccione fecha y hora"
           });

           $(".e-week-header th").css({ "color": "black" });

           $("#reportCsvExportFields").on('change', function() {
               if ($(this).is(':checked')) {
                   $(this).attr('value', 'true');
               } else {
                   $(this).attr('value', 'false');
               }
           });
           
       });
       
    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentBody" runat="server">
    <br/> 
    <span>Seleccione el rango de fecha de busqueda:  </span>
    <br/><br/>
    
    <% using (Html.BeginForm("ExportCsvByDate", "Documents", FormMethod.Post, new {id = "formExportCsvByDate", name = "formExportCsvByDate"}))
       {  %>

        <table id="TableDateCreated" class="grid" style="margin-bottom: 10px">
             <tr>
                <td class="tcolumna1" style="vertical-align: middle">
                    <% = Html.Resource("Core, Search") %>
                </td>
                <td class="tcolumna2" id="Date">
                    <%= Html.RadioButton("SearchDate", "dateCreated", new { Class="Created"}) %> <%= Html.Resource("Core, dateCreated") %>
                    <%= Html.RadioButton("SearchDate", "dateModified",new { Class="Modified"}) %> <%= Html.Resource("Core, dateModified") %>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1" style="vertical-align: middle">
                    <% = Html.Resource("Core, For") %>
                </td>
                <td class="tcolumna2">
                    <div class="control">
                       <input id="reportCsvFromDate" name="reportCsvFromDate" type="text" />
                    </div>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1" style="vertical-align: middle">
                    <% = Html.Resource("Core, To") %>
                </td>
                <td class="tcolumna2">
                    <div class="control">
                        <input id="reportCsvToDate" name="reportCsvToDate" type="text" />
                    </div>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1" style="vertical-align: middle">
                    Exportar metadatos
                </td>
                <td class="tcolumna2">
                    <div class="control">
                        <input id="reportCsvExportFields" name="reportCsvExportFields" type="checkbox" />
                    </div>
                </td>
            </tr>
        </table>

        <span id="message" style="color: red; font-weight: bold"></span>
        <%= Html.Hidden("reportCsvFolder") %>
    <% } %>
</asp:Content>
