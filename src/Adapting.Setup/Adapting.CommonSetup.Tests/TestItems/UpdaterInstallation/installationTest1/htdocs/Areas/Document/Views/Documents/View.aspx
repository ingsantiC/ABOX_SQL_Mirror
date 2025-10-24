<%@ Import Namespace="Adapting.Document.Helpers"%>
<%@ Import Namespace="Adapting.Document.Models"%>
<%@ Import Namespace="Adapting.Network.Web.Helpers"%>
<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master" AutoEventWireup="true" Inherits="System.Web.Mvc.ViewPage<DocumentFormViewModel>" %>

<asp:Content ID="ContentHead" ContentPlaceHolderID="Head" runat="server">  
    <%= Html.AddScript(Url.Content("~/Content/Javascript/TabFunctions.js"),
                Url.Content("~/Content/Javascript/PopupLib.js"),
                Url.Content("~/Content/Javascript/PopupLinkLib.js"),
                Url.Content("~/Content/Javascript/PopupSelectFolderLib.js"),
                Url.Content("~/Content/Javascript/workflow-tooltip.js"))%>
                
    <script type="text/javascript">
        function viewAndEditMethod(url) {
            $("#form").attr("action", url);
            $("#form").submit();
        }
    </script>
    
</asp:Content>

<asp:Content ID="ContentViewDocument" ContentPlaceHolderID="LocationWrapper" runat="server">
 
    <div id="Ubicacion">
        <%= Html.SmartBrowser("smartBrowser", Model.Item.Folder, false) %>
    </div>

   <% Html.RenderPartial("Document", "DocumentHeader", Model.Item); %>
</asp:Content>
   
<asp:Content ID="ViewDocumentMainContent" ContentPlaceHolderID="MainContent" runat="server">  

   <%using (Html.BeginForm("View", "Documents", FormMethod.Get, new { id = "form", name = "form" }))
{%>
                      
    <%= Html.CustomFieldTabs( Model.Item.EntityType, Model.Item, false) %>
    <%= Html.Tabs(Model.RigthTabsActions, "tabs1")%>   
    <%= Html.Hidden("version", Model.Item.IsActiveVersion? string.Empty : Model.Item.VersionLabel)%>
    <%= Html.Hidden("Code", string.IsNullOrEmpty(Model.Code) ? Model.Item.Code : Model.Code) %>  
    <%= Html.Hidden("destinationFolder","") %>
    <%= Html.Hidden("currentFolder", Model.Item.Folder.Id)%>
    <%=Html.Hidden("ids_check",Model.Item.Id)%>
    
    <div class="tab-content" id="tabBasicData" style="overflow:hidden">
        <%Html.RenderPartial("DocumentView", Model); %>
    </div> <!-- Fin #tabContent0 -->  
            
    <% // Mostramos los campos variables %>
    <%= Html.CustomFields(Model.Item.EntityType, Model.Item, false, "tabMetadata") %>
                
    <% Html.RenderPartial("ViewActions", Model); %>   
      
<%}%>

<div id="PopupLink" title="<%= Html.Resource("Document, LinkToDocument") %>"></div>
<div id="PopupFolderSelection" title="Seleccione una carpeta"></div>
<div id="PopupFolderCopySelection" title="Seleccione una carpeta"></div>

</asp:Content>

<asp:Content ID="MenuContent1" ContentPlaceHolderID="OtherActionsContent" runat="server">

   <%= Html.DrawRelatedActionBox(Model.RelatedActions)%>
</asp:Content>