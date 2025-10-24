<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master" AutoEventWireup="true" Inherits="System.Web.Mvc.ViewPage<Adapting.News.Models.EventListViewModel>" %>

<%@ Import Namespace="Adapting.Network.Web.Helpers" %>

<asp:Content ID="ContentEditDocumentHeader" ContentPlaceHolderID="LocationWrapper" runat="server">
    <% Html.RenderPartial("News", "ArticleHeader", Model.Article); %>
</asp:Content>


<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <%= Html.AddScript(
                    Url.Content("~/Content/Javascript/ListFunctions.js"),
                    Url.Content("~/Content/Javascript/workflow-tooltip.js"),
                    Url.Content("~/Content/Javascript/OrderFunctions.js"))%>

    <script type="text/javascript" language="javascript">
        controller = "Events";
        area = "News";
    </script>

    <% = Html.Tabs(Model.LeftTabsActions,"tabs") %>
    <% = Html.Tabs(Model.RigthTabsActions,"tabs1") %>
    <div id="" class="tab-content">
        <div class="listadoentabs">
            <%using (Html.BeginForm("MultipleDelete", "Events", FormMethod.Post, new { id = "form" }))
              { %>
            <%= Html.Hidden("itemId", Model.Article.Id ) %>

            <div class="Caccioneslistado">                
                <%= Html.DrawMultipleActions(Url, Model.ButtonActions, Model.DropDownActions, Model.Items.Count(), "Caccionesmultiples")%>
                <div class="Caccionesindependientes">
                    <%= Html.Button("newEvent", Html.Resource("Core, NewEntity", Html.Resource("News, Event").ToLower()), HtmlButtonType.Button, "location.href='" + Url.Action("New", "Events", new { itemId = Model.Article.Id }) + "'")%>
                </div>
            </div>
            
            <div id="ajaxGrid">
                 <%Html.RenderPartial("Grid", Model); %>
            </div>
            
            <div class="Caccioneslistado">
                <%= Html.DrawMultipleActions(Url, Model.ButtonActions, Model.DropDownActions, Model.Items.Count()) %>
                <div class="Caccionesindependientes">
                    <%= Html.Button("newEvent", Html.Resource("Core, NewEntity", Html.Resource("News, Event").ToLower()), HtmlButtonType.Button, "location.href='" + Url.Action("New", "Events", new { itemId = Model.Article.Id}) + "'")%>
                </div>
            </div>
            <%} %>

            <br />
            <br />
        </div>
    </div>
    <% Html.RenderPartial("ViewEntitySuperiorActions", Model); %>
</asp:Content>

<asp:Content ID="MenuContent1" ContentPlaceHolderID="OtherActionsContent" runat="server">
    <%=Html.DrawRelatedActionBox(Model.RelatedActions)%>
</asp:Content>
