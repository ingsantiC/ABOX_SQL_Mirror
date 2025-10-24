<%@ Import Namespace="Adapting.Core.Membership" %>
<%@ Import Namespace="System.Globalization" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>

<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master"
    AutoEventWireup="true" Inherits="System.Web.Mvc.ViewPage<Adapting.Network.Web.Models.Portal.SiteViewViewModel>" %>

<%@ Import Namespace="Adapting.Network" %>
<asp:Content ID="ContentViewUser" ContentPlaceHolderID="MainContent" runat="server">
    <%=Html.Include().Scripts(new[] { "TabFunctions.js"}).Join().Compress().Render()%>

    <%= Html.EntityTabs(null,Model.Item,true,"BasicData",string.Empty,"SeoData")%>
    <% = Html.Tabs(Model.RigthTabsActions,"tabs1") %>
    <div id="tabBasicData" class="tab-content">
        <table class="grid">
            <% if (Model.Id != 0)
               { %>
            <tr>
                <td class="tcolumna1">
                </td>
                <td class="tcolumna2">
                    <h3>
                        <a href="<%= Model.SiteViewUrl %>" rel="external">
                            <%= Html.Resource("Core, GoToSiteView") %></a>
                    </h3>
                </td>
            </tr>
            <%} %>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Resource("Core, Name") %>:
                </td>
                <td class="tcolumna2">
                    <%= Model.Item.Name%>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Resource("Core, Theme") %>:
                </td>
                <td class="tcolumna2">
                    <%= Model.Item.Theme%>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Resource("Core, Domain") %>:
                </td>
                <td class="tcolumna2">
                    <%= Model.Item.Domain%>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Resource("Core, DefaultRoute")%>:
                </td>
                <td class="tcolumna2">
                    <%= Model.Item.DefaultRoute %>
                </td>
            </tr>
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
                if (Model.Item.Cultures.Any())
                {%>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Resource("Core,AvailableLanguages") %>
                </td>
                <td class="tcolumna2">
                    <ul>
                        <%
                    foreach (CultureInfo culture in Model.Item.Cultures)
                    {
                        if (!string.IsNullOrEmpty(culture.Name))
                        {
                        %><li>
                            <%= culture.DisplayName%></li><%
                                }
                            }
                            %>
                    </ul>
                </td>
            </tr>
            <%} %>
            <%if (!string.IsNullOrEmpty(Model.Item.DefaultLanguage))
              { %>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Resource("Core,DefaultLanguage") %>
                </td>
                <td class="tcolumna2">
                    <%= new CultureInfo(Model.Item.DefaultLanguage).DisplayName%>
                </td>
            </tr>
            <%} %>
            <%
                if (Model.Item.Roles.Any())
                {%>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Resource("Core, Roles")%>:
                </td>
                <td class="tcolumna2">
                    <ul>
                        <%
                    foreach (Role role in Model.Item.Roles)
                    {
                        %>
                        <li>
                            <%=role.Name%></li>
                        <%
                            }
                        
                        %>
                    </ul>
                </td>
            </tr>
            <%} %>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Resource("Core, Logo")%>:
                </td>
                <td class="tcolumna2">
                    <%if (Model.Item.Logo != null)
                      {	%>
                    <%= Html.ShowImage(Model.Item.Logo.Id, NetworkModule.SiteViewLogoRepository,Model.Item.Logo.Name) %>
                    <%} %>
                </td>
            </tr>            
            <%
                if (Model.Item.Menus.Any())
                {
            %>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Resource("Core, RelatedMenus")%>:
                </td>
                <td class="tcolumna2">
                    <ul>
                        <%
                    foreach (Adapting.Core.Portal.Menu menu in Model.Item.Menus.OrderBy(x => x.Position))
                    {
                        %>
                        <li>
                            <%=Html.ActionLink(menu.Name.SingleString, "Show", "Menus", new{Id=menu.Id}, null) %>
                        </li>
                        <%
                            }
                        %>
                    </ul>
                </td>
            </tr>
            <%
                } %>
        </table>
    </div>
    <div id="tabSeoData" class="tab-content hidden_tabcontent">
        <table class="grid">
            <tr>
                <td class="tcolumna1">
                    <%=Html.Label(Model.Item, "MetaTitle", Html.Resource("Core, Title")) %>:
                </td>
                <td class="tcolumna2">
                    <%=Model.Item.MetaTitle.SingleString %>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Label(Model.Item, "MetaDescription", Html.Resource("Core, Description")) %>:
                </td>
                <td class="tcolumna2">
                    <%=Model.Item.MetaDescription.SingleString %>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Label(Model.Item, "KeyWords", Html.Resource("Core, MetaKeyWords"))%>:
                </td>
                <td class="tcolumna2">
                    <%
                        var sb = new StringBuilder();
                        foreach (var metaKeyWord in Model.Item.MetaKeyWords)
                        {
                            sb.AppendFormat("{0},", metaKeyWord.Value.SingleString);
                        }
                    %>
                    <%=sb.ToString() %>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Resource("Core, TestError404")%>:
                </td>
                <td class="tcolumna2">                   
                   <a href="<%= string.Format("{0}NotFound/Page", Model.SiteViewUrl)%>" rel="external"><%= Html.Resource("Core, TestError404Link") %></a>
                   <%= Html.HelpTooltip("Error404ConfigurationHelp", 0) %>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Resource("Core, TestError500")%>:
                </td>
                <td class="tcolumna2">
                    <a href="<%= string.Format("{0}Core/Configuration/TestError500", Model.SiteViewUrl)%>" rel="external"><%= Html.Resource("Core, TestError500Link") %></a>
                   <%= Html.HelpTooltip("Error500ConfigurationHelp", 0) %>
                </td>
            </tr>
        </table>
    </div>
    <!-- Fin #tabBasicData -->
    <% Html.RenderPartial("ViewActions", Model); %>
</asp:Content>
<asp:Content ContentPlaceHolderID="OtherActionsContent" ID="UserActionsContent" runat="server">
    <%= Html.DrawRelatedActionBox(Model.RelatedActions) %>
</asp:Content>
