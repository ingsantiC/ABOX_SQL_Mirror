<%@ Import Namespace="Adapting.Archivo.Models" %>
<%@ Import Namespace="Adapting.Document.Helpers" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master" Inherits="System.Web.Mvc.ViewPage<ContainerPermissionsFormViewModel>" %>


   <asp:Content ID="ContentHead" ContentPlaceHolderID="Head" runat="server">
    <%= Html.AddScript(Url.Content("~/Content/Javascript/PopupLib.js"),
                Url.Content("~/Content/JavaScript/PopupSelectContainerLib.js"),
                Url.Content("~/Content/JavaScript/BrowserContainerLib.js"), 
                Url.Content("~/Content/JavaScript/ContainersFunctions.js"),
                Url.Content("~/Content/JavaScript/jquery-ui-treeview.js"),
            Url.Content("~/Content/JavaScript/jquery.treeview.async.js"),Url.Content("~/Content/Javascript/PopupLinkContainerLib.js"))%>
    <%= Html.AddScript("~/Content/Javascript/TabFunctions.js", 
    Url.Content("~/Content/Javascript/EditFunctions.js"))%>
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="LocationWrapper" runat="server">            
       <div id="Ubicacion"></div>
        <% Html.RenderPartial("Archivo", "ContainerHeader", Model.Item); %>                
</asp:Content>
<asp:Content ID="ContentAnnexes" ContentPlaceHolderID="MainContent" runat="server">
    <%= Html.Tabs(Model.LeftTabsActions, "tabs")%>
    <%= Html.Tabs(Model.RigthTabsActions, "tabs1")%>
    
    
      <%using (Html.BeginForm("Show", "Containers", FormMethod.Post, new { id = "form", name = "form" }))
          {%>
   
    <%= Html.Hidden("currentContainer", Model.Item.Id)%>
    <%= Html.Hidden("destinationContainer","") %>
    <%=Html.Hidden("ids_check",Model.Item.Id)%>
    <%=Html.Hidden("Code",Model.Item.Code) %>
   
   
    
    
    <div id="tabBasicData" class="tab-content">                      

        <% Html.RenderPartial("ViewPermissions", Model.PermissionsViewModel); %>        
    
        <br /> <br />    
   
   <%if (Model.CanAssignPermissions){ %>
        <%= Html.ImageActionLink("~/Content/Images/Assign.png", Html.Resource("Core, AssignPermissions"), "Step1", "StaticPermissions", Html.Resource("Core, AssignPermissions"), new { staticId = Model.Item.Id.ToString()})%>  
        <%= Html.ActionLink(Html.Resource("Core, AssignPermissions"), "Step1", "StaticPermissions", new { staticId = Model.Item.Id.ToString(), area = "Network" }, new { })%>
    <%} %>
    </div>
    
    <% Html.RenderPartial("ViewActions", Model); %> 

    <%}%>
     <div id="PopupLink" title="<%= Html.Resource("Archivo, LinkToContainer") %>"></div>
 

      <div id="PopupContainerSelection" title="Seleccione un contenedor">
    </div>
   
</asp:Content>
<asp:Content ID="MenuContent1" ContentPlaceHolderID="OtherActionsContent" runat="server">
   <%= Html.DrawRelatedActionBox(Model.RelatedActions)%>   
</asp:Content>
