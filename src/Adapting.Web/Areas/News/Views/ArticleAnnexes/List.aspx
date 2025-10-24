<%@ Import Namespace="MvcContrib.Pagination" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>

<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master"
    Inherits="System.Web.Mvc.ViewPage<Adapting.News.Models.ArticleAnnexListViewModel>" %>

<asp:Content ID="Content1" ContentPlaceHolderID="Head" runat="server">
    <%= Html.AddScript(Url.Content("~/Content/Javascript/ListFunctions.js"),
             Url.Content("~/Content/Javascript/PopupLib.js")  ,
             Url.Content("~/Content/Javascript/PopupLinkLib.js"),
                     Url.Content("~/Content/Javascript/PopupSelectFolderLib.js"),
                     Url.Content("~/Content/Javascript/workflow-tooltip.js")    
	    )%>
</asp:Content>

<asp:Content ID="ContentEditDocumentHeader" ContentPlaceHolderID="LocationWrapper" runat="server">
    <% Html.RenderPartial("News", "ArticleHeader", Model.Article); %>
</asp:Content>

<asp:Content ID="ContentAnnexes" ContentPlaceHolderID="MainContent" runat="server">
    <%= Html.Tabs(Model.LeftTabsActions, "tabs")%>
    <%= Html.Tabs(Model.RigthTabsActions, "tabs1")%>
    <%= Html.Hidden("Id", Model.Article.Id) %>
    <div id="tabBasicData" class="tab-content">
        <div class="listadoentabs">
            <div id="ListContent">
                <%using (Html.BeginForm("MultipleDelete", "ArticleAnnexes", FormMethod.Post, new { id = "form", name = "form" }))
                  {%>

                <%= Html.Hidden("itemId", Model.Article.Id) %>
                <%= Html.Hidden("Code", Model.Article.Code) %>                

                <div class="Caccioneslistado">
                    <%= Html.DrawMultipleActions(Url, Model.ButtonActions, Model.DropDownActions, Model.Items.Count(), "Caccionesmultiples") %>
                    <div class="Caccionesindependientes">
                        <% if (Model.CanEditArticle)
                           { %>
                        <%=Html.Button("newAnnexe",
                                            Html.Resource("Core, New") + " " + Html.Resource("Document, annex").ToLower(),
                                                                           HtmlButtonType.Button, string.Format("location.href='{0}'", Url.Action("New", "ArticleAnnexes", new { itemId = Model.Article.Code })))%>
                        <% } %>
                    </div>
                </div>
               <% Html.RenderPartial("ArticleAnnexesGrid", Model); %>
                <div class="Caccioneslistado">
                    <%= Html.DrawMultipleActions(Url, Model.ButtonActions, Model.DropDownActions, Model.Items.Count(), "Caccionesmultiples")%>
                    <div class="Caccionesindependientes">
                        <% if (Model.CanEditArticle)
                           { %>
                        <%=Html.Button("newAnnexe",
                                           Html.Resource("Core, New") + " " + Html.Resource("Document, annex").ToLower(),
                                           HtmlButtonType.Button, string.Format("location.href='{0}'", Url.Action("New", "ArticleAnnexes", new { itemId = Model.Article.Code })))%>
                        <% } %>
                    </div>
                </div>
                <% if (Model.Items.Count() > 0)
                   { %>
                <%=Html.ExtendedPager(Model.Items.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize), Html.Resource("Document, Annexes"), false, false)%>
                <% } %>
                <%}%>
            </div>
        </div>
    </div>

     <%= Html.ActionLink(Html.Resource("Core,Cancel"), "List", "Articles")%>
    <!-- tab-content -->
    
</asp:Content>
<asp:Content ID="MenuContent1" ContentPlaceHolderID="OtherActionsContent" runat="server">
    <%= Html.DrawRelatedActionBox(Model.RelatedActions)%>
</asp:Content>
