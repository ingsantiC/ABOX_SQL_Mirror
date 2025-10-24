<%@ Import Namespace="Adapting.Archivo.Domain" %>
<%@ Import Namespace="Adapting.Core.Membership"%>
<%@ Import Namespace="Adapting.Archivo.Models"%>


<%@ Page Language="C#" MasterPageFile="~/Views/Shared/TwoColumn.Master" Inherits="System.Web.Mvc.ViewPage<ServiceNotifyViewModel>" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="Adapting.Network.Helpers" %>

<asp:Content ID="Content1" ContentPlaceHolderID="Head" runat="server">
 <%= Html.Include().Scripts(new[] { "EditFunctions.js", "PopupLib.js", "ListFunctions.js" }).Join().Compress().Render()%>    
</asp:Content>

<asp:Content ID="ContentUserHead" ContentPlaceHolderID="MainContent" runat="server">
    <%
        using (Html.BeginForm(Model.FormAction, "Services", FormMethod.Post, new { id = "form" }))
        {%>
        <%= Html.Hidden("type", Model.NotifyType.ToString()) %>
        <%= Html.Hidden("url", Url.Action("Show", "Services", new{ id = Model.Item == null ? string.Empty : Model.Item.Code}))%>
        <%= Html.HiddenFor(x => x.Id)%>            
         <%=Html.Hidden("serviceId", Model.Item.Id)%>    
        <input type="hidden" value="<%= Model.ServiceToNotify.ToIdList<Service, Guid>() %>" id="ids_check" name="ids_check"/>
       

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
                    <%=Html.TextArea("customMessage", Model.CustomMessage, new { cols = 103 })%>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1" style="width: 100px;">
                    <%=Html.Resource("Core, Users")%>
                </td>
                <td class="tcolumna2">
                    <%=Html.ModalPopup<User, Guid>("hUsers", Url.Action("ShowAuthorizedUsersPopup", "Users", new { content = Model.Item != null ? Model.Item.Id : Guid.Empty, area = "Network", selectedIdsToChoose = Model.ServiceToNotify.ToIdList<Service, Guid>(), labelName = "hUsers" }), Html.Resource("Core, Users"), Model.Recipients, DialogTypeResult.Count, false, Html.Resource("Core, Edit"), true)%>
                    <%=Html.ValidationMessage("recipients")%>
                </td>
            </tr>
            <% if (Model.NotifyType == ServiceNotifyViewModel.NotificationType.SendByMail)
               { %>
            <tr>
                <td class="tcolumna1"><%= Html.Resource("Document, otherRecipients")%></td>
                <td class="tcolumna2">
                    <%= Html.TextArea("extraRecipients", string.Empty, new { cols = 70 })%>
                    <%= Html.HelpTooltip("extraRecipientsHelp", 0)%>
                    <%= Html.ValidationMessage("extraRecipients")%>
                </td>
            </tr>
            <%} %>
            <tr>
                <td class="tcolumna1"><%= Html.Resource("Archivo, Services")%></td>
                <td class="tcolumna2">
                      <%if (Model.Item != null){ %><%= Model.Item.Name %><% }%>
                      <%= Html.ValidationMessage("service")%>
                </td>
            </tr>
        </table>
    </div>
    <div id="Caccionesficha">
        <%= Html.AntiForgeryToken() %>
        <%= Html.Hidden("actionToRedirect", "") %>
        <%= Html.SubmitButton("Send", Html.Resource("Document, Send")) %>
	    <a href="<%=Model.SourcePath %>"><%=Html.Resource("Core,BackTo", Html.Resource("Document, Browser").ToLower())%></a>

    </div>    
    <%} %>
</asp:Content>
