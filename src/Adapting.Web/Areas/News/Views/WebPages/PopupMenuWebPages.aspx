<%@ Page Language="C#" MasterPageFile="~/Views/Shared/SinglePopupSelector.Master" Inherits="System.Web.Mvc.ViewPage<Adapting.News.Models.WebPagePopupViewModel>" %>

<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="MvcContrib.UI.Grid" %>
<%@ Import Namespace="MvcContrib.Pagination" %>

<asp:Content ContentPlaceHolderID="ItemList" ID="BodyContent" runat="server">
    <%= Html.Include().Scripts(new[] { "ListFunctions.js" }).Join().Compress().Render()%>
    <script type="text/javascript">
        $(document).ready(function () {
            LoadWebPage($("#selectedPageId").val());
            
            $(".webPageLink").live('click', function () {
                var id = $(this).attr("id");
                LoadWebPage(id);
            });

            $(".item_check").live('click', function () {
                var id = $(this).val();
                LoadWebPage(id);
            });

        });

        function LoadWebPage(id) {
            $("#Ccontenidocontenidopopup #Ctextocontenido #popupPagina #Cvistapagina").load(AppConfig.baseUrl + "News/WebPages/Render #Ctextocontenido", { Id: id })
        }

    </script>
    <div id="popupPagina" style="width: 100%">
        <div id="Cvistalistado">
            <div id="WebPagesFiltros" class="Filtros">
                <fieldset id="Filtroscampos1">
                    <% Html.RenderPartial("ListFilter", Model.Filter); %>
                    <%= Html.Button("ApplyFilter", Html.Resource("Core, ApplyFilter"), HtmlButtonType.Button, "Search('" + Model.SelectedIds + "','WebPages','" + Url.Action("ShowPopupMenuWebPages", "WebPages") + "')")%>
                    <% if (Model.Filter.IsActive)
                       {%>
                    <%=Html.Button("RemoveFilter", Html.Resource("Core, ResetFilter"), HtmlButtonType.Button, "ResetFilter('" + Model.SelectedIds + "','WebPages','" + Url.Action("ShowPopupMenuWebPages", "WebPages") + "');$(\"#state\").val('enabled');")%>
                    <%}%>
                </fieldset>
            </div>
            <br />
            <div id="WebPagesPopupListContent">
                <%=Html.ExtendedPager(Model.All.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize), Html.Resource("News, WebPages"), true, Model.Filter.IsActive, true, "WebPagesPopup", string.Empty)%>
                <% Html.Grid(Model.All.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize)).Columns(column =>
                                         {
                                             column.For(p => Html.CheckBox("webPage_" + p.Id, Model.Selected.Contains(p), new { value = p.Id, Class = "item_check" }).ToString()).Named(Html.CheckBox("check_all", false, new { Class = "check_all" }).ToString()).HeaderAttributes(new Hash(Class => "tcolumnapeq", scope => "col")).Encode(false);
                                             column.For(p => string.Format("<span id=\"line-webPage_{0}\"><a href='#' id='{0}' class='webPageLink'>{1}</a></span>", p.Id, p.Title.SingleString)).Named(Html.Resource("News, Title")).HeaderAttributes(new Hash(scope => "col")).Encode(false);
                                         }).Render();
                %>
                <%=Html.ExtendedPager(Model.All.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize), Html.Resource("News, WebPages"), false, Model.Filter.IsActive, true, "WebPagesPopup", string.Empty)%>
            </div>
        </div>

        <h1>Vista previa</h1>
        <div id="Cvistapagina" >
            <%=Html.Hidden("selectedPageId",Model.WebPage == null? string.Empty:Model.WebPage.Id.ToString()) %>
        </div>

        </div>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="SelectedList" runat="server">
    <div id="webPage-picker-target-list" class="picker-target-list">
        <% foreach (var webPages in Model.Selected)
           {%>
        <span class="row" id="target-webPage_<%= webPages.Id %>">
            <%= webPages.Title.SingleString%></span>
        <% } %>
    </div>
</asp:Content>
