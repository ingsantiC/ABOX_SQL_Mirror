<%@ Import Namespace="Adapting.Network.Web.Models" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>

<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/Home.Master" AutoEventWireup="true"
    Inherits="System.Web.Mvc.ViewPage<HomeViewModel>" %>

<asp:Content ContentPlaceHolderID="HeadHome" runat="server">
    <div id="Crastrodemigas">
        <%= Html.Resource("Core, NetworkModule") %>
        »
        <%= Html.Resource("Core, Init") %></div>
    <h1>
        <%=Html.Resource("Core, HeaderHome") %></h1>
</asp:Content>
<asp:Content ContentPlaceHolderID="IntroHome" runat="server">
    <h2>
        <%= Html.Resource("Core, NetworkModule") %>
    </h2>
    <p>
        <%= Html.Resource("Core, SystemDefinition")%>
    </p>
    <div class="Cintroduccionseccion">
        <div class="imagenseccion">
            <%=HttpUtility.HtmlDecode(Html.ActionLink(Html.EntityLogo("Users", "").ToString(), "List", "Users").ToString())%>
        </div>
        <div class="datosseccion">
            <p>
                <%= HttpUtility.HtmlDecode(Html.ActionLink(string.Format("<strong>{0}</strong>",Html.Resource("Core, Users")), "List", "Users", new { filtered = true, state = "enabled", area="Network" }, new { }).ToString())%>
                <%=Html.HelpTooltip("UsersHelp", 0)%><br />
                <%= Html.Resource("Core, UsersDefinition") %>
            </p>
            <ul>
                <li>
                    <%= Html.ActionLink(Html.Resource("Core, List"), "List", "Users", new { filtered = true, state = "enabled", area="Network" }, new { })%>
                </li>
                <li>
                    <%= Html.ActionLink(Html.Resource("Core, New"),"New", "Users", new {area="Network"},new {})%>
                </li>
            </ul>
        </div>
    </div>
    <div class="Cintroduccionseccion">
        <div class="imagenseccion">
            <%=HttpUtility.HtmlDecode(Html.ActionLink(Html.EntityLogo("Roles", "").ToString(), "List", "Roles").ToString())%>
        </div>
        <div class="datosseccion">
            <p>
                <%= HttpUtility.HtmlDecode(Html.ActionLink(string.Format("<strong>{0}</strong>", Html.Resource("Core, Roles")), "List", "Roles", new { area = "Network" }, new { }).ToString())%>
                <%=Html.HelpTooltip("RolesHelp",0)%><br />
                <%= Html.Resource("Core, RolesDefinition") %>
            </p>
            <ul>
                <li>
                    <%= Html.ActionLink(Html.Resource("Core, List"), "List", "Roles", new { area = "Network" }, new { })%></li>
                <li>
                    <%= Html.ActionLink(Html.Resource("Core, New"), "New", "Roles", new { area = "Network" }, new { })%></li>
            </ul>
        </div>
    </div>
    <div class="Cintroduccionseccion">
        <div class="imagenseccion">
            <%=HttpUtility.HtmlDecode(Html.ActionLink(Html.EntityLogo("Organizations", "").ToString(), "List", "Organizations").ToString())%>
        </div>
        <div class="datosseccion">
            <p>
                <%= HttpUtility.HtmlDecode(Html.ActionLink(string.Format("<strong>{0}</strong>", Html.Resource("Core, Organizations")), "List", "Organizations", new { area = "Network" }, new { }).ToString())%>
                <%=Html.HelpTooltip("OrganizationsHelp",0)%><br />
                <%= Html.Resource("Core, OrganizationsDefinition") %>
            </p>
            <ul>
                <li>
                    <%= Html.ActionLink(Html.Resource("Core, List"), "List", "Organizations", new { area = "Network" }, new { })%></li>
                <li>
                    <%= Html.ActionLink(Html.Resource("Core, New"), "New", "Organizations", new { area = "Network" }, new { })%></li>
            </ul>
        </div>
    </div>
    <div class="Cintroduccionseccion">
        <div class="imagenseccion">
            <%=HttpUtility.HtmlDecode(Html.ActionLink(Html.EntityLogo("Schemas", "").ToString(), "List", "Schemas").ToString())%>
        </div>
        <div class="datosseccion">
            <p>
                <%= HttpUtility.HtmlDecode(Html.ActionLink(string.Format("<strong>{0}</strong>", Html.Resource("Core, Metadatas")), "List", "Schemas", new { area = "Network" }, new { }).ToString())%>
                <%=Html.HelpTooltip("MetadataHelp",0)%><br />
                <%= Html.Resource("Core, MetadatasDefinition") %>
            </p>
            <ul>
                <li>
                    <%= Html.ActionLink(Html.Resource("Core, List"), "List", "Schemas", new { area = "Network" }, new { })%></li>
                <li>
                    <%= Html.ActionLink(Html.Resource("Core, New"), "New", "Schemas", new { area = "Network" }, new { })%></li>
            </ul>
        </div>
    </div>
    <div class="Cintroduccionseccion">
        <div class="imagenseccion">
            <%=HttpUtility.HtmlDecode(Html.ActionLink(Html.EntityLogo("SiteViews", "").ToString(), "List", "SiteViews").ToString())%>
        </div>
        <div class="datosseccion">
            <p>
                <%= HttpUtility.HtmlDecode(Html.ActionLink(string.Format("<strong>{0}</strong>", Html.Resource("Core, SiteViews")), "List", "SiteViews", new { area = "Network" }, new { }).ToString())%>
                <%=Html.HelpTooltip("SiteViewsHelp",0)%><br />
                <%= Html.Resource("Core, SiteViewsDefinition") %>
            </p>
            <ul>
                <li>
                    <%= Html.ActionLink(Html.Resource("Core ,List"), "List", "SiteViews", new { area = "Network" }, new { })%></li>
                <li>
                    <%= Html.ActionLink(Html.Resource("Core, New"), "New", "SiteViews", new { area = "Network" }, new { })%></li>
            </ul>
        </div>
    </div>
