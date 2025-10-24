<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="MvcContrib.UI.Grid" %>
<%@ Import Namespace="MvcContrib.Pagination" %>
<%@ Import Namespace="System.Threading" %>

<%@ Page Language="C#" MasterPageFile="~/Views/Shared/CheckListPopup.Master" Inherits="System.Web.Mvc.ViewPage<Adapting.Document.Models.KeywordPopupViewModel>" %>


<asp:Content ID="KeywordListContent" ContentPlaceHolderID="ItemList" runat="server">
    <%= Html.Include().Scripts(new[] { "jquery.autocomplete.min.js", "ListFunctions.js" }).Join().Compress().Render()%>

    <script type="text/javascript">
        $().ready(function() {
            
            $("#filterString").autocomplete(AppConfig.baseUrl + "Document/Keywords/GetKeywords?entityTypeFilterCode=" + $("#entityTypeFilterCode").val() + "&entityFilter=" +  $("#entityTypeFilter").val(), {
                width: 300,
                matchContains: true
            });

            $("#entityTypeFilter").click(function(){
                if ($(this).is(":checked")) {
                    this.value = true;
                }
                else if ($(this).is(":not(:checked)")) {
                    this.value = false;
                }
            });

        });
    </script>

    <div id="KeywordsFiltros" class="Filtros">
        <fieldset id="Filtroscampos1">
            <% Html.RenderPartial("ListFilter", Model.Filter); %>

            <% if(!Model.EntityTypeFilterCode.IsNullOrEmpty())
               {%>
                    <table style="display: initial; margin: initial">
                        <td class="tcolumna1">
                            <label for=""> <%= string.Format("{0} de {1}", Html.Resource("Core, entityType"), Html.Resource("Core, Entity")) %></label>
                        </td>

                        <td class="tcolumna2">
                            <% if (Model.EntityTypeFilter){%>
                                <input type="checkbox" id="entityTypeFilter" name="entityTypeFilter" value="<%= Model.EntityTypeFilter.ToString().ToLower() %>" checked />
                            <%}
                            else
                            {%>
                                <input type="checkbox" id="entityTypeFilter" name="entityTypeFilter" value="<%= Model.EntityTypeFilter.ToString().ToLower() %>" />
                            <%}%>
                        </td> 
                    </table>
                
                    <%= Html.Hidden("entityTypeFilterCode", Model.EntityTypeFilterCode, new {@class= "Except"}) %>

            <%}%>

            <%= Html.Button("ApplyFilter", Html.Resource("Core, ApplyFilter"), HtmlButtonType.Button, "Search('" + Model.SelectedIds + "','Keywords','" + Url.Action("ShowKeywordsPopup", "Keywords") + "')")%>


            <% if (Model.Filter.IsActive || Model.EntityTypeFilter)
            {%>
                <%=Html.Button("RemoveFilter", Html.Resource("Core, ResetFilter"), HtmlButtonType.Button,"ResetFilter('" + Model.SelectedIds + "','Keywords','" +Url.Action("ShowKeywordsPopup", "Keywords") + "');$(\"#state\").val('enabled');") %>
            <%}%>
        </fieldset>
        
    </div>
    
    <br />
    <div id="KeywordsPopupListContent">
        <%=Html.ExtendedPager(Model.All.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize), Html.Resource("Document, Keywords"), true, Model.Filter.IsActive, true, "KeywordsPopup", string.Empty)%>
        <% Html.Grid(Model.All.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize)).Columns(column =>
                                     {
                                         column.For(p => Html.CheckBox("keywords_" + p.Id, Model.Selected.Contains(p), new { value = p.Word.ToString(Thread.CurrentThread.CurrentCulture.Name), Class = "item_check" }).ToString()).Named(Html.CheckBox("check_all", false, new { Class = "check_all" }).ToString()).HeaderAttributes(new Hash(Class => "tcolumnapeq", scope => "col")).Encode(false);
                                         column.For(p => string.Format("<span id=\"line-keywords_{0}\">{1}</span>", p.Id, HttpUtility.HtmlDecode(p.Word.ToString(Thread.CurrentThread.CurrentCulture.Name)))).Named(Html.Resource("Document, Keyword")).HeaderAttributes(new Hash(scope => "col")).Encode(false);
                                         column.For(p => HttpUtility.HtmlDecode(p.Definition.ToString(Thread.CurrentThread.CurrentCulture.Name))).Encode(false).Named(Html.Resource("Document, Definition"));
                                     }).Render();
        %>
        <%=Html.ExtendedPager(Model.All.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize), Html.Resource("Document, Keywords"), false, Model.Filter.IsActive, true, "KeywordsPopup", string.Empty)%>
    </div>
</asp:Content>


<asp:Content ID="Content3" ContentPlaceHolderID="SelectedList" runat="server">
    <div id="keywords-picker-target-list" class="picker-target-list">
        <% foreach (var keyword in Model.Selected)
           {%>
        <span class="row" id="target-keywords_<%= keyword.Id %>">
            <%= keyword.Word.ToString(Thread.CurrentThread.CurrentCulture.Name) %></span>
        <% } %>
    </div>
</asp:Content>
<asp:Content ContentPlaceHolderID="SelectedComands" ID="SelectedComandsContent" runat="server">
    <input name="Borrar" type="submit" onclick="javaScript:resetselectedtargets()"
        value="Borrar selección" />
</asp:Content>
