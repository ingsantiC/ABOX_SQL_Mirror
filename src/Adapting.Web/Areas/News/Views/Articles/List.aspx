<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master" AutoEventWireup="true" Inherits="System.Web.Mvc.ViewPage<Adapting.News.Models.ArticleListViewModel>" %>

<%@ Import Namespace="Adapting.Network.Web.Helpers"%>
<%@ Import Namespace="Adapting.News.Helpers"%>
<%@ Import Namespace="Adapting.News.Models" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
<%= Html.AddScript("~/Content/Javascript/ui.datepicker-es.js", 
            Url.Content("~/Content/Javascript/ListFunctions.js"))%>

     <%using (Html.BeginForm("Search", "Search", new { area="Network" }, FormMethod.Get))
      {%>
    <div id="Busqueda">
        <%=Html.Hidden("module", "News")%>
         <% Html.RenderAction("LoadSearchBox", "Search", new { area = "Network", module="News", entity="Article" });%>
    </div>
    <%}%>


    <%using (Html.BeginForm("List", "Articles", FormMethod.Get))
      {%>
            <%=Html.RenderArticleFilter((ArticleFilter)Model.Filter, Model.BaseUrl, false)%>
    <%}%>
     
    <%using (Html.BeginForm("MultipleDelete", "Articles", FormMethod.Post, new { id = "form" }))
    {%>
    <div id="ListContent">   
        <div class="Caccioneslistado">
            <%=Html.DrawMultipleActions(Url, Model.ButtonActions, Model.DropDownActions, Model.QueryItems.RowCount(), "Caccionesmultiples")%>
            <div class="Caccionesindependientes">
               <% if(Model.CanNewArticle){%>
                    <%=Html.Button("newArticle", Html.Resource("Core, NewF") + " " + Html.Resource("News, Article").ToLower(), HtmlButtonType.Button, "location.href='" + Url.Action("New") + "'")%>
               <%} %>   
            </div>
        </div>
        <%=Html.ExtendedPager(Model.PagedItems, Html.Resource("Document, Documents"), true, Model.Filter.IsActive)%>
       	
       	<% Html.RenderPartial("ArticleList", Model); %>
             
       
            <div class="Caccioneslistado">
                <%=Html.DrawMultipleActions(Url, Model.ButtonActions, Model.DropDownActions, Model.QueryItems.RowCount(), "Caccionesmultiples")%>
                <div class="Caccionesindependientes">
                <% if(Model.CanNewArticle){%>
                  <%=Html.Button("newArticle", Html.Resource("Core, NewF") + " " + Html.Resource("News, Article").ToLower(), HtmlButtonType.Button, "location.href='" + Url.Action("New") + "'")%>
                </div>
                <%} %>   
            </div>
     </div>       
   <%}%>  
</asp:Content>

<asp:Content ContentPlaceHolderID="OtherActionsContent" ID="CategoriesActionsContent" runat="server">
    <%= Html.DrawRelatedActionBox(Model.RelatedActions) %>
</asp:Content>