</asp:Content>
<asp:Content ContentPlaceHolderID="Searcher" runat="server">
    <% using (Html.BeginForm("Search", "Search", FormMethod.Get, new { Id = "form", Name = "form" }))
       { %>
    <%//= Html.DropDownList("entity", new SelectList(Model.KnownEntities, "Key", "Value"))%>
    <%= Html.TextBox("query", ViewData["query"] ?? Html.Resource("Core, Search") + "...")%>
    <%= Html.Hidden("module", "Network")%>
    <%= Html.Hidden("entities","user,role,organization,usergroup,contact") %>
    <select name="entitySelected" id="entitySelected">
        <option value=""><%= Html.Resource("Core, SelectEntityInSearch") %></option>
        <option value="Contact">Contactos</option>
        <option value="Organization">Organizaciones</option>
        <option value="Role">Roles</option>
        <option value="User">Usuarios</option>
        <option value="Usergroup">Grupos de usuarios</option>
    </select>
    <%= Html.SubmitButton("search", Html.Resource("Core, Search"))%>
    <span id="vermasbusqueda">
        <%=Html.ActionLink(Html.Resource("Core, GotoEntity", Html.Resource("Core, AdvancedSearch")), "AdvancedSearch", "Search", new { module = "Network", entity = "user" }, new { Class = "vermas searchLink" })%>
    </span>
    <% } %>
    <script type="text/javascript">
        var defaultText = '<%= Html.Resource("Core, Search")+"..." %>';
        $('#query').focus(function () { if ($(this).val() == defaultText) $(this).val(''); });
    </script>
</asp:Content>
<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <% 
        Html.RenderAction("LastEventsLog", "EventLog", new { area = "Network", title = Html.Resource("Core, LastActions"), module = "Core" }); %>
    <% Html.RenderAction("MyLastEventsLog", "EventLog", new { area = "Network", title = Html.Resource("Core, MyLastActions"), module = "Core", username = this.ViewContext.HttpContext.User.Identity.Name }); %>
    <br />
    <%Html.RenderAction("HomeStats", "NetworkStats", new { area = "Network" }); %>
    <br />

</asp:Content>
