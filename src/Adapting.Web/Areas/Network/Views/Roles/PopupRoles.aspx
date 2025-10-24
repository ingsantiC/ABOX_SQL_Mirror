<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="MvcContrib.UI.Grid" %>
<%@ Import Namespace="MvcContrib.Pagination" %>
<%@ Import Namespace="Adapting.Network.Models.Membership" %>

<%@ Page Language="C#" MasterPageFile="~/Views/Shared/CheckListPopup.Master" Inherits="System.Web.Mvc.ViewPage<RolePopupViewModel>" %>
<%@ Import Namespace="Adapting.Core.Web.Settings" %>

<asp:Content ContentPlaceHolderID="ScriptSetup" ID="ScriptContent" runat="server">
</asp:Content>

<asp:Content ContentPlaceHolderID="ItemList" ID="RolListContent" runat="server">
    <div id="RolesFiltros" class="Filtros">
        <fieldset id="Filtroscampos1">
            <%Html.RenderPartial("ListFilter", Model.Filter); %>
            <%=Html.Hidden("orderBy", !string.IsNullOrEmpty(Model.ListInfo.SortColumn)?string.Format("{0},{1}",Model.ListInfo.SortColumn,Model.ListInfo.SortAscending.ToString().ToLower()):"")%>
        
            <%= Html.Button("ApplyFilter", Html.Resource("Core, ApplyFilter"), HtmlButtonType.Button, "Search('" + Model.SelectedIds + "','Roles','" + Url.Action("ShowPopupRoles", "Roles") + "')")%>
            
            <%if (Model.Filter.IsActive)
            {%>
                <%=Html.Button("RemoveFilter", Html.Resource("Core, ResetFilter"), HtmlButtonType.Button,"ResetFilter('" + Model.SelectedIds + "','Roles','" +Url.Action("ShowPopupRoles", "Roles", new {defaultUserType = ((RoleFilter) Model.Filter).DefaultUserType}) + "');$(\"#state\").val('enabled');")%>
            <%}%>
        </fieldset>
        
        
    </div>
    <div id="RolesPopupListContent">
        <%=Html.ExtendedPager(Model.All.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize), Html.Resource("Core, Roles"), true, Model.Filter.IsActive, true, "RolesPopup",string.Empty)%>
        <%
            Html.Grid(Model.All.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize))
                .Columns(column =>
                                             {
                                                 

                                                 column.For(p => Html.CheckBox(Model.LabelName+"_" + p.Id, Model.Selected.Contains(p),
                                                                               new { value = p.Name, Class = "item_check" })).Named(Html.CheckBox("check_all", false, new { Class = "check_all" }).ToString()).HeaderAttributes(new Hash(Class => "tcolumnapeq", scope => "col")).Encode(false);
                                                 column.For(
                                                     p =>
                                                     string.Format("<span id=\"line-"+Model.LabelName+"_{0}\">{1}</span>", p.Id, p.Name)).
                                                     Named(Html.Resource("Core, Name")).Encode(false);
                                                 column.For(p=>p.Code).Named(Html.Resource("Core, Code"));
                                                 if (GlobalSettings.Current.HasUserTypes)
                                                 {
                                                     column.For(p => p.Name.ConcatEntityNames(p.UserTypes, 30)).Named(Html.Resource("Core, UserTypes")).Encode(false);
                                                 }
                                             }).Empty(Html.Resource("Core, NoEntityFound", Html.Resource("Core, Roles").ToLower()))
                                            .Render();
        %>
        <%=Html.ExtendedPager(Model.All.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize), Html.Resource("Core, Roles"), false, Model.Filter.IsActive, true, "RolesPopup",string.Empty)%>
    </div>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="SelectedList" runat="server">
    <div id="<%=Model.LabelName%>-picker-target-list" class="picker-target-list">
        <% foreach (var role in Model.Selected)
           {%>
        <span class="row" id="target-<%=Model.LabelName%>_<%= role.Id %>">
            <%= role.Name %></span>
        <% } %>
    </div>
</asp:Content>
<asp:Content ContentPlaceHolderID="SelectedComands" ID="SelectedComandsContent" runat="server">
    <input name="Borrar" type="submit" onclick="javaScript:resetselectedtargets()"
        value="Borrar selección" />
</asp:Content>
