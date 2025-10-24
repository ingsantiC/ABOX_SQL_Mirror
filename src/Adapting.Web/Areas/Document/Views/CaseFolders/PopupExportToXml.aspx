<%@ Import Namespace="Adapting.Document.Models"%>
<%@ Import Namespace="Adapting.Document" %>
<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/SelectPopup.Master" Inherits="System.Web.Mvc.ViewPage<CaseFolderFormViewModel>" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ScriptSetup" runat="server">
    <script type="text/javascript">
        $(document).ready(function () {
            $("#idExport").val($("#currentFolder").val());

           var fromDate = new Date();
           fromDate.setMonth(fromDate.getMonth() - 1);
           $("#ExportToXmlFromDate").ejDateTimePicker({
               width: "80%",
               value: fromDate
           });
           dateTimeobject1 = $("#ExportToXmlFromDate").data("ejDateTimePicker");
           dateTimeobject1.setModel({ "locale": "es-ES", buttonText: { today: "Hoy", timeNow: "Ahora", done: "Hecho", timeTitle: "Hora" }, watermarkText: "Seleccione fecha y hora" });

           $("#ExportToXmlToDate").ejDateTimePicker({
               width: "80%",
               value: new Date()
           });
           dateTimeobject1 = $("#ExportToXmlToDate").data("ejDateTimePicker");
           dateTimeobject1.setModel({ "locale": "es-ES", buttonText: { today: "Hoy", timeNow: "Ahora", done: "Hecho", timeTitle: "Hora" }, watermarkText: "Seleccione fecha y hora" });

       });

        function ValidateDateAExportXml(form) {

           $("#formExportToXml").submit();
           $("#PopupExportToXml").dialog("close");
    
        };
    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentBody" runat="server">
    <br/> 
    <span>Seleccione el rango de fecha de alta:  </span>
    <br/><br/>
    
    <% using (Html.BeginForm("ExportToXmlByDates", "CaseFolders", FormMethod.Post, new {id = "formExportToXml", name = "formExportToXml"}))
       { %>
        <table class="grid" style="margin-bottom: 10px">
            <tr>
                <td class="tcolumna1" style="vertical-align: middle">
                    <% = Html.Resource("Core, For") %>
                </td>
                <td class="tcolumna2">
                    <div class="control">
                        <input id="ExportToXmlFromDate" name="ExportToXmlFromDate" type="text" />
                     
                    </div>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1" style="vertical-align: middle">
                    <% = Html.Resource("Core, To") %>
                </td>
                <td class="tcolumna2">
                    <div class="control">
                        <input id="ExportToXmlToDate" name="ExportToXmlToDate" type="text" />
                    </div>
                </td>
            </tr>

            

        </table>
        <%= Html.Hidden("idExport") %>
    <% } %>
</asp:Content>
