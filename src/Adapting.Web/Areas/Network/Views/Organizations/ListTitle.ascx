<%@ Import Namespace="Adapting.Network.Web.Helpers"%>
<%@ Import Namespace="Adapting.Network.Models.Membership"%>
<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<OrganizationsFilter>" %>

<h2>
    <% if (Model.Parent != null)
    { %>
            <%=Html.EditViewLink(Model.Parent.Name, "Show", "Edit", "Organizations", new { Id = Model.Parent.Code })%>
            <%=Html.ImageActionLink(Url.Content("~/Content/Images/folder_info_big.png"), Model.Parent.Name, "Show", "Organizations", new { Id = Model.Parent.Code })%>
    <%}
    else
    {%>
        <%=Html.Resource("Core, AllOrganizations")%>
    <%}%>    
</h2>