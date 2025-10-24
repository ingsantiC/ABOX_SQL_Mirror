<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/TwoColumn.Master" AutoEventWireup="true" Inherits="System.Web.Mvc.ViewPage<Adapting.Network.Models.Membership.AccountFormViewModel>" %>

<%@ Import Namespace="Adapting.Core.Membership" %>
<%@ Import Namespace="Adapting.Core.Web.Settings"%>
<%@ Import Namespace="Adapting.Network.Web.Helpers"%>
<%@ Import Namespace="Adapting.Network.Web.Controllers"%>
<%@ Import Namespace="Adapting.Network"%>
<%@ Import Namespace="Adapting.Common.Util"%>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">


     <%=Html.Include().Scripts(new[] { "EditFunctions.js", "TabFunctions.js" }).Join().Compress().Render()%>

<%
    using (Html.BeginForm("Save", "Account", FormMethod.Post, new { id = "form", name = "form", enctype = "multipart/form-data" }))
        {
%>

    <%= Html.HiddenFor(x => x.Id) %>
    <%= Html.CustomFieldTabs(Model.Item.UserType, Model.Item.Content, true)%>

   
    <div id="tabBasicData" class="tab-content">    
        <table class="grid" >
            <tr>
                <td class="tcolumna1">
                    <%=Html.Label(Model.Item, "Code", Html.Resource("Core, Code"))%>
                </td>
                <td class="tcolumna2">
                   <strong><%=Model.Item.UserName %></strong>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1"><%=Html.Label(Model.Item, "FirstName", Html.Resource("Core, firstName"))%></td>
                <td class="tcolumna2">
                    <%=Html.TextBox("firstName", Model.Item.FirstName, new { size=106})%>
                    <%=Html.ValidationMessage("firstName")%>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1"><%=Html.Label(Model.Item, "LastName", Html.Resource("Core, lastName"))%></td>
                <td class="tcolumna2">
                    <%=Html.TextBox("LastName", Model.Item.LastName, new { size = 106 })%>
                    <%=Html.ValidationMessage("lastName")%>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1">
                    <%= Html.Label(Model.Item, "Photo", Html.Resource("Core, Photo")) %>
                </td>
                <td class="tcolumna2">                    
                    <%= Html.ShowImageWithDeleteLink(Model.Item.Photo, NetworkModule.UserPhotoRepository, "Users", "DeleteUserPhoto", Model.Item.Id.ToString(), " " + Html.Resource("Core, DeletePhoto"), Model.Item.UserName, new Guid(Adapting.Core.Membership.User.DefaultPhotoId),"Network", string.Empty)%>
                    
                    <input type="file" id="photo" name="photo" value="<%= Model.Item.Photo %>" /> (Máx. 300 kb)

                    <%=Html.ValidationMessage("photo")%>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1"><%=Html.Label(Model.Item, "Email", Html.Resource("Core, email"))%></td>
                <td class="tcolumna2">
                    <%=Html.TextBox("email", Model.Item.Email, new { size = 106 })%>
                    <%=Html.ValidationMessage("email")%>
                </td>
            </tr>
            <% bool changePassword = Model.IsSuperUser || Model.IsEnabledChangeAndForgetPassword; %>
            <tr <%= Model.IsSuperUser || Model.IsEnabledChangeAndForgetPassword ? string.Empty : "hidden"%>>
                <td class="tcolumna1">
                    <%=Html.Label(Model.Item, "Password", Html.Resource("Core, password"))%>
                </td>
                <td class="tcolumna2">
                    <%=Html.Password("password", Adapting.Core.Membership.User.DefaultPassword, new { size = "30" })%>
                    <%=Html.ValidationMessage("password")%>
                    <%=Html.HelpTooltip("PasswordHelp", 0, true, "PasswordHelp", Html.Resource("Helps, PasswordHelp", GlobalSettings.Current.PasswordMinLength, GlobalSettings.Current.PasswordMaxLength))%>
                </td>
            </tr>
            <tr <%= Model.IsSuperUser || Model.IsEnabledChangeAndForgetPassword ? string.Empty : "hidden"%>>
                <td class="tcolumna1">
                    <%=Html.Label(Model.Item, "confirmPassword", Html.Resource("Core, ConfirmPassword"))%>
                </td>
                <td class="tcolumna2">
                    <%=Html.Password("confirmPassword", Adapting.Core.Membership.User.DefaultPassword, new { size = "30" })%>
                    <%=Html.ValidationMessage("confirmPassword")%>
                    <%=Html.HelpTooltip("ConfirmPasswordHelp", 0)%>
                </td>
            </tr>
             <tr>
                <td class="tcolumna1">
                    <%=Html.Label(Model.Item, "ExpirationLogOnDate", Html.Resource("Core, LogOnExpirationDate"))%>
                </td>
                <td class="tcolumna2">
                    <%= Model.Item.LogOnExpirationDate.HasValue ? Model.Item.LogOnExpirationDate.Value.ToLocalTime().ToString() : Html.Resource("Core, NoExpiration")%>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Label(Model.Item, "DeactivationDate", Html.Resource("Core, DeactivationDate"))%>
                </td>
                <td class="tcolumna2">
                    <%= Model.Item.DeactivationDate.HasValue ? Model.Item.DeactivationDate.Value.ToLocalTime().ToString() : Html.Resource("Core, NoDeactivationDate")%>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1"><%=Html.Label(Model.Item, "defaultLanguage", Html.Resource("Core, language"))%></td>
                <td class="tcolumna2">
                    <%= Html.DropDownList("defaultLanguage", Model.AvailableLanguages)%>
                </td>
            </tr>
            <%if (Model.Item.Roles.Count > 0)
            {%>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Resource("Core, Roles")%>:
                </td>
                <td class="tcolumna2">
                    <ul>
                        <%foreach (Role role in Model.Item.Roles.Where(x => !x.Hidden))
                        {%>
                        <li>
                            <%=role.Name %>
                        </li>
                        <%}%>
             
                    </ul>
                </td>
            </tr>
             <%}%>
            <%if (Model.Item.Organizations.Count > 0 && GlobalSettings.Current.HasOrganizations)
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
                                <%=organization.Name %>
                            </li>
                            <%}%>
                    </ul>
                </td>
            </tr>
             <%}%>
                         <tr>
                <td class="tcolumna1">
                    <%=Html.Resource("Core, LastLogOnDate")%>:
                </td>
                <td class="tcolumna2">
                    <%= Model.Item.LastLogOnDate != null ? Model.Item.LastLogOnDate.Value.ToLocalTime().ToString() : string.Empty%>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Resource("Core, LastFailedLoginAttempt")%>:
                </td>
                <td class="tcolumna2">
                    <%= Model.Item.LastLoginAttempt != null ? Model.Item.LastLoginAttempt.Value.ToString() : string.Empty %>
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
            <tr>
                <td></td>
                <td class="tcolumna2">
                    <%= Html.CheckBox("allowMailing", Model.Item.AllowMailing) %> &nbsp;
                    <%=Html.Resource("Core, ReceiveNotificationsAccount")%>
                </td>
            </tr>
            <%= Html.Hidden("userType", Model.Item.UserType.Id) %>
            <%= Html.Hidden("userName", Model.Item.UserName) %>
            <%=Html.Hidden("Roles", Model.Item.Roles.ToStringList(s => s.Id)) %>
            <%=Html.Hidden("Organizations", Model.Item.Organizations.ToStringList(s => s.Id)) %>
        </table> 

        <div class="clausula">
            <%=Html.Resource("Core, LOPD", "Adapting", "Charles Robert Darwin") %>
        </div>
    </div> 
    <%= Html.CustomFields(Model.Item.UserType, Model.Item.Content, true)%>       
    <div id="Caccionesficha">
        <%= Html.AntiForgeryToken() %>
        <%= Html.Hidden("actionToRedirect", "") %>
        <%= Html.SubmitButton("saveButton", Html.Resource("Core, Save")) %>
	    <%= Html.ActionLink<HomeController>(x => x.Index(),Html.Resource("Core,Cancel")) %>
    </div>
    

    
<%} %>
    <div id="PopupUsers" title="Users"></div>      
    <script type="text/javascript">
        $(document).ready(function () {
            const Cmenu1 = document.getElementById("Cmenu1");
            Cmenu1.style.display = "none";
        });
    </script>
</asp:Content>

