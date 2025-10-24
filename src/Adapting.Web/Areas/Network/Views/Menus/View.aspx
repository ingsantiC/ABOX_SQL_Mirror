<%@ Import Namespace="Adapting.Network.Models.Portal"%>
<%@ Import Namespace="System.Threading" %>
<%@ Import Namespace="Adapting.Core.Portal" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>

<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master"
    AutoEventWireup="true" Inherits="System.Web.Mvc.ViewPage<Adapting.Network.Models.Portal.MenuFormViewModel>" %>
<%@ Import Namespace="Adapting.Core.Membership" %>

<asp:Content ID="ContentUserHead" ContentPlaceHolderID="Head" runat="server">
   
    <script type="text/javascript">
        $(document).ready(function () {
            if ($("#webPageId").val() != "") {
                $.ajax({
                    url: AppConfig.baseUrl + "News/WebPages/GetWebPageName",
                    type: 'post',
                    dataType: "json",
                    data: 'entryId=' + $("#webPageId").val(),
                    success: function (data) {
                        $("#webPageName").text(data);
                    }
                });
            }
        });
    </script>
</asp:Content>



<asp:Content ID="ContentViewUser" ContentPlaceHolderID="MainContent" runat="server">
    <%=Html.Hidden("webPageId", Model.Item.StaticContent != null ? Model.Item.StaticContent.Id.ToString() : string.Empty) %>
    <div class="tabs">
        <ul>
            <li><a href="#tabBasicData" id="atabBasicData" class="selected">
                <%= Html.Resource("Core, BasicData") %></a></li></ul>
    </div>
    <div id="tabBasicData" class="tab-content">
        <table class="grid">
            <tr>
                <td class="tcolumna1">
                    <%=Html.Resource("Core, Code") %>:
                </td>
                <td class="tcolumna2">
                    <%=Model.Item.Code%>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Resource("Core, Name") %>:
                </td>
                <td class="tcolumna2">
                    <strong>
                        <%=Model.Item.Name.SingleString%></strong>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1">
                    <%=Html.S("Module") %>:
                </td>
                <td class="tcolumna2">
                    <%= Model.Item.ModuleName %>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Resource("Core, SiteView")%>:
                </td>
                <td class="tcolumna2">
                    <%= Model.Item.SiteView.Name %>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Resource("Core, Roles")%>:
                </td>
                <td class="tcolumna2">
                    <%= Model.Item.ViewRoles.ConcatCollectionNames<Role>(-1) %>
                </td>
            </tr>       
            <tr>
                <td class="tcolumna1">
                    <%= Html.S("DefaultRouteMenu") %>:
                </td>
                <td class="tcolumna2">
                <% if (Model.LinkType == LinkType.Internal)
                   {
                       var area = Model.Item.ModuleName == "Network" ? "Core" : Model.Item.ModuleName;
                       %>
                    <a href="<%= Url.Content("~") + area + "/" + Model.Item.DefaultRoute %>"><%= Url.Content("~") + Model.Item.DefaultRoute %></a>
                <%}
                 if (Model.LinkType == LinkType.External)
                 {%>
                    <a href="<%= Model.Item.DefaultRoute%>" target="<%= Model.Item.DefaultRouteTarget %>"><%= Model.Item.DefaultRoute%></a>
                <%}
                 if (Model.LinkType == LinkType.WebPage)
                 {%>
                    <span id="webPageName"></span>
                <%} %>
                </td>
            </tr>
            <%
                if (Model.Item.RootEntry != null)
                {
                    if (Model.Item.RootEntry.ChildEntries.Any())
                    {
            %>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Resource("Core, MenuEntries") %>:
                </td>
                <td class="tcolumna2">
                    <div id="Entradasmenu">
                        <ul id="entriesLevel1" class="dragdroplist">
                            <%
                                // TODO :: limitado a 3 niveles de entradas, estudiar hacerlo recursivo en un futuro
                                // **************** Nivel 1 *****************
                                foreach (MenuEntry entryLevel1 in Model.Item.RootEntry.ChildEntries)
                                {
                            %>
                            <li id="lin1<%= entryLevel1.Id %>" class="item">
                                <div class="header">
                                    <span class="entryleveltitle">
                                        <%= entryLevel1.Name.ToString(Thread.CurrentThread.CurrentCulture.Name)%>
                                        <%= !entryLevel1.Active ? "[Activo]" : "[Inactivo]" %>
                                    </span>
                                </div>
                                <div class="content">
                                    <% if (entryLevel1.ChildEntries.Count != 0)
                                       {%>
                                    <ul id="entriesLevel2_<%= entryLevel1.Id %>">
                                        <%  // **************** Nivel 2 *****************
                                            foreach (MenuEntry entryLevel2 in entryLevel1.ChildEntries)
                                            {
                                        %>
                                        <li id="lin2<%= entryLevel2.Id %>">
                                        <span class="entryleveltitle">
                                            <%= entryLevel2.Name.ToString(Thread.CurrentThread.CurrentCulture.Name)%>
                                            <%= !entryLevel2.Active ? "[Activo]" : "[Inactivo]" %>
                                        </span><span>
                                            <% if (entryLevel2.ChildEntries.Count != 0)
                                               {%>
                                            <ul id="entriesLevel3_<%= entryLevel2.Id %>">
                                                <%
                                               
                                                    // **************** Nivel 3 *****************
                                                    foreach (MenuEntry entryLevel3 in entryLevel2.ChildEntries)
                                                    {
                                                %>
                                                <li id="lin3<%= entryLevel3.Id %>">
                                                    <span class="entryleveltitle">
                                                        <%= entryLevel3.Name.ToString(Thread.CurrentThread.CurrentCulture.Name)%>
                                                        <%= !entryLevel3.Active ? "[Activo]" : "[Inactivo]" %>
                                                    </span>
                                                </li>
                                                <%
                                                    }
                                                %>
                                            </ul>
                                            <%}%>
                                        </span></li>
                                        <%
                                            }
                                        %>
                                    </ul>
                                    <%}%>
                                </div>
                            </li>
                            <%
                                }
                            %>
                        </ul>
                    </div>
                </td>
            </tr>
            <%
                }
                }%>
        </table>
    </div>
    <!-- Fin #tabBasicData -->
    <% Html.RenderPartial("ViewActions", Model); %>
</asp:Content>
<asp:Content ContentPlaceHolderID="OtherActionsContent" ID="UserActionsContent" runat="server">
    <%= Html.DrawRelatedActionBox(Model.RelatedActions) %>
</asp:Content>
