<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/SinglePopupSelector.Master"
    Inherits="System.Web.Mvc.ViewPage<Adapting.Network.Models.Contents.SchemasPopupViewModel>" %>

<%@ Import Namespace="MvcContrib.Pagination" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="MvcContrib.UI.Grid" %>
<asp:Content ID="Content1" ContentPlaceHolderID="SpecificScriptSetup" runat="server">
    <%= Html.Include().Scripts(new[] { "jquery.autocomplete.min.js", "ListFunctions.js" }).Join().Compress().Render()%>
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="ItemList" runat="server">
    <div id="SchemaFiltros" class="Filtros">
        <fieldset id="Filtroscampos1">
            <%Html.RenderPartial("ListFilter", Model.Filter); %>
            <%=Html.Hidden("orderBy", !string.IsNullOrEmpty(Model.ListInfo.SortColumn)?string.Format("{0},{1}",Model.ListInfo.SortColumn,Model.ListInfo.SortAscending.ToString().ToLower()):"")%>
            <%=Html.Hidden("entityTypeId",Model.EntityTypeId, new {Class="Except"}) %>
            <%=Html.Hidden("singlePopup",Model.SinglePopup)%>
            <%= Html.Button("ApplyFilter", Html.Resource("Core, ApplyFilter"), HtmlButtonType.Button, "Search('" + Model.SelectedIds + "','Schema','" + Url.Action("ShowSchemasPopup", "Schemas") + "')")%>
            <%if (Model.Filter.IsActive)
              {%>
            <%= Html.Button("RemoveFilter", Html.Resource("Core, ResetFilter"), HtmlButtonType.Button, "ResetFilter('" + Model.SelectedIds + "','Schema','" + Url.Action("ShowSchemasPopup", "Schemas") + "');$(\"#state\").val('enabled');")%>
            <%} %>
        </fieldset>
    </div>
    
    <div id="SchemaPopupListContent">
        <%=Html.ExtendedPager(Model.All.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize), Html.Resource("Core, Schemas"), true, Model.Filter.IsActive, true, "SchemaPopup", string.Empty)%>
        <%Html.Grid(Model.All.OrderBy(x => x.Position).AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize)).Columns(column =>
                                     {
                                         column.For(p => p.Position.ToString()).Named("#").Encode(false).HeaderAttributes(new Hash(Class => "tcolumnapeq")); ;
                                         column.For(p => Html.CheckBox("sections_" + p.Id, Model.SelectedSchemas.Contains(p), new { value = p.Name.SingleString, Class = "item_check" })).Named(Html.CheckBox("check_all", false, new { Class = "check_all" }).ToString()).HeaderAttributes(new Hash(Class => "tcolumnapeq", scope => "col")).Encode(false);
                                         column.For(p => string.Format("<span id=\"line-sections_{0}\">{1}</span>", p.Id, p.Name.SingleString)).Named(Html.Resource("Core, Name")).Encode(false);
                                     })
                                    .Empty("No existen esquemas a asociar para este tipo")
                                    .Render(); %>
        <%=Html.ExtendedPager(Model.All.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize), Html.Resource("Core, Schemas"), false, Model.Filter.IsActive, true, "SchemaPopup", string.Empty)%>
    </div>
</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="SelectedList" runat="server">
    <div id="sections-picker-target-list" class="picker-target-list">
    </div>
</asp:Content>
<asp:Content ID="Content5" ContentPlaceHolderID="SelectedComands" runat="server">
</asp:Content>
