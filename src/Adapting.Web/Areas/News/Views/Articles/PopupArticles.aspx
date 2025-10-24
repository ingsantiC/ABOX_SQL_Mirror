<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="MvcContrib.UI.Grid" %>
<%@ Import Namespace="MvcContrib.Pagination" %>

<%@ Page Language="C#" MasterPageFile="~/Views/Shared/CheckListPopup.Master" Inherits="System.Web.Mvc.ViewPage<Adapting.News.Models.ArticlePopupViewModel>" %>

<%@ Import Namespace="System.Threading" %>

<asp:Content ContentPlaceHolderID="ItemList" ID="BodyContent" runat="server">

   <%= Html.Include().Scripts(new[] { "ListFunctions.js" }).Join().Compress().Render()%>
       
       <script type="text/javascript">
           // Utilizo un campo oculto ya que como no hay post no puedo recoger el valor del checkbox por javascript
           $("#direction").click(function () {
               if ($("#hBidirectional").val() == "true") {
                   $("#hBidirectional").val("false");
               } else {
                   $("#hBidirectional").val("true");
               }
           });
       </script>  
              
        <div id="ArticlesFiltros" class="Filtros">
        <fieldset id="Filtroscampos1">
            <% Html.RenderPartial("ListFilter", Model.Filter); %>

            <%= Html.Button("ApplyFilter", Html.Resource("Core, ApplyFilter"), HtmlButtonType.Button, "Search('" + Model.SelectedIds + "','Articles','" + Url.Action("ShowPopupArticles", "Articles") + "')")%>
            
            <% if (Model.Filter.IsActive)
            {%>
                <%=Html.Button("RemoveFilter", Html.Resource("Core, ResetFilter"), HtmlButtonType.Button, "ResetFilter('" + Model.SelectedIds + "','Articles','" + Url.Action("ShowPopupArticles", "Articles") + "');$(\"#state\").val('enabled');")%>
            <%}%>
        </fieldset>
    </div>
    
    <br />
    <div id="ArticlesPopupListContent">
        <%=Html.ExtendedPager(Model.All.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize), Html.Resource("News, Articles"), true, Model.Filter.IsActive, true, "ArticlesPopup", string.Empty)%>
        <% Html.Grid(Model.All.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize)).Columns(column =>
                                     {
                                         column.For(p => Html.CheckBox("articles_" + p.Id, Model.Selected.Contains(p), new { value = p.Id, Class = "item_check" }).ToString()).Named(Html.CheckBox("check_all", false, new { Class = "check_all" }).ToString()).HeaderAttributes(new Hash(Class => "tcolumnapeq", scope => "col")).Encode(false);
                                         column.For(p => string.Format("<span id=\"line-articles_{0}\">{1}</span>", p.Id, p.Title.SingleString)).Named(Html.Resource("News, Title")).HeaderAttributes(new Hash(scope => "col")).Encode(false);
                                         column.For(p => p.Code).Named(Html.Resource("News, Code"));
                                     }).Render();
        %>
        <%=Html.ExtendedPager(Model.All.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize), Html.Resource("News, Articles"), false, Model.Filter.IsActive, true, "ArticlesPopup", string.Empty)%>

           
                   
        </div>

</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="SelectedList" runat="server">
    <div id="articles-picker-target-list" class="picker-target-list">
        <% foreach (var article in Model.Selected)
           {%>
        <span class="row" id="target-articles_<%= article.Id %>">
            <%= article.Title.ToString(Thread.CurrentThread.CurrentCulture.Name)%></span>
        <% } %>
    </div>
</asp:Content>

<asp:Content ContentPlaceHolderID="SelectedComands" ID="SelectedComandsContent" runat="server">
    
            <label for="direction">
                <%= Html.CheckBox("direction", false) %>
                <b>
                    <%=Html.Resource("Document, Bidirectional") %>.</b></label>
                    <%= Html.Hidden("hBidirectional", "false") %>
    <input name="Borrar" type="submit" onclick="javaScript:checkAll('articles', false)"
        value="Borrar selección" />
</asp:Content>
