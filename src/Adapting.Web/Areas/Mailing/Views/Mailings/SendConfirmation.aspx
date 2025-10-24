<%@ Page Language="C#" MasterPageFile="~/Views/Shared/TwoColumn.Master" Inherits="System.Web.Mvc.ViewPage<MailingFormViewModel>" %>

<%@ Import Namespace="Adapting.Mailing.Models" %>
<%@ Import Namespace="Adapting.Common.Messaging" %>
<%@ Import Namespace="Adapting.Core.Membership" %>
<%@ Import Namespace="MvcContrib.UI.Grid.ActionSyntax" %>
<%@ Import Namespace="Adapting.Mailing.Controllers" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="MvcContrib.Pagination" %>
<%@ Import Namespace="MvcContrib.UI.Grid" %>
<%@ Import Namespace="Adapting.Mailing" %>

<asp:Content ContentPlaceHolderID="Head" ID="HeadContent" runat="server">
    <%= Html.Include().Scripts(new[] { "ui.tabs.js", "EditFunctions.js", "PopupLib.js", "TabFunctions.js", "ListFunctions.js" }).Join().Compress().Render()%>
    <script type="text/javascript">

        $(document).ready(function () {
            $("#mailistTabs").tabs();

        });

        function NextStep(step) {
            $("#FormStep").val(step);
        }

        function SendMailing() {

            if (confirm('<%=Html.Resource("Mailing, SendMailWarning") %>')) {
                $("#form").submit();
            }

        }
    </script>
