<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="MvcContrib.UI.Grid" %>
<%@ Import Namespace="MvcContrib.Pagination" %>

<%@ Page Language="C#" MasterPageFile="~/Views/Shared/CheckListPopup.Master" Inherits="System.Web.Mvc.ViewPage<Adapting.Network.Models.Membership.AuthorizedContactPopupViewModel>" %>

<%@ Import Namespace="Adapting.Network.Models.Membership" %>


<asp:Content ID="scripts" ContentPlaceHolderID="ScriptSetup" runat="server">
</asp:Content>


<asp:Content ID="Content2" ContentPlaceHolderID="ItemList" runat="server">
    <div id="ContactFiltros" class="Filtros">
        <fieldset id="Filtroscampos1">
            
            <%Html.RenderPartial("ListFilter", Model.Filter); %>
            <%= Html.Hidden("orderBy", !string.IsNullOrEmpty(Model.ListInfo.SortColumn)?string.Format("{0},{1}",Model.ListInfo.SortColumn,Model.ListInfo.SortAscending.ToString().ToLower()):"")%>

            <%= Html.Button("ApplyFilter", Html.Resource("Core, ApplyFilter"), HtmlButtonType.Button, "Search('" + Model.SelectedIds + "','Contact','" + Url.Action("ShowAuthorizedContactsPopup", "Contact", new { }) + "')")%>
            
            <% if (((ContactFilter)Model.Filter).IsActive)
              {%>
                      <%= Html.Button("RemoveFilter", Html.Resource("Core, ResetFilter"), HtmlButtonType.Button, "ResetFilter('" + Model.SelectedIds + "','Contact','" + Url.Action("ShowAuthorizedContactsPopup", "Contact", new { }) + "');$(\"#type\").val();")%>
             <%} %>
        </fieldset>
    </div>

    <%= Html.Hidden("content", Model.Content == null ? Guid.Empty : Model.Content.Id)%>
    
    <div id="ContactPopupListContent">
        <%=Html.ExtendedPager(Model.All.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize), Html.Resource("Core, Contacts"), true, Model.Filter.IsActive, true, "ContactPopup", string.Empty)%>
        <% Html.Grid(Model.All.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize))
        .Columns(column =>
                                     {
                                        column.For(
                                             p =>
                                             Html.CheckBox("hContacts_" + p.Id, Model.Selected.Contains(p),
                                                           new { value = p.Code, Class = "item_check" }))
                                                            .Named(Html.CheckBox("check_all", false, new { Class = "check_all" }).ToString()).HeaderAttributes(new Hash(Class => "tcolumnapeq", scope => "col")).Encode(false);
                                         column.For(
                                             p =>
                                             string.Format("<span id=\"line-hContacts_{0}\">{1} {2}</span>", p.Id, p.FirstName, p.LastName)).
                                             Named(Html.Resource("Core, Name")).Encode(false);

                                         column.For(p => p.Email).Named(Html.Resource("Core, Email"));
                                         column.For(p => p.LOPD ? Html.Image("~/Content/Images/approve.png", Html.Resource("Core, Yes")) : Html.Image("~/Content/Images/reject.png", Html.Resource("Core, No"))).Encode(false).Named(Html.Resource("Core, AllowMailing"));

                                     })
                                    .Empty(Html.Resource("Core, NoEntityFound", Html.Resource("Core, Contacts").ToLower()))
                                    .Render(); %>
        <%=Html.ExtendedPager(Model.All.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize), Html.Resource("Core, Contacts"), false, Model.Filter.IsActive, true, "ContactPopup", string.Empty)%>

    </div>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="SelectedList" runat="server">
    <div id="hContacts-picker-target-list" class="picker-target-list">
        <% foreach (var contact in Model.Selected)
           {%>
        <span class="row" id="target-hContacts_<%= contact.Id %>">
            <%= contact.FirstName%>&nbsp;<%=contact.LastName %> </span>
        <% } %>
    </div>
</asp:Content>
<asp:Content ContentPlaceHolderID="SelectedComands" ID="SelectedComandsContent" runat="server">
    <input name="Borrar" type="submit" onclick="javaScript:checkAll('contacts', false);"
        value="Borrar selección" />
</asp:Content>
