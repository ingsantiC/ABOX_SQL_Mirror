<%@ Page Language="C#" MasterPageFile="~/Views/Shared/TwoColumn.Master" Inherits="System.Web.Mvc.ViewPage<MailingFormViewModel>" %>

<%@ Import Namespace="Adapting.Mailing.Models" %>
<%@ Import Namespace="Adapting.Core.Membership" %>
<%@ Import Namespace="Adapting.Mailing.Controllers" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="Adapting.Mailing.Helpers" %>
<asp:Content ContentPlaceHolderID="Head" ID="HeadContent" runat="server">

    <script type="text/javascript">
        $(function () {
            $("#tabs").tabs({
        });
    });

    function NextStep(step) {

        $("#FormStep").val(step);
    }
    </script>

</asp:Content>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <%= Html.Include().Scripts(new[] { "ui.tabs.js", "EditFunctions.js", "PopupLib.js", "ListFunctions.js" }).Join().Compress().Render()%>
    <%
        using (Html.BeginForm("SaveMailist", "Mailings", FormMethod.Post, new { id = "form" }))
        {%>
    <%=Html.Hidden("Id",Model.Item.Id) %>
    <div class="tabs">
        <ul>
            <li><a href="#tabBasicData" id="atabBasicData">1.
                <%=Html.Resource("Core, BasicData")%></a> </li>
            <li><a href="#tabBasicData" id="atabSelectCertificate" class="selected">2.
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
                <td class="tcolumna1">
                </td>
                <td class="tcolumna2">
                </td>
            </tr>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Resource("Core, Users") %>
                </td>
                <td class="tcolumna2">                    
                    <%=Html.ModalPopup<User, Guid>("hUsers", Url.Action("ShowAuthorizedUsersPopup", "Users", new { content = Guid.Empty, area = "Network" }), Html.Resource("Core, Users"), Model.Item.MailList != null && Model.Item.MailList.Users != null ? Model.Item.MailList.Users : new List<User>(), DialogTypeResult.Count, false, Html.Resource("Core, Edit"))%>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Resource("Core, UserTypes") %>
                </td>
                <td class="tcolumna2">
                    <%=Html.ModalPopup<UserType, Guid>("userTypes", Url.Action("ShowPopupUserTypes", "UserTypes", new { area = "Network" }), Html.Resource("Core, UserTypes"), Model.Item.MailList != null && Model.Item.MailList.UserTypes != null ? Model.Item.MailList.UserTypes : new List<UserType>())%>
                </td>
            </tr>
             <tr>
                <td class="tcolumna1">
                    <%=Html.Resource("Core, Contacts") %>
                </td>
                <td class="tcolumna2">                    
                    <%=Html.ModalPopup<Contact, Guid>("hContacts", Url.Action("ShowAuthorizedContactsPopup", "Contact", new {area = "Network" }), Html.Resource("Core, Contacts"), Model.Item.MailList != null && Model.Item.MailList.Contacts != null ? Model.Item.MailList.Contacts : new List<Contact>(), DialogTypeResult.Count, false, Html.Resource("Core, Edit"))%>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Resource("Core, Roles") %>
                </td>
                <td class="tcolumna2">
                    <%=Html.ModalPopup<Role, Guid>("roles", Url.Action("ShowPopupRoles", "Roles", new { area = "Network", labelName = "roles" }), Html.Resource("Core, roles"), Model.Item.MailList != null && Model.Item.MailList.Roles != null ? Model.Item.MailList.Roles : new List<Role>())%>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Resource("Core, Organizations") %>
                </td>
                <td class="tcolumna2">
                    <%= Html.ModalPopup<Organization, Guid>("hOrganizations", Url.Action("ShowPopupOrganizations", "Organizations", new { area = "Network" }), Html.Resource("Core, organizations"), Model.Item.MailList != null && Model.Item.MailList.Organizations != null ? Model.Item.MailList.Organizations : new List<Organization>())%>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Resource("Mailing, NotRegisteredUsers") %>
                    
                </td>
                <td class="tcolumna2">
                    <%= Html.TextArea("NotRegisteredUsers", Model.Item.MailList!=null ?Html.NotRegisteredUsersToString(Model.Item.MailList.NotRegisteredMails):string.Empty, new { cols = 70 })%>
                    <%= Html.HelpTooltip("MailingSeparatedMailsHelp", 0) %> <br /> 
                    <%= Html.ValidationMessage("NotRegisteredUsers")%>
                </td>
            </tr>
        </table>
    </div>
    <div id="Caccionesficha">
        <%= Html.AntiForgeryToken() %>
        <%= Html.Hidden("actionToRedirect", "") %>
        <%=Html.Hidden("FormStep")%>
        <%= Html.Button("saveCloseButton", "< " + Html.Resource("Mailing, GotoBasicData"), HtmlButtonType.Submit, string.Format("javaScript:NextStep(\'{0}\');", (int)MailingFormStep.BasicData))%>
        <%= Html.SubmitButton("saveButton", Html.Resource("Core, SaveAndContinue")) %>
        <%= Html.Button("gotoShowContent", Html.Resource("Mailing, GotoShowContents") + " >", HtmlButtonType.Submit, string.Format("javaScript:NextStep(\'{0}\');", (int)MailingFormStep.Contents))%>
        <%= Html.Button("gotoMailist", Html.Resource("Mailing, GotoSendConfirmation") + " >>", HtmlButtonType.Submit, string.Format("javaScript:NextStep(\'{0}\');", (int)MailingFormStep.SendConfirmation))%>        
        <%= Html.ActionLink<MailingsController>(x => x.List(null),Html.Resource("Core,Cancel")) %>
    </div>
    <%
        }%>
</asp:Content>
