<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Control Language="C#" AutoEventWireup="true" Inherits="System.Web.Mvc.ViewUserControl<Adapting.Document.Models.DocumentTypeFilter>" %>
<h2>
    <% if (Model.Parent != null)
       {  if (Model.CanEdit)
            {%>	
               <%=Html.EditViewLink(Model.Parent.Name.SingleString, "Show", "Edit", "DocumentTypes", new { Id = Model.Parent.Id })%>
            <%} else {%>
                    <%=Html.ActionLink(Model.Parent.Name.SingleString,"Show","DocumentTypes",new {Id= Model.Parent.Id, area="Document"}, new {})%>
            <%} %>
            <%=Html.ImageActionLink(Url.Content("~/Content/Images/folder_info_big.png"), Model.Parent.Name.SingleString, "Show", "DocumentTypes", new { Id = Model.Parent.Code })%>
    <%} %>
    <%else
        {%>
            <%=Html.Resource("Document, Alltypes") %>
    <%} %>
</h2>
