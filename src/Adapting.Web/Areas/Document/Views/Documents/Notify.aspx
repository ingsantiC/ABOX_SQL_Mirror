<%@ Import Namespace="Adapting.Core.Membership"%>
<%@ Import Namespace="Adapting.Document.Domain"%>
<%@ Import Namespace="Adapting.Document.Models" %>
<%@ Import Namespace="Microsoft.Practices.ServiceLocation"%>
<%@ Import Namespace="Adapting.Core.Application"%>

<%@ Page Language="C#" MasterPageFile="~/Views/Shared/TwoColumn.Master" Inherits="System.Web.Mvc.ViewPage<DocumentNotifyFormViewModel>" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="Adapting.Network.Helpers" %>

<asp:Content ContentPlaceHolderID="Head" runat="server">
 <%= Html.Include().Scripts(new[] { "EditFunctions.js", "PopupLib.js", "ListFunctions.js" }).Join().Compress().Render()%>    
</asp:Content>

<asp:Content ID="ContentUserHead" ContentPlaceHolderID="MainContent" runat="server">
    <%
        using (Html.BeginForm(Model.FormAction, "Documents", FormMethod.Post, new { id = "form" }))
        {%>
        <%= Html.Hidden("type", Model.NotifyType.ToString()) %>
        <%= Html.Hidden("url", Url.Action("Show", "Documents", new{ id = Model.Item == null ? string.Empty : Model.Item.Code}))%>
        <%= Html.HiddenFor(x => x.Id)%>        
        <input type="hidden" value="<%= Model.DocumentsToNotify.ToIdList<Document, Guid>() %>" id="ids_check" name="ids_check"/>
       

    <div class="tabs">
        <ul>
            <li><a href="#tabBasicData" id="atabBasicData" class="selected">
                <%=Html.Resource("Core,BasicData")%></a></li></ul>
    </div>
    <div id="tabBasicData" class="tab-content">
        <table class="grid">
            <tr>
                <td class="tcolumna1" style="width: 100px;">
                    <%=Html.Resource("Core, Subject")%>
                </td>
                <td class="tcolumna2">
                    <%=Html.TextBox("subject", Model.Subject, new { size = 106 })%>
                    <%=Html.ValidationMessage("subject")%>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1" style="width: 100px;">
                    <%=Html.Resource("Core, Message")%>
                </td>
                <td class="tcolumna2">
                    <%--<%=Html.HtmlAreaEditor("customMessage",Model.CustomMessage,10,10)%>--%>
                    <%=Html.TextArea("customMessage", Model.CustomMessage, new { cols = 103 })%>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1" style="width: 100px;">
                    <%=Html.Resource("Core, Users")%>
                </td>
                <td class="tcolumna2">
                    <%=Html.ModalPopup<User, Guid>("hUsers", Url.Action("ShowAuthorizedUsersPopup", "Users", new { content = Model.Item != null ? Model.Item.Id : Guid.Empty, area = "Network", selectedIdsToChoose = Model.DocumentsToNotify.ToIdList<Document, Guid>(), labelName = "hUsers", type = Model.NotifyType.ToString() }), Html.Resource("Core, Users"), Model.Recipients, DialogTypeResult.LabelCount, false, Html.Resource("Core, Edit"), true)%>
                    <%=Html.ValidationMessage("recipients")%>
                </td>
            </tr>
            <%var userGroups = ServiceLocator.Current.GetInstance<IConfigurationService>().FindAllConfigurationEntries().ToList().FirstOrDefault(j => j.Keyword == "UserGroups");%>
            <tr <%=userGroups != null && userGroups.Value == "true" ? "" : "hidden"%>>
            <td class="tcolumna1" style="width: 100px;">
                <%=Html.Resource("Core, UserGroups")%>
            </td>
            <td class="tcolumna2">
                <%=(Html.ModalPopup<UserGroup, Guid>("hUserGroups", Url.Action("ShowPopupUserGroups", "UserGroups", new { content = Model.Item != null ? Model.Item.Id : Guid.Empty, area = "Network", selectedIdsToChoose = Model.DocumentsToNotify.ToIdList<Document, Guid>(), labelName = "hUserGroups" }), Html.Resource("Core, UserGroup"), Model.UserGroupRecipients, DialogTypeResult.LabelCount, false, Html.Resource("Core, Edit"), true)) %>
                <%=Html.ValidationMessage("usersGroupsRecipients") %>
            </td>
                </tr>
            <% if (Model.NotifyType == NotificationType.SendByMail)
               { %>
            <tr hidden>
                <td class="tcolumna1"><%= Html.Resource("Document, otherRecipients")%></td>
                <td class="tcolumna2">
                    <%= Html.TextArea("extraRecipients", string.Empty, new { cols = 70 })%>
                    <%= Html.HelpTooltip("extraRecipientsHelp", 0)%>
                    <%= Html.ValidationMessage("extraRecipients")%>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1"><%= Html.Resource("Document, IncludeAnnexes")%></td>
                <td class="tcolumna2">
                    <%= Html.CheckBox("includeAnnexes")%>
                </td>
            </tr>
            <%} %>
            <tr>
                <td class="tcolumna1"><%= Html.Resource("Document, Documents")%></td>
                <td class="tcolumna2">
                    <%if (Model.DocumentsToNotify.Any())
                      {
                          foreach (var document in Model.DocumentsToNotify.Where(x => !x.IsDraft && !x.IsLocked))
                          {%>
                            <%= document.Title.SingleString %> (<%= document.MainFile.Size.ParseFileSize() %>)<br />
                          <%}
                      }
                      else
                      {
                        if (Model.Item != null){ %><%= Model.Item.Title.SingleString %><% }
                      }%>
                      <%= Html.ValidationMessage("document")%>
                </td>
            </tr>
        </table>
    </div>
    <div id="Caccionesficha">
        <%= Html.AntiForgeryToken() %>
        <%= Html.Hidden("actionToRedirect", "") %>
        <%= Html.Hidden("version", Model.DocumentVersion) %>
        <%= Html.SubmitButton("Send", Html.Resource("Document, Send")) %>
	  <%--  <%= Html.ActionLink(Html.Resource("Core,BackTo", Html.Resource("Document, Browser").ToLower()), Model.Item != null && Model.Item.Parent !=null && Model.Item.Parent.GetType()==typeof(CaseFolder) ? "CaseFolderExplore" : "Explore", "Browser", new { Id = Model.Item != null && Model.Item.Parent != null ? Model.Item.Parent.Id : Guid.Empty }, new { })%>--%>
        <a href="<%=Model.SourcePath %>"><%=Html.Resource("Core,BackTo", Html.Resource("Document, Browser").ToLower())%></a>

    </div>    
    <%} %>
</asp:Content>
