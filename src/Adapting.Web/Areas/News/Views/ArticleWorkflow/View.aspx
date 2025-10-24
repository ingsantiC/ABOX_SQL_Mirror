<%@ Import Namespace="Adapting.Network.Web.Helpers"%>
<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master" Inherits="System.Web.Mvc.ViewPage<Adapting.News.Models.ArticleWorkflowFormViewModel>" %>

<asp:Content ID="Content1" ContentPlaceHolderID="Head" runat="server">
	<%= Html.AddScript(Url.Content("~/Content/Javascript/TabFunctions.js"), Url.Content("~/Content/Javascript/workflow-tooltip.js")) %>
</asp:Content>

<asp:Content ID="ContentEditDocumentHeader" ContentPlaceHolderID="LocationWrapper" runat="server">
    <% Html.RenderPartial("News", "ArticleHeader", Model.Item); %>
</asp:Content>

<asp:Content ID="ContentAnnexes" ContentPlaceHolderID="MainContent" runat="server">

    <%= Html.Tabs(Model.LeftTabsActions, "tabs")%>
    <%= Html.Tabs(Model.RigthTabsActions, "tabs1")%>
    <%= Html.Hidden("Code", Model.ArticleCode)%>

    
<div id="tabBasicData" class="tab-content">
<%using (Html.BeginForm("View", "ArticleWorkflow", FormMethod.Get, new { id = "form", name = "form" }))
{%>   
       <%= Html.Hidden("ids_check", Model.Item.Id)%>
     
     <%Html.RenderPartial("ArticleWorkflowView",Model); %>
      
</div>

<% Html.RenderPartial("ViewActions", Model); %>

<%} %>

</asp:Content>


<asp:Content ID="MenuContent1" ContentPlaceHolderID="OtherActionsContent" runat="server">
   <%= Html.DrawRelatedActionBox(Model.RelatedActions)%>
</asp:Content>
