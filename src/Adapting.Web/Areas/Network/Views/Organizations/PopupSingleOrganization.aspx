<%@ Import Namespace="MvcContrib.UI.Grid" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="MvcContrib.Pagination" %>
<%@ Import Namespace="Adapting.Network.Models.Membership" %>

<%@ Page Language="C#" MasterPageFile="~/Views/Shared/SinglePopupSelector.Master"
    Inherits="System.Web.Mvc.ViewPage<OrganizationPopupViewModel>" %>

<asp:Content ContentPlaceHolderID="ItemList" ID="OrganizationListContent" runat="server">
    <div id="<%=Model.LabelName %>Filtros" class="Filtros">
        <fieldset id="Filtroscampos1">
            <%Html.RenderPartial("ListFilter", Model.Filter); %>
            <%=Html.Hidden("orderBy", !string.IsNullOrEmpty(Model.ListInfo.SortColumn)?string.Format("{0},{1}",Model.ListInfo.SortColumn,Model.ListInfo.SortAscending.ToString().ToLower()):"")%>
            <%= Html.Button("ApplyFilter", Html.Resource("Core, ApplyFilter"), HtmlButtonType.Button, "Search('" + Model.SelectedIds + "','" + Model.LabelName + "','" + Url.Action("ShowPopupOrganizations", "Organizations", new { singleResult = true }) + "')")%>
            <%if (Model.Filter.IsActive)
              {%>
            <%= Html.Button("RemoveFilter", Html.Resource("Core, ResetFilter"), HtmlButtonType.Button, "ResetFilter('" + Model.SelectedIds + "','" + Model.LabelName + "','" + Url.Action("ShowPopupOrganizations", "Organizations", new { singleResult = true }) + "');$(\"#state\").val('enabled');")%>
            <%} %>
            <a href="javascript:;" id="showFilters" class="vermas" <% if(((OrganizationsFilter)Model.Filter).ShowFullFilter){%>
                style="display: none" <%} %>>
                <%= Html.Resource("Core, MoreFilters") %></a> <a href="javascript:;" id="hideFilters"
                    class="vermenos" <% if(!((OrganizationsFilter)Model.Filter).ShowFullFilter){%>
                    style="display: none" <%} %>>
                    <%= Html.Resource("Core, HideFilters") %></a>
        </fieldset>
    </div>
    <div id="<%=Model.LabelName %>PopupListContent">
        <%=Html.ExtendedPager(Model.All.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize), Html.Resource("Core, Organizations"), true, Model.Filter.IsActive, true, string.Format("{0}Popup", Model.LabelName), string.Empty)%>
        <%
            Html.Grid(Model.All.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize))
                .Columns(column =>
                                     {
                                         column.For(p => Html.CheckBox(Model.LabelName + "_" + p.Id, Model.Selected.Contains(p),
                                                                       new
                                                                           {
                                                                               value = p.Name,
                                                                               Class = "item_check"
                                                                           })).Named(Html.CheckBox("check_all", false, new { Class = "check_all" }).ToString()).HeaderAttributes(new Hash(Class => "tcolumnapeq", scope => "col")).Encode(false);
                                         column.For(
                                              p =>
                                              string.Format("<span id=\"line-{2}_{0}\">{1}</span>", p.Id, p.Name, Model.LabelName)).
                                              Named(Html.Resource("Core, Name")).Encode(false);
                                     }).Empty(Html.Resource("Core, NoEntityFound", Html.Resource("Core, Organizations").ToLower()))
                                    .Render();
        %>
        <%=Html.ExtendedPager(Model.All.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize), Html.Resource("Core, Organizations"), false, Model.Filter.IsActive, true, string.Format("{0}Popup", Model.LabelName), string.Empty)%>
    </div>
</asp:Content>
<asp:Content ContentPlaceHolderID="SelectedList" ID="SelectedOrganizations" runat="server">
    <div id="<%=Model.LabelName %>-picker-target-list" class="picker-target-list">
        <% foreach (var organization in Model.Selected)
           { %>
        <span class="row" id="target-<%=Model.LabelName %>_<%= organization.Id %>">
            <%= organization.Name%></span>
        <%}%>
    </div>
</asp:Content>
