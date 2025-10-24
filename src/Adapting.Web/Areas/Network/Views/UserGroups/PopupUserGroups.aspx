<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="MvcContrib.UI.Grid" %>
<%@ Import Namespace="MvcContrib.Pagination" %>

<%@ Page Language="C#" MasterPageFile="~/Views/Shared/CheckListPopup.Master" Inherits="System.Web.Mvc.ViewPage<Adapting.Network.Models.UserGroupPopupViewModel>" %>

<asp:Content ID="scripts" ContentPlaceHolderID="ScriptSetup" runat="server">
    <%= Html.Include().Scripts(new[] { "ListFunctions.js" }).Join().Compress().Render()%>
    <script type="text/javascript">
        $(document).ready(function()
        {
            $("[moredetails] > a[Id] ,[moredetails] > img[Id]").tooltipster({
                animation: "fade",
                delay: 500,
                theme: "my-custom-theme",
                position: "top-right",
                content: $("<strong> Cargando...<strong>"),
                functionBefore: function (origin, continueTooltip) {

                    // we'll make this function asynchronous and allow the tooltip to go ahead and show the loading notification while fetching our data
                    continueTooltip();

                    var method = origin.parent().attr("Moredetails");
                    if (method.indexOf("/") === -1) {
                        method = "Core/UserGroups/GetMinUserGroupPopupInfo";
                    }

                    // next, we want to check if our data has already been cached
                    if (origin.data("ajax") !== "cached") {
                        $.ajax({
                            type: "POST",
                            url: AppConfig.baseUrl + method,
                            data: "Id=" + origin.attr("Id"),
                            dataType: "json",
                            success: function (data) {
                                origin.tooltipster("content", $(data.reason)).data("ajax", "cached");
                            }
                        });
                    }
                }
            });
        });
    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ItemList" runat="server">
    <div id="<%=Model.LabelName %>Filtros" class="Filtros">
        <fieldset id="Filtroscampos1">
            <%Html.RenderPartial("ListFilter", Model.Filter); %>
            <%=Html.Hidden("orderBy", !string.IsNullOrEmpty(Model.ListInfo.SortColumn)?string.Format("{0},{1}",Model.ListInfo.SortColumn,Model.ListInfo.SortAscending.ToString().ToLower()):"")%>

       </fieldset>
    </div>

    <div id="<%=Model.LabelName %>PopupListContent">
        <%=Html.ExtendedPager(Model.All.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize), Html.Resource("Core, UserGroups"), true, Model.Filter.IsActive, true, string.Format("{0}Popup",Model.LabelName), string.Empty)%>
        <%
            Html.Grid(Model.All.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize))
                .Columns(column =>
                             {
                                 column.For(p => Html.CheckBox(Model.LabelName+"_" + p.Id, Model.Selected.Contains(p),
                                                                       new
                                                                           {
                                                                               value = p.Name,
                                                                               Class = "item_check" 
                                                                           })).Named(Html.CheckBox("check_all", false, new { Class = "check_all" }).ToString()).HeaderAttributes(new Hash(Class => "tcolumnapeq", scope => "col")).Encode(false);
                                         column.For(p =>string.Format("<span id=\"line-"+Model.LabelName+"_{0}\">{1}</span>", p.Id, p.Name)).Named(Html.Resource("Core, Name")).Encode(false);
                                         column.For(p => p.Users != null ? p.Users.Count() : 0 ).Named("Nº "+Html.Resource("Core, Users"));
            column.For( p => Html.Image(Url.Content("~/Content/Images/folder_info.gif"),new {Id=p.Id})).Attributes(new Func<object, object>[] { Class => "nombresubcarpeta", Moredetails => "true" }).Named(Html.Resource("Core, Users")).Encode(false);
                             }).Empty(Html.Resource("Core, NoEntityFound", Html.Resource("Core, UserGroups").ToLower())).Render();
        %>
        <%=Html.ExtendedPager(Model.All.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize), Html.Resource("Core, UserGroups"), false, Model.Filter.IsActive, true, string.Format("{0}Popup", Model.LabelName), string.Empty)%>
    </div>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="SelectedList" runat="server">
    <div id="<%=Model.LabelName %>-picker-target-list" class="picker-target-list">
        <% foreach (var organization in Model.Selected)
           { %>
        <span class="row" id="target-<%=Model.LabelName %>_<%= organization.Id %>">
            <%= organization.Name%></span>
        <%}%>
    </div>
</asp:Content>
<asp:Content ContentPlaceHolderID="SelectedComands" ID="SelectedComandsContent" runat="server">
    <input name="Borrar" type="submit" onclick="javaScript: resetselectedtargets();" 
        value="Borrar selección" />
</asp:Content>