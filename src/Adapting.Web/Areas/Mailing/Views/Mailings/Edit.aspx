<%@ Page Language="C#" MasterPageFile="~/Views/Shared/TwoColumn.Master" Inherits="System.Web.Mvc.ViewPage<Adapting.Mailing.Models.MailingFormViewModel>" %>

<%@ Import Namespace="Adapting.Mailing.Controllers" %>
<%@ Import Namespace="Adapting.Mailing.Models" %>
<%@ Import Namespace="Adapting.Mailing" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<asp:Content ContentPlaceHolderID="Head" ID="headContent" runat="server">
    <%= Html.AddScript(Url.Content("~/Content/Javascript/EditFunctions.js"), Url.Content("~/Content/Javascript/PopupLib.js"))%>
    <script type="text/javascript">

        function NextStep(step) {

            $("#FormStep").val(step);
        }

        function SaveAndPreview() {

            $("#Preview").val(true);

        }

        function Restart() {

            var url = '<%=Url.Action("Restart","Mailings",new{Id=Model.Id}) %>';

            $("#form").attr("action", url);

            $("#form").submit();
        }
    </script>
</asp:Content>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <%
        using (Html.BeginForm("Save", "Mailings", FormMethod.Post, new { id = "form", enctype = "multipart/form-data" }))
        {%>
    <%=Html.Hidden("Id",Model.Item.Id) %>
    <div class="tabs">
        <ul>
            <li><a href="#tabBasicData" id="atabBasicData" class="selected">1.
                <%=Html.Resource("Core, BasicData")%></a> </li>
            <li><a href="#tabBasicData" id="atabSelectCertificate">2.
                <%=Html.Resource("Mailing, MailList")%></a> </li>
            <li><a href="#tabBasicData" id="atabshowContents">3.
                <%=Html.Resource("Mailing, ShowContents")%></a> </li>
            <li><a href="#tabBasicData" id="atabSelectConfirm">4.
                <%=Html.Resource("Mailing, SendConfirmation")%></a> </li>
        </ul>
    </div>
    <div id="tabBasicData" class="tab-content">
        <table class="grid">
             <tr>
                <td class="tcolumna1"><%=Html.Label(Model.Item, "Code", Html.Resource("Core, Code")) %>:</td>
                <td class="tcolumna2">           
                    <% if (Model.IsNew() && Model.IsCodeEditable)
                       { %>
                        <%= Html.UniqueCodeTextbox("code", Model.Item.Code, Url.Action("IsCodeAvailable", "Mailings", new { oldCode = Model.Item.Code ?? "" }))%>
                        <%=Html.ValidationMessage("code")%>
                    <%}else{ %>
                        <%= Model.Item.Code %>
                        <%= Html.Hidden("code", Model.Item.Code) %>
                    <%} %>
                </td>
            </tr> 
            <tr>
                <td class="tcolumna1" style="width: 100px;">
                    <%=Html.Label(Model.Item, "Subject", Html.Resource("Mailing, Subject"))%>:
                </td>
                <td class="tcolumna2">
                    <%=Html.TextBox("Subject", Model.Item.Subject, new { size = 106 })%>
                    <%=Html.ValidationMessage("Subject")%>
                </td>
            </tr>
             <tr>
                <td class="tcolumna1">
                    <%=Html.Label(Model.Item, "SenderName", Html.Resource("Mailing, SenderName"))%>:
                </td>
                <td class="tcolumna2">
                    <%=Html.TextBox("SenderName", Model.Item.SenderName, new { size = 80 })%>
                    <%=Html.ValidationMessage("SenderName")%>
                </td>
            </tr>
             <tr>
                <td class="tcolumna1">
                    <%=Html.Label(Model.Item, "SenderEmail", Html.Resource("Mailing, SenderEmail"))%>:
                </td>
                <td class="tcolumna2">
                    <%=Html.TextBox("SenderEmail", Model.Item.SenderEmail, new { size = 80 })%>
                    <%=Html.ValidationMessage("SenderEmail")%>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1" style="width: 100px;">
                    <%=Html.Label(Model.Item, "Template", Html.Resource("Document, Template"))%>
                    *:
                </td>
                <td class="tcolumna2">
                    <%=Html.DropDownList("Template",new SelectList(Model.AllTemplates,"Id","Name",Model.Item.Template!=null ? Model.Item.Template.Id : Guid.Empty),Html.Resource("Mailing, SelectTemplate")) %>
                    <%=Html.ValidationMessage("Template")%>
                </td>
            </tr>
            <tr>
                <td colspan="2" class="tcolumna2" style="width: 100px;">
                    <strong><%=Html.Resource("Core, Message")%> *:</strong>
                </td></tr>
             <tr>   <td colspan="2" class="tcolumna2">
                    <%=Html.HtmlAreaEditor("Body", string.IsNullOrEmpty(Model.Item.Body) ? string.Empty : HttpUtility.HtmlDecode(Model.Item.Body), 10, 10)%>
                    <%=Html.ValidationMessage("Body")%>
                </td>
             </tr>
         
            <tr>
                <td class="tcolumna1">
                    <%= Html.Label(Model.Item, "AttachFile", Html.Resource("Mailing, AttachFile"))%>
                </td>
                <td class="tcolumna2">
                    <%        
            if (Model.Item!=null && Model.Item.AttachFile != null)
            {%>
                    <span id="attachFile">
                        <%=Html.FileImageActionLink(Model.Item.AttachFile, "GetFile", "File", new { id = Model.Item.AttachFile.Id, repository = MailingModule.MailingRepository, area = "Network" })%>
                        <%= Html.ActionLink(Model.Item.AttachFile.Name, "GetFile", "File", new { id = Model.Item.AttachFile.Id, repository = MailingModule.MailingRepository, area = "Network" }, new { })%>
                        &nbsp; (<a href="<%=Url.Action("DeleteAttachFile","Mailings",new{Id=Model.Item.Id}) %>" onclick="$.post(this.href); $('#attachFile').remove(); return false;  ">
                            <%=Html.Resource("Core, Delete") %></a>)
                        <br />
                    </span>
                    <%} %>
                    <input type="file" id="File1" name="attachFile" value="<%= Model.Item.AttachFile == null ? string.Empty : Model.Item.AttachFile.Path %>" />
                    <%=Html.ValidationMessage("attachFile")%>
                </td>
            </tr>
        </table>
    </div>
    <%
            if (Model.Preview && ViewData.ModelState.IsValid)
            {%>
    <script type="text/javascript">
        $(document).ready(function () {
            window.open('<%=Url.Action("Preview", "Mailings", new {Id = Model.Id}) %>', 'Preview', 'width=1024,height=600,scrollbars=yes');
        });
    </script>
    <% }%>
    <div id="Caccionesficha">
        <%= Html.AntiForgeryToken() %>
        <%= Html.Hidden("actionToRedirect", "") %>
        <%=Html.Hidden("FormStep")%>
        <%=Html.Hidden("Preview")%>
        <%= Html.Button("saveCloseButton", Html.Resource("Core, Save"), HtmlButtonType.Submit, string.Format("javaScript:saveCloseMethod(\'{0}\');", Url.Action("List")))%>
        <%= Html.SubmitButton("saveButton", Html.Resource("Core, SaveAndContinue")) %>
        <%= Html.Button("saveAndPreview", Html.Resource("Mailing, SaveAndPreview"), HtmlButtonType.Submit, string.Format("javaScript:SaveAndPreview();"))%>
        <%
            if (Model.Preview && ViewData.ModelState.IsValid && !string.IsNullOrEmpty(Model.Item.BodyBackup))
            {%>
        <%= Html.Button("restart", Html.Resource("Mailing, Restart"), HtmlButtonType.Button, string.Format("javaScript:Restart();"))%>
        <%} %>
        <%= Html.Button("gotoMailist", Html.Resource("Mailing, GotoMailList") + " >", HtmlButtonType.Submit, string.Format("javaScript:NextStep(\'{0}\');", (int)MailingFormStep.MailList))%>
        <%= Html.ActionLink<MailingsController>(x => x.List(null),Html.Resource("Core,Cancel")) %>
    </div>
    <%} %>
</asp:Content>
