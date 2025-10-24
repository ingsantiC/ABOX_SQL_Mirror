<%@ Import Namespace="MvcContrib.Pagination" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="Adapting.Network.Models.Search" %>

<%@ Page Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master" Inherits="System.Web.Mvc.ViewPage<SavedSearchListViewModel>" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <%= Html.AddScript(Url.Content("~/Content/Javascript/ListFunctions.js")) %>
                   
    <%using (Html.BeginForm("List", "SavedSearches", FormMethod.Get, new { Id = "formFilter" }))
      {%>
    <div id="Filtros">
        <fieldset id="Filtroscampos1">
            <% Html.RenderPartial("ListFilter", Model.Filter); %>
            <%= Html.SubmitButton("Apply", Html.Resource("Core, ApplyFilter"))%>
            
            <% if (Model.Filter.IsActive)
            { %>
                <%= Html.Button("Remove", Html.Resource("Core, ResetFilter"), HtmlButtonType.Button, "resetFilter();location.href='ResetFilter'")%>
            <%} %>
        </fieldset>
    </div>
    <table id="list2" class="scroll" cellpadding="0" cellspacing="0">
        <tr>
            <td>
                &nbsp;
            </td>
        </tr>
    </table>
    <div id="pager2" class="scroll" style="text-align: center;">
    </div>
    <%}%>
    <%using (Html.BeginForm("MultipleDelete", "SavedSearches", FormMethod.Post, new { id = "form" }))
      {%>
    <div id="ListContent">
        <div class="Caccioneslistado">
            <%= Html.DrawMultipleActions(Url, Model.ButtonActions, Model.DropDownActions, Model.Items.Count(), "Caccionesmultiples")%>
            <div class="Caccionesindependientes">
                <% if (Model.CanCreateSavedSearch)
                    { %>
                    <%= Html.Button("newSaveSearch", Html.Resource("Core, NewSearch"), HtmlButtonType.Button, "location.href='" + Url.Action("AdvancedSearch", "Search", new { area = "Network", module = "Document", entity = "document" }) + "'")%>
                <%} %>
            </div>
        </div>
        <%=Html.ExtendedPager(Model.Items.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize),Html.Resource("Core, SavedSearches"), true, Model.Filter.IsActive)%>
        
        <% Html.RenderPartial("Search","SavedSearchesList", Model); %>

        
        <div class="Caccioneslistado">
            <%= Html.DrawMultipleActions(Url, Model.ButtonActions, Model.DropDownActions, Model.Items.Count(), "Caccionesmultiples")%>
                        <div class="Caccionesindependientes">
                        <% if (Model.CanCreateSavedSearch)
                            { %>
                    <%= Html.Button("newSaveSearch", Html.Resource("Core, NewSearch"), HtmlButtonType.Button, "location.href='" + Url.Action("AdvancedSearch", "Search", new { area = "Network", module = "Document", entity = "document" }) + "'")%>
                         <%} %>
            </div>
        </div>
        <%=Html.ExtendedPager(Model.Items.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize), Html.Resource("Core, SavedSearches"), false, Model.Filter.IsActive)%>
    </div>
    <%} %>
</asp:Content>
