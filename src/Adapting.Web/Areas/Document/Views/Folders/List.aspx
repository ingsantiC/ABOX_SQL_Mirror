<%@ Import Namespace="Adapting.Core.Web.Settings"%>
<%@ Import Namespace="Adapting.Core.Contents"%>
<%@ Import Namespace="Adapting.Document.Models"%>
<%@ Import Namespace="Adapting.Network.Web.Helpers"%>
<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master" AutoEventWireup="true" Inherits="System.Web.Mvc.ViewPage<FolderListViewModel>" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

<%= Html.Include().Scripts(new[] { "jquery-ui-treeview.js" }).Join().Compress().Render()%>    

<script type="text/javascript">
    $(document).ready(function() {
        $("#treeview").treeview({ animated: "fast" });
    });
</script>
                
        <%= Html.RenderTree<INode, Guid>("browser", "tipomanual", "filetree treeview-famfamfam", "Folders", "List", GlobalSettings.Current.ExplorerMaxLevel, Model.RootFolders, c => c.Name)%>     
        <%//= Html.RenderTree(Model.RootFolders, Html.Image("~/Content/Images/Folder2.png", "Ver") + " ", c => ("(" + ((Folder)c).Code + ") " + c.Name) + " " + Html.ImageActionLink("~/Content/Images/folder_add.png", Html.Resource("Core, AddEntity", Html.Resource("Document, Folder")), "New", "Folders", new { parentId = c.Id }) + " " + Html.ImageActionLink("~/Content/Images/folder_edit.png", Html.Resource("Core, Modify"), "Edit", "Folders", new { id = c.Id }) + " " + Html.ImageActionLink("~/Content/Images/delete.png", string.Empty, "Delete", "Folders", Html.Resource("Core, Delete"), new { id = c.Id }, new { onclick = "return confirm(\"" + Html.Resource("Core, AlertDelete") + "\")" }))%>
        
        <br />
        <%= Html.ImageActionLink("~/Content/Images/folder_add.png", Html.Resource("Core, AddEntity", Html.Resource("Document, Folder")), "New", "Folders", Html.Resource("Core, AddEntity", Html.Resource("Document, Folder")))%>
    
    
</asp:Content>
