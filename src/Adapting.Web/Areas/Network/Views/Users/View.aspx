<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master"
    AutoEventWireup="true" Inherits="System.Web.Mvc.ViewPage<Adapting.Network.Web.Models.Membership.UserFormViewModel>" %>
<%@ Import Namespace="Adapting.Core.Web.Settings" %>
<%@ Import Namespace="Adapting.Core.Membership" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="System.Globalization" %>
<%@ Import Namespace="Adapting.Document.Helpers" %>

<asp:Content ID="ContentHeader" ContentPlaceHolderID="Head" runat="server">
    <%= Html.AddScript("~/Content/Javascript/TabFunctions.js")%>
</asp:Content>
<asp:Content ID="ContentViewUser" ContentPlaceHolderID="MainContent" runat="server">    
        
    <%
        using (Html.BeginForm("Edit", "Users", FormMethod.Get, new { Id = "form", name = "form" }))
        {%>
    <%= Html.CustomFieldTabs(Model.Item.UserType, Model.Item.Content, false)%>
    <%= Html.Tabs(Model.RigthTabsActions, "tabs1")%>
    <div id="tabBasicData" class="tab-content">
        <table class="grid">
            <% 
            if (GlobalSettings.Current.HasUserTypes && Model.Item.UserType != null && Model.UserTypes.Count() > 1)
            {%>

            <tr>
                <td class="tcolumna1">
                    <%=Html.Resource("Core, UserType")%>:
                </td>
                <td class="tcolumna2">
                    <%= Model.Item.UserType.Name.SingleString%>
                </td>
            </tr>
            <%} %>
            <tr>
                <td class="tcolumna1">
                    <strong>
                        <%=Html.Resource("Core, Username")%>:</strong>
                </td>
                <td class="tcolumna2">
                    <strong>
                        <%= Model.Item.UserName%></strong> <%= Html.IdentificationInformationExpander("additionalIdentificationInformation",Model.Item.Id)%>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Resource("Core, Name")%>:
                </td>
                <td class="tcolumna2">
                    <%= Model.Item.FullName%>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Resource("Core, Photo")%>:
                </td>
                <td class="tcolumna2">
                    <%= Html.Image(Model.Item.Photo, Adapting.Network.NetworkModule.UserPhotoRepository)
                        .Titled(Model.Item.UserName)
                        .Default(new Guid(Adapting.Core.Membership.User.DefaultPhotoId))
                        .MaxDimensions(200).Render() %>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Resource("Core, DateCreated")%>:
                </td>
                <td class="tcolumna2">
                    <%= Model.Item.DateCreated.ToLocalTime() %>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Resource("Core, Password")%>:
                </td>
                <td class="tcolumna2">
                    ********
                    <%= Model.Item.LogOnExpirationDate.HasValue ? "(Caducidad:" + Model.Item.LogOnExpirationDate.Value.ToShortDateString() + ")" : "(Sin caducidad)" %>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Resource("Core, DefaultLanguage")%>:
                </td>
                <td class="tcolumna2">
                    <%= !string.IsNullOrEmpty(Model.Item.DefaultLanguage) ? new CultureInfo(Model.Item.DefaultLanguage).DisplayName : string.Empty %>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Resource("Core, Email")%>:
                </td>
                <td class="tcolumna2">
                    <%= Model.Item.Email%>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Resource("Core, State")%>:
                </td>
                <td class="tcolumna2">
                    <%= Model.Item.Enabled ? Html.Resource("Core, Active") : Html.Resource("Core, Inactive")%>
                </td>
            </tr>
            <%if (Model.Item.LogOnExpirationDate != null)
                { %>
             <tr>
                <td class="tcolumna1">
                    <%=Html.Resource("Core, LogOnExpirationDate")%>:
                </td>
                <td class="tcolumna2">
                     <%=Model.Item.LogOnExpirationDate.Value%>
                </td>
            </tr>
              <%} %>
            <%if (Model.Item.DeactivationDate != null)
                { %>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Resource("Core, DeactivationDate")%>:
                </td>
                <td class="tcolumna2">
                    <%=Model.Item.DeactivationDate.Value%>
                </td>
            </tr>
            <%} %>
            <% if (User.IsInRole(Role.SuperUser) || User.IsInRole(Role.Partner))
               {%>
            <tr>
                <td class="tcolumna1">
                    <%= Html.Resource("Core, protected") %>:
                </td>
                <td class="tcolumna2">
                    <%= Model.Item.IsProtected ? Html.Resource("Core, yes") : Html.Resource("Core, no") %>
                </td>
            </tr>
            <% } %>
            <%
            if (Model.Item.Roles.Count > 0)
            {%>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Resource("Core, Roles")%>:
                </td>
                <td class="tcolumna2">
                    <ul>
                        <%
                    foreach (Role role in Model.Item.Roles.Where(x => !x.Hidden))
                    {
                        %>
                        <li>
                            <%= Html.ActionLink(role.Name,"Show","Roles",new {Id=role.Code},new {}) %></li>
                        <%
                            }
                }
                        %>
                    </ul>
                </td>
            </tr>
            <%            
            if (Model.Item.Organizations.Count > 0 && GlobalSettings.Current.HasOrganizations)
            {%>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Resource("Core, Organizations") %>:
                </td>
                <td class="tcolumna2">
                    <ul>
                        <%
                    foreach (Organization organization in Model.Item.Organizations.OrderBy(x => x.Code))
                    {%>
                        <li>
                            <%= Html.ActionLink(organization.Name, "Show", "Organizations", new { Id = organization.Id }, null)%></li>
                        <%  }
                }
                        %>
                    </ul>
                </td>
            </tr>
            <%            
            if (Model.Item.UserGroups.Count > 0 && GlobalSettings.Current.HasUserGroups)
            {%>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Resource("Core, UserGroups")%>:
                </td>
                <td class="tcolumna2">
                    <ul>
                        <% foreach (UserGroup userGroup in Model.Item.UserGroups)
                           { %>
                        <li>
                            <%= Html.ActionLink(userGroup.Name, "Show", "UserGroups", new { Id = userGroup.Id }, null)%></li>
                        <%  } %>
                    </ul>
                </td>
            </tr>
            <%} %>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Resource("Core, Permissions")%>:
                </td>
                <td class="tcolumna2">
                    <a href="<%= Url.Action("Show", "Permissions", new { userId = Model.Item.Id })%>">
                        <%= Html.Resource("Core, View") + " " + Html.Resource("Core, Permissions").ToLower() %></a>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Resource("Core, receiveNotifications")%>:
                </td>
                <td class="tcolumna2">
                    <%= Model.Item.AllowMailing ? Html.Image("~/Content/Images/approve.png", Html.Resource("Core, Yes")) : Html.Image("~/Content/Images/reject.png", Html.Resource("Core, No")) %>
                </td>
            </tr>           
            <tr>
                <td class="tcolumna1">
                    <%= Html.Resource("Core, EulaAccepted") %>:
                </td>
                <td class="tcolumna2" moredetails="Core/AccessLog/GetAccessLogInfo">
                    <%= Model.Item.IsEulaConfirmed ? Html.Image("~/Content/Images/approve.png", Html.Resource("Core, Yes")) : Html.Image("~/Content/Images/reject.png", Html.Resource("Core, No")) %>
                    <% if (Model.Item.IsEulaConfirmed && Model.Item.EulaConfirmedIdLog != 0)
                        { %>
                    <%= Html.Image("~/Content/Images/help.png", new {Id = Model.Item.EulaConfirmedIdLog}) %>
                    <% } %>
                </td>
            </tr>
        </table>
        <%=Html.CustomFeaturedFields(Model.Item.UserType, Model.Item.Content, false)%>
    </div>
    <!-- Fin #tabBasicData -->
    <% // Mostramos los campos variables %>
    <%= Html.CustomFields(Model.Item.UserType, Model.Item.Content, false) %>

    <% Html.RenderPartial("ViewActions", Model); %>
    <%}
    %>
</asp:Content>
<asp:Content ContentPlaceHolderID="OtherActionsContent" ID="UserActionsContent" runat="server">
    <%=Html.DrawRelatedActionBox(Model.RelatedActions)%>
</asp:Content>
