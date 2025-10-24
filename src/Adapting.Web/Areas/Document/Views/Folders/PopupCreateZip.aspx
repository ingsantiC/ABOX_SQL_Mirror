<%@ Import Namespace="Adapting.Document.Models"%>
<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/SelectPopup.Master" Inherits="System.Web.Mvc.ViewPage<FolderFormViewModel>" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ScriptSetup" runat="server">
    <script type="text/javascript">
       $(document).ready(function () {
           $("#id").val($("#ids_check").val());

           var fromDate = new Date();
           fromDate.setMonth(fromDate.getMonth() - 1);
           $("#CreateZipFromDate").ejDateTimePicker({
               width: "80%",
               value: fromDate
           });
           dateTimeobject1 = $("#CreateZipFromDate").data("ejDateTimePicker");
           dateTimeobject1.setModel({ "locale": "es-ES", buttonText: { today: "Hoy", timeNow: "Ahora", done: "Hecho", timeTitle: "Hora" }, watermarkText: "Seleccione fecha y hora" });

           $("#CreateZipToDate").ejDateTimePicker({
               width: "80%",
               value: new Date()
           });
           dateTimeobject1 = $("#CreateZipToDate").data("ejDateTimePicker");
           dateTimeobject1.setModel({ "locale": "es-ES", buttonText: { today: "Hoy", timeNow: "Ahora", done: "Hecho", timeTitle: "Hora" }, watermarkText: "Seleccione fecha y hora" });

           $(".e-week-header th").css({ "color": "black" });
           
       });

       function ValidateDateAndSize(form) {

           var url = AppConfig.baseUrl + "Document/Folders/ValidateAnnexesZip";
    
           $.ajax({
               type: "POST",
               url: url,
               data: form.serialize(), // serializes the form's elements.
               success: function(data)
               {
                   if (data.success) {
                       $("#formCreateZip").submit();
                       $("#PopupCreateZip").dialog("close");
                   }else {
                       $("#message").text(data.error);
                   }
               }
           });
    
       };
   </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentBody" runat="server">
    <br/> 
    <span>Seleccione el rango de fecha de alta:  </span>
    <br/><br/>
    
    <% using (Html.BeginForm("CreateAnnexesZipByDates", "Folders", FormMethod.Post, new {id = "formCreateZip", name = "formCreateZip"}))
       { %>
        <table class="grid" style="margin-bottom: 10px">
            <tr>
                <td class="tcolumna1" style="vertical-align: middle">
                    <% = Html.Resource("Core, For") %>
                </td>
                <td class="tcolumna2">
                    <div class="control">
                        <input id="CreateZipFromDate" name="CreateZipFromDate" type="text" />
                    </div>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1" style="vertical-align: middle">
                    <% = Html.Resource("Core, To") %>
                </td>
                <td class="tcolumna2">
                    <div class="control">
                        <input id="CreateZipToDate" name="CreateZipToDate" type="text" />
                    </div>
                </td>
            </tr>
        </table>
        <span id="message" style="color: red; font-weight: bold"></span>
        <%= Html.Hidden("id") %>
    <% } %>
</asp:Content>
