<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Control Language="C#" AutoEventWireup="true" Inherits="System.Web.Mvc.ViewUserControl<Adapting.Document.Models.CaseFolderTypeFilter>" %>
<h2>
    <% if (Model.Parent != null)
       {  
            if (Model.CanEdit)
            {%>	
               <%=Html.EditViewLink(Model.Parent.Name.SingleString, "Show", "Edit", "CaseFolderTypes", new { Id = Model.Parent.Id })%>
            <%} else {%>
                    <%=Html.ActionLink(Model.Parent.Name.SingleString, "Show", "CaseFolderTypes", new { Id = Model.Parent.Id, area = "Document" }, new { })%>
            <%} %>
            <%=Html.ImageActionLink(Url.Content("~/Content/Images/folder_info_big.png"), Model.Parent.Name.SingleString, "Show", "CaseFolderTypes", new { Id = Model.Parent.Code })%>
    <%} %>
    <%else
        {%>
            <%=Html.Resource("Document, AllSeries") %>
    <%} %>
</h2>

