<%@ Import Namespace="Adapting.Network.Models.Membership"%>
<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<OrganizationTypeFilter>" %>

    <% if (Model.Parent != null)
      { %>
        <%= Html.Button("newOrganizationType", Html.Resource("Core, NewEntity", Html.Resource("Document, SubType").ToLower()), HtmlButtonType.Button, string.Format("location.href=\"{0}\"", Url.Action("New", "OrganizationTypes", new { parentId = Model.Parent.Id })))%>		            
    <%} %>
    <%else
    { %>
        <%= Html.Button("newOrganizationType",Html.Resource("Core, NewEntity", Html.Resource("Core, OrganizationType").ToLower()), HtmlButtonType.Button, string.Format("location.href=\"{0}\"", Url.Action("New", "OrganizationTypes")))%>		            
    <%} %>
   