</asp:Content>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <%
        using (Html.BeginForm("Send", "Mailings", FormMethod.Post, new { id = "form" }))
        {%>
    <%=Html.Hidden("Id",Model.Id)%>
    <div class="tabs">
        <ul>
            <li><a href="#tabBasicData" id="atabBasicData">1.
                <%=Html.Resource("Core, BasicData")%></a> </li>
            <li><a href="#tabBasicData" id="atabSelectCertificate">2.
                <%=Html.Resource("Mailing, MailList")%></a> </li>
            <li><a href="#tabBasicData" id="atabshowContents">3.
                <%=Html.Resource("Mailing, ShowContents")%></a> </li>
            <li><a href="#tabBasicData" id="atabSelectConfirm" class="selected">4.
                <%=Html.Resource("Mailing, SendConfirmation")%></a> </li>
        </ul>
    </div>
    <div id="tabBasicData" class="tab-content">
        <div id="Criteriospermisos" style="margin-left: 15px; padding-left: 15px;">
            <%=Html.Resource("Mailing, SendConfirmationSummary") %>
        </div>
        <br />
        <table class="grid">
            <caption>
                Definición del Correo <a class="despliega" id="cap-1" href="javascript:DisplaySchema('1');">
                </a>
            </caption>
            <tbody>
                <tr>
                    <td>
                        <table style="display: none;" id="sec-table-1">
                            <tbody>
                                <tr>
                                    <td class="tcolumna1" style="width: 100px;">
                                        <%= Html.Resource("Mailing, Subject")%>
                                    </td>
                                    <td class="tcolumna2">
                                        <%=Model.Item.Subject %>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="tcolumna1" style="width: 100px;">
                                        <%= Html.Resource("Mailing, Sender")%>
                                    </td>
                                    <td class="tcolumna2">
                                        <%=Model.Item.SenderName %> &lt;<%=Model.Item.SenderEmail %>&gt;
                                    </td>
                                </tr>                               
                                <tr>
                                    <td class="tcolumna1" style="width: 100px;">
                                        <%= Html.Resource("Document, Template")%>
                                    </td>
                                    <td class="tcolumna2">
                                        <%=Model.Item.Template.Name %>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="tcolumna1" style="width: 100px;">
                                        <%=Html.Resource("Core, Message")%>
                                    </td>
                                    <td class="tcolumna2">
                                        <div style="padding-left: 15px;">
                                            <%= HttpUtility.HtmlDecode(Model.Item.Body)%>
                                        </div>
                                    </td>
                                </tr>
                                <%        
            if (Model.Item.AttachFile != null)
            {%>
                                <tr>
                                    <td class="tcolumna1" style="width: 100px;">
                                        <%= Html.Resource("Mailing, AttachFile")%>
                                    </td>
                                    <td class="tcolumna2">
                                        <%= Html.ActionLink(Model.Item.AttachFile.Name,"GetFile","File",new{Id=Model.Item.AttachFile.Id,repository= MailingModule.MailingRepository, area="Network"},new{})%>
                                        <br />
                                    </td>
                                </tr>
                                <%} %>
                            </tbody>
                        </table>
                    </td>
                </tr>
            </tbody>
        </table>
        <table class="grid">
            <caption>
                Criterios para generar el listado de correos <a class="despliega" id="cap-2" href="javascript:DisplaySchema('2');">
                </a>
            </caption>
            <tbody>
                <tr>
                    <td>
                        <table style="display: none;" id="sec-table-2">
                            <tbody>
                                <tr>
                                    <td class="tcolumna1" style="width: 100px;">
                                        <%=Html.Resource("Mailing, Criterias") %>
                                    </td>
                                    <td>
                                        <div id="mailistTabs">
                                            <ul>
                                                <li><a href="#tabs-2">
                                                    <%=Html.Resource("Core, UserTypes") %></a></li>
                                                <li><a href="#tabs-1">
                                                    <%=Html.Resource("Core, Users") %></a></li>
                                                 <li><a href="#tabs-5">
                                                    <%=Html.Resource("Core, Contacts") %></a></li>
                                                <li><a href="#tabs-3">
                                                    <%=Html.Resource("Core, Roles") %></a></li>
                                                <li><a href="#tabs-4">
                                                    <%=Html.Resource("Core, Organizations") %></a></li>
                                            </ul>
                                            <div id="tabs-1">
                                                <div id="userListContent" class="userlistadoentabs">
                                                    <%=Html.ExtendedPager(Model.Item.MailList != null && Model.Item.MailList.Users != null ? Model.Item.MailList.Users.AsPagination(Model.MailListUsersListInfo.Page, Model.MailListUsersListInfo.PageSize) : new List<User>().AsPagination(Model.MailListUsersListInfo.Page, Model.MailListUsersListInfo.PageSize),Html.Resource("Core, Users"), true, false, "user")%>
                                                    <%
//Listado de usuarios.
Html.Grid(Model.Item.MailList != null && Model.Item.MailList.Users != null ? Model.Item.MailList.Users.AsPagination(Model.MailListUsersListInfo.Page, Model.MailListUsersListInfo.PageSize) : new List<User>().AsPagination(Model.MailListUsersListInfo.Page, Model.MailListUsersListInfo.PageSize))
   .Columns(column =>
            {
                column.For(p => Html.ActionLink(p.FullName, "Show", "Users", new { Id = p.Id, Area = "Network" }, new { })).Encode(false).Named(Html.OrderbyLink<User>(Html.Resource("Core, Name"), x => x.FullName, "user"));
                column.For(p => p.Email).Named(Html.Resource("Core, Email"));
            })
   .Empty(string.Format("<span class=\"tdempty\" >{0}</span>", Html.Resource("Core, NoEntityFound", Html.Resource("Core, Users").ToLower())))
   .Render();
                                                    %>
                                                    <%=Html.ExtendedPager(Model.Item.MailList != null && Model.Item.MailList.Users != null ? Model.Item.MailList.Users.AsPagination(Model.MailListUsersListInfo.Page, Model.MailListUsersListInfo.PageSize) : new List<User>().AsPagination(Model.MailListUsersListInfo.Page, Model.MailListUsersListInfo.PageSize), Html.Resource("Core, Users"), false, false, "user")%>
                                                </div>
                                            </div>


                                            <div id="tabs-5">
                                                <div id="contactListContent" class="listadoentabs">
                        
                                                   
<%=Html.ExtendedPager(Model.Item.MailList != null && Model.Item.MailList.Contacts != null ? Model.Item.MailList.Contacts.AsPagination(Model.MailListContactsListInfo.Page, Model.MailListContactsListInfo.PageSize) : new List<Contact>().AsPagination(Model.MailListContactsListInfo.Page, Model.MailListContactsListInfo.PageSize), Html.Resource("Core, Contacts"), true, false, "contact")%>
                                                    <%


//Listado de contactos.
            Html.Grid(Model.Item.MailList != null && Model.Item.MailList.Contacts != null ? Model.Item.MailList.Contacts.AsPagination(Model.MailListContactsListInfo.Page, Model.MailListContactsListInfo.PageSize) : new List<Contact>().AsPagination(Model.MailListContactsListInfo.Page, Model.MailListContactsListInfo.PageSize))
   .Columns(column =>
            {
                column.For(p => Html.ActionLink(string.Format("{0} {1}",p.FirstName,p.LastName), "Show", "Contacts", new { Id = p.Id, Area = "Network" }, new { })).Encode(false).Named(Html.OrderbyLink<Contact>(Html.Resource("Core, Name"), x => x.FirstName, "contact"));
                column.For(p => p.Email).Named(Html.Resource("Core, Email"));
            })
   .Empty(string.Format("<span class=\"tdempty\" >{0}</span>", Html.Resource("Core, NoEntityFound", Html.Resource("Core, Contacts").ToLower())))
   .Render();
                                                    %>
                                                    <%=Html.ExtendedPager(Model.Item.MailList != null && Model.Item.MailList.Contacts != null ? Model.Item.MailList.Contacts.AsPagination(Model.MailListContactsListInfo.Page, Model.MailListContactsListInfo.PageSize) : new List<Contact>().AsPagination(Model.MailListContactsListInfo.Page, Model.MailListContactsListInfo.PageSize), Html.Resource("Core, Contacts"), false, false, "contact")%>
                                                </div>
                                            </div>


                                            <div id="tabs-2">
                                                <div id="userTypeListContent" class="listadoentabs">
                                                                                                                                                                
                                                            <%=Html.ExtendedPager(Model.Item.MailList != null && Model.Item.MailList.UserTypes != null ? Model.Item.MailList.UserTypes.AsPagination(Model.MailListUsertTypesListInfo.Page, Model.MailListUsertTypesListInfo.PageSize) : new List<UserType>().AsPagination(Model.MailListUsertTypesListInfo.Page, Model.MailListUsertTypesListInfo.PageSize), Html.Resource("Core, UserTypes"), true, false, "userType")%>                                                
                                                            <%
//Listado de tipos de usuarios
Html.Grid(Model.Item.MailList != null && Model.Item.MailList.UserTypes != null ? Model.Item.MailList.UserTypes.AsPagination(Model.MailListUsertTypesListInfo.Page, Model.MailListUsertTypesListInfo.PageSize) : new List<UserType>().AsPagination(Model.MailListUsertTypesListInfo.Page, Model.MailListUsertTypesListInfo.PageSize))
  .Columns(column =>
               {
                   column.For(p => Html.ActionLink(p.Name.SingleString, "Show", "UserTypes", new { Id = p.Id, Area = "Network" }, new { })).Encode(false).Named(Html.OrderbyLink<UserType>(Html.Resource("Core, Name"), x => x.Name.SingleString,"userType"));
                   column.For(p => p.IsPassive ? Html.Image("~/Content/Images/reject.png", Html.Resource("Core, No")) : Html.Image("~/Content/Images/approve.png", Html.Resource("Core, Yes"))).Encode(false).Named(Html.Resource("Core, Active"));
                   column.For(p => Html.Resource("Core, NumEntity", Html.Resource("Core, Users")))
                         .Action(p =>
                                     {%>
                                                    <td>
                                                        <a href="<%=Url.Action("List","Users", new { userType = p.Id.ToString() }) %>">
                                                            <%= p.Users.Count(x => x.Enabled) %></a>
                                                    </td>
                                                    <%});

                           })
                                               .Empty(string.Format("<span class=\"tdempty\" >{0}</span>", Html.Resource("Core, NoEntityFound", Html.Resource("Core, UserTypes").ToLower())))
                                               .Render();
                                                    %>
                                                    <%=Html.ExtendedPager(Model.Item.MailList != null && Model.Item.MailList.UserTypes != null ? Model.Item.MailList.UserTypes.AsPagination(Model.MailListUsertTypesListInfo.Page, Model.MailListUsertTypesListInfo.PageSize) : new List<UserType>().AsPagination(Model.MailListUsertTypesListInfo.Page, Model.MailListUsertTypesListInfo.PageSize), Html.Resource("Core, UserTypes"), false, false, "userType")%>
                                                </div>
                                            </div>
                                            <div id="tabs-3">
                                                <div id="roleListContent" class="listadoentabs">
                                                    <%=Html.ExtendedPager(Model.Item.MailList != null && Model.Item.MailList.Roles != null ? Model.Item.MailList.Roles.AsPagination(Model.MailListRolesListInfo.Page, Model.MailListRolesListInfo.PageSize) : new List<Role>().AsPagination(Model.MailListRolesListInfo.Page, Model.MailListRolesListInfo.PageSize), Html.Resource("Core, Roles"), true, false, "role")%>
                                                    <%
//Listado de roles.
Html.Grid(Model.Item.MailList != null && Model.Item.MailList.Roles != null ? Model.Item.MailList.Roles.AsPagination(Model.MailListRolesListInfo.Page, Model.MailListRolesListInfo.PageSize) : new List<Role>().AsPagination(Model.MailListRolesListInfo.Page, Model.MailListRolesListInfo.PageSize))
.Columns(column =>
            {
                column.For(p => Html.ActionLink(p.Name, "Show", "Roles", new { Id = p.Id, Area = "Network" }, new { })).Encode(false).Named(Html.OrderbyLink<Role>(Html.Resource("Core, Name"), x => x.Name,"role"));
                column.For(p => p.Code).Named(Html.OrderbyLink(Html.Resource("Core, Code"), "Code","role"));
                column.For(p => Html.Resource("Core, NumEntity", Html.Resource("Core, Users")))
                          .Action(p =>
                                {%>
                                                    <td>
                                                        <a href="<%=Url.Action("List","Users", new {filtered="true", role=p.Id.ToString()}) %>">
                                                            <%= p.Users.Count%></a>
                                                    </td>
                                                    <%});
                            column.For(p => p.UserTypes).Named(Html.Resource("Core, Type"));
                        })
                                             .Empty(string.Format("<span class=\"tdempty\" >{0}</span>", Html.Resource("Core, NoEntityFound", Html.Resource("Core, Roles").ToLower())))
                                             .Render(); 
                                
                                                    %>
                                                    <%=Html.ExtendedPager(Model.Item.MailList != null && Model.Item.MailList.Roles != null ? Model.Item.MailList.Roles.AsPagination(Model.MailListRolesListInfo.Page, Model.MailListRolesListInfo.PageSize) : new List<Role>().AsPagination(Model.MailListRolesListInfo.Page, Model.MailListRolesListInfo.PageSize), Html.Resource("Core, Roles"), false, false, "role")%>
                                                </div>
                                            </div>
                                            <div id="tabs-4">
                                                <div id="organizationListContent" class="listadoentabs">
                                                    <%=Html.ExtendedPager(Model.Item.MailList != null && Model.Item.MailList.Organizations != null ? Model.Item.MailList.Organizations.AsPagination(Model.MailListOrganizationsListInfo.Page, Model.MailListOrganizationsListInfo.PageSize) : new List<Organization>().AsPagination(Model.MailListOrganizationsListInfo.Page, Model.MailListOrganizationsListInfo.PageSize), Html.Resource("Core, Organizations"), true, false, "organization")%>
                                                    <%
//Listado de organizaciones
Html.Grid(Model.Item.MailList != null && Model.Item.MailList.Organizations != null ? Model.Item.MailList.Organizations.AsPagination(Model.MailListOrganizationsListInfo.Page, Model.MailListOrganizationsListInfo.PageSize) : new List<Organization>().AsPagination(Model.MailListOrganizationsListInfo.Page, Model.MailListOrganizationsListInfo.PageSize))
    .Columns(column =>
                 {
                     column.For(p => Html.ActionLink(p.Name, "Show", "Organizations", new { Id = p.Id, Area = "Network" }, new { })).Encode(false).Named(Html.OrderbyLink<Organization>(Html.Resource("Core, Name"), x => x.Name,"organization"));
                     column.For(p => Html.Resource("Core, NumEntity", Html.Resource("Core, Users"))).Action(
                             p =>
                             {%>
                                                    <td>
                                                        <a href="<%=Url.Action("List","Users",new{organization=p.Id.ToString() }) %>">
                                                            <%= p.Users.Count%></a>
                                                    </td>
                                                    <%});
                             })
                                       .Empty(string.Format("<span class=\"tdempty\" >{0}</span>", Html.Resource("Core, NoEntityFound", Html.Resource("Core, Organizations").ToLower())))
                                       .Render();
                                                    %>
                                                    <%=Html.ExtendedPager(Model.Item.MailList != null && Model.Item.MailList.Organizations != null ? Model.Item.MailList.Organizations.AsPagination(Model.MailListOrganizationsListInfo.Page, Model.MailListOrganizationsListInfo.PageSize) : new List<Organization>().AsPagination(Model.MailListOrganizationsListInfo.Page, Model.MailListOrganizationsListInfo.PageSize), Html.Resource("Core, Organizations"), false, false, "organization")%>
                                                </div>
                                            </div>
                                        </div>
                                    </td>
                                </tr>
                            </tbody>
                        </table>
                    </td>
                </tr>
            </tbody>
        </table>
        <table class="grid">
            <caption>
                Lista de correos <a class="desplegado" id="cap-3" href="javascript:DisplaySchema('3');">
                </a>
            </caption>
            <tbody>
                <tr>
                    <td>
                        <table id="sec-table-3">
                            <tbody>
                                <tr>
                                    <td class="tcolumna1">
                                        <%= Html.Resource("Mailing, Preview")%>
                                    </td>
                                    <td class="tcolumna2">
                                        <%=Html.ActionLink(Html.Resource("Mailing, OpenPreview"), "Preview", "Mailings", new { Id = Model.Item.Id }, new { Class = "vermas", rel = "external" })%>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="tcolumna1">
                                        <%= Html.Resource("Mailing, MailListResult")%>
                                    </td>
                                    <td>
                                        <%= Html.Hidden("addressesorderBy", !string.IsNullOrEmpty(Model.AddressesListInfo.SortColumn) ? string.Format("{0},{1}", Model.AddressesListInfo.SortColumn, Model.AddressesListInfo.SortAscending.ToString().ToLower()) : "")%>
                                        <div id="addressesListContent">
                                            <div class="listadoentabs">
                                                <%=Html.ExtendedPager(Model.Addresses != null && Model.Addresses != null ? Model.Addresses.AsPagination(Model.AddressesListInfo.Page, Model.AddressesListInfo.PageSize) : new List<ISingleAddress>().AsPagination(Model.AddressesListInfo.Page, Model.AddressesListInfo.PageSize), Html.Resource("Mailing, Addresses"), true, false, "addresses")%>
                                                <%
            Html.Grid(Model.Addresses != null && Model.Addresses != null ? Model.Addresses.AsPagination(Model.AddressesListInfo.Page, Model.AddressesListInfo.PageSize) : new List<ISingleAddress>().AsPagination(Model.AddressesListInfo.Page, Model.AddressesListInfo.PageSize))
               .Columns(column =>
                        {
                            column.For(p => p.Address).Encode(false).Named(Html.OrderbyLink(Html.Resource("Core, Email"), "Address", "addresses"));
                            column.For(p => p.Name).Named(Html.OrderbyLink(Html.Resource("Core, Name"), "Name", "addresses"));
                            column.For(p => Html.Image("~/Content/Images/approve.png", Html.Resource("Core, Yes"))).Encode(false).Named(Html.Resource("Mailing, LOPD")).HeaderAttributes(new Hash(Class => "tcolumnamed", scope => "col"));

                        })
               .Empty(string.Format("<span class=\"tdempty\" >{0}</span>", Html.Resource("Core, NoEntityFound", Html.Resource("Core, Users").ToLower())))
               .Render();
                                                %>
                                                <%=Html.ExtendedPager(Model.Addresses != null && Model.Addresses != null ? Model.Addresses.AsPagination(Model.AddressesListInfo.Page, Model.AddressesListInfo.PageSize) : new List<ISingleAddress>().AsPagination(Model.AddressesListInfo.Page, Model.AddressesListInfo.PageSize), Html.Resource("Mailing, Addresses"), false, false, "addresses")%>
                                            </div>
                                        </div>
                                    </td>
                                </tr>
                            </tbody>
                        </table>
                    </td>
                </tr>
            </tbody>
        </table>
    </div>
    <div id="Caccionesficha">
        <%= Html.AntiForgeryToken() %>
        <%= Html.Hidden("actionToRedirect", "") %>
        <%=Html.Hidden("FormStep")%>
        <%= Html.Button("gotoBasicData", "<< " + Html.Resource("Mailing, GotoBasicData"), HtmlButtonType.Button,string.Format("javaScript:window.location='{0}';",Url.Action("Edit","Mailings",new{Id=Model.Id})))%>
        <%= Html.Button("gotoMailList", "< " + Html.Resource("Mailing, GotoMailList"), HtmlButtonType.Button, string.Format("javaScript:window.location='{0}';", Url.Action("ShowMailList", "Mailings", new { Id = Model.Id })))%>        
        <%= Html.Button("sendMailing", Html.Resource("Mailing, SendMailing") + " >", HtmlButtonType.Button, string.Format("javaScript:SendMailing();"))%>
        <%= Html.ActionLink<MailingsController>(x => x.List(null),Html.Resource("Core,Cancel")) %>
    </div>
    <%
        }%>
</asp:Content>
