<%@ Import Namespace="Adapting.Network.Web.Helpers"%>
<%@ Import Namespace="Adapting.Network.Models.Membership"%>
<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<OrganizationTypeFilter>" %>

<h2>
    <% if (Model.Parent != null)
    { %>
        <%=Html.EditViewLink(Model.Parent.Name.SingleString, "Show", "Edit", "OrganizationTypes", new { Id = Model.Parent.Id })%>
    <%}
    else
    {%>
    <%=Html.Resource("Document, Alltypes") %>
    <%}%>

</h2>
