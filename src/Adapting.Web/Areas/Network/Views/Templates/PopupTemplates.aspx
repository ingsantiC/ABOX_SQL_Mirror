<%@ Page Language="C#" MasterPageFile="~/Views/Shared/CheckListPopup.Master" Inherits="System.Web.Mvc.ViewPage<Adapting.Network.Models.Template.TemplatePopupViewModel>" %>

<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="Adapting.Network.Helpers" %>
<%@ Import Namespace="MvcContrib.UI.Grid" %>
<%@ Import Namespace="MvcContrib.Pagination" %>

<asp:Content ID="Content2" ContentPlaceHolderID="ItemList" runat="server">
    <script type="text/javascript">
        
        function applyfilter() {
            Search('<%=Model.SelectedIds%>', 'Templates', '<%=Url.Action("ShowTemplatesPopup", "Templates")%>');
    }


        $(document).ready(function() {
            $("#TemplatesFiltros").keypress(function (e) {
                if (e.keyCode == $.ui.keyCode.ENTER) {
                    applyfilter();
                }
            });
        });
    </script>

    <div id="TemplatesFiltros" class="Filtros">
        <fieldset id="Filtroscampos1">
            <%Html.RenderPartial("ListFilter", Model.Filter); %>
            <%=Html.Hidden("orderBy", !string.IsNullOrEmpty(Model.ListInfo.SortColumn)?string.Format("{0},{1}",Model.ListInfo.SortColumn,Model.ListInfo.SortAscending.ToString().ToLower()):"")%>
            
            <%= Html.Button("ApplyFilter", Html.Resource("Core, ApplyFilter"), HtmlButtonType.Button, "applyfilter();")%>
            
            <%if (Model.Filter.IsActive)
            {%>
                <%=Html.Button("RemoveFilter", Html.Resource("Core, ResetFilter"), HtmlButtonType.Button, "ResetFilter('" + Model.SelectedIds + "','Templates','" + Url.Action("ShowTemplatesPopup", "Templates") + "');$(\"#state\").val('enabled');")%>
            <%}%>
            
        </fieldset>
    </div>
    
    <div id="TemplatesPopupListContent">
        <%=Html.ExtendedPager(Model.All.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize), Html.Resource("Core, Templates"), true, Model.Filter.IsActive, true, "TemplatesPopup", string.Empty)%>
        <%
            Html.Grid(Model.All.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize))
                .Columns(column =>
                             {
                                   column.For(p => Html.CheckBox("template_" + p.Id, Model.Selected.Contains(p),
                                                                       new
                                                                           {
                                                                               value = p.Name,
                                                                               Class = "item_check"
                                                                           })).Named(Html.CheckBox("check_all", false, new { Class = "check_all" }).ToString()).HeaderAttributes(new Hash(Class => "tcolumnapeq", scope => "col")).Encode(false);
                                    column.For(
                                        p =>
                                        string.Format("<span id=\"line-template_{0}\">{1}</span>", p.Id, p.Name)).
                                        Named(Html.Resource("Core, Name")).Encode(false);
                                    column.For(p => p.Code).Named(Html.Resource("Core,Code"));
                                    column.For(p => p.DateCreated).Named(Html.Resource("Core, Date"));
                                    column.For(p => TemplateHelper.GetTemplateFileExtension(p.TemplateFiles)).Named(Html.Resource("Core, TemplateExtension"));
                                 
                                     }).Empty(Html.Resource("Core, NoEntityFound", Html.Resource("Core, Templates").ToLower()))
                                    .Render();
        %>
        <%=Html.ExtendedPager(Model.All.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize), Html.Resource("Core, Templates"), false, Model.Filter.IsActive, true, "TemplatesPopup", string.Empty)%>
    </div>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="SelectedList" runat="server">
    <div id="template-picker-target-list" class="picker-target-list">
        <% foreach (var template in Model.Selected)
           { %>
        <span class="row" id="target-template_<%= template.Id %>">
            <%= template.Name%></span>
        <%}%>
    </div>
</asp:Content>
<asp:Content ContentPlaceHolderID="SelectedComands" ID="SelectedComandsContent" runat="server">
    <input name="Borrar" type="submit" onclick="javaScript:resetselectedtargets();"
        value="Borrar selección" />
</asp:Content>
