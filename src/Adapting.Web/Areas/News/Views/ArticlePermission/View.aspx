<%@ Import Namespace="Adapting.Network.Web.Helpers" %>

<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master" Inherits="System.Web.Mvc.ViewPage<Adapting.Network.Models.Contents.StaticContentPermissionsFormViewModel>" %>

<asp:Content ID="Content1" ContentPlaceHolderID="Head" runat="server">
    <%= Html.Include().Scripts(new[] { "PopupSelectFolderLib.js", "PopupLinkFolderLib.js", "TabFunctions.js", "workflow-tooltip.js" }).Join().Compress().Render()%>
</asp:Content>

<asp:Content ID="ContentEditDocumentHeader" ContentPlaceHolderID="LocationWrapper" runat="server">
    <% Html.RenderPartial("News", "ArticleHeader", Model.Item.StaticContent); %>
</asp:Content>

<asp:Content ID="ContentAnnexes" ContentPlaceHolderID="MainContent" runat="server">
    <%= Html.Tabs(Model.LeftTabsActions, "tabs")%>
    <%= Html.Tabs(Model.RigthTabsActions, "tabs1")%>
    
    <%= Html.Hidden("id", Model.Id) %>
      <%using (Html.BeginForm("View", "Categories", FormMethod.Post, new { id = "form", name = "form" }))
          {%>   
        
       
    <div id="tabBasicData" class="tab-content">      
        
        <% Html.RenderPartial("ViewPermissions", Model.PermissionsViewModel); %>        
        <br /> <br />
        
    <% if (Model.CanAssignPermissions)
       { %>
       <%=Html.ImageActionLink("~/Content/Images/Assign.png", Html.Resource("Core, AssignPermissions"), "Step1", "StaticPermissions", Html.Resource("Core, AssignPermissions"), new { staticId = Model.Item.Id })%>  
       <%= Html.ActionLink(Html.Resource("Core, AssignPermissions"), "Step1", "StaticPermissions", new { staticId = Model.Item.StaticContent.Id, area = "Network" }, new { })%>
    <%} %>
    </div>
    
    <% Html.RenderPartial("ViewActions", Model); %>
    
<%}%>
    
</asp:Content>
<asp:Content ID="MenuContent1" ContentPlaceHolderID="OtherActionsContent" runat="server">
    <%=Html.DrawRelatedActionBox(Model.RelatedActions)%>
</asp:Content>
