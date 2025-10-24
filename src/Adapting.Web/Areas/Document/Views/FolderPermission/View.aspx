<%@ Import Namespace="Adapting.Document.Helpers" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="Adapting.Document.Domain" %>
<%@ Import Namespace="Adapting.Document.Controllers" %>
<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master" Inherits="System.Web.Mvc.ViewPage<Adapting.Network.Models.Contents.StaticContentPermissionsFormViewModel>" %>

<asp:Content ID="Content1" ContentPlaceHolderID="Head" runat="server">
    <%= Html.Include().Scripts(new[] { "PopupSelectFolderLib.js", "PopupLinkFolderLib.js", "TabFunctions.js" }).Join().Compress().Render()%>
    <script type="text/javascript">
        $(document).ready(function () {

            // propagar permisos a los hijos
            $("#notAssignPermissionChildrenCheck").attr("checked", true);
            $('#notAssignPermissionChildren').val('True');
            var name = $('button').attr('name')
            if (name == "NotInheritPermissionsButton") {
                var mainButon = $("button[name='NotInheritPermissionsButton']");
                mainButon.after($("#notAssignPermissionChildrenCheck"));
                $("#notAssignPermissionChildrenCheck").after($("#NotAssignChildrenHelp"))
                $("#notAssignPermissionChildrenCheck").after("<%=Html.Resource("Core, NotAssignChildren")%>")
            }
            else if (name == "InheritPermissionsButton") {
                var mainButon = $("button[name='InheritPermissionsButton']");
                mainButon.after($("#notAssignPermissionChildrenCheck"));
                $("#notAssignPermissionChildrenCheck").after($("#NotAssignChildrenHelp"))
                $("#notAssignPermissionChildrenCheck").after("<%=Html.Resource("Core, NotAssignChildren")%>")

            }
            else {
                $("#NotAssignChildrenHelp").css("display", "none");
                $("#notAssignPermissionChildrenCheck").css("display", "none");
            }

            
        });
        
        
    </script>
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="LocationWrapper" runat="server">
        <div id="Ubicacion">
            <%= Html.SmartBrowser("smartBrowser", Model.Item.StaticContent.Parent, false)%>
        </div>
        <% Html.RenderPartial("Document", "FolderHeader", Model.Item.StaticContent); %>                
</asp:Content>

<asp:Content ID="ContentAnnexes" ContentPlaceHolderID="MainContent" runat="server">
    <%= Html.Tabs(Model.LeftTabsActions, "tabs")%>
    <%= Html.Tabs(Model.RigthTabsActions, "tabs1")%>
     <%var folder = Model.Item.StaticContent as Folder;%>
    <%var IsClosed = (folder!=null)? folder.IsClosed : false; %>
    <%= Html.Hidden("id", Model.Id) %>
   <% Html.RenderPartial("LevelRiskPermission", Model.LevelRiskPermissionViewModel); %>
      <%using (Html.BeginForm("View", "Folders", FormMethod.Post, new { id = "form", name = "form" }))
          {%>   
        
        <%=Html.Hidden("destinationFolder", "")%>
        <%=Html.Hidden("currentFolder", Model.Item.StaticContent.Id)%>
        <%=Html.Hidden("ids_check", Model.Item.StaticContent.Id)%>
        <%=Html.Hidden("Code",Model.Item.StaticContent.Code) %>
        
    <div id="tabBasicData" class="tab-content">      
        
        <% Html.RenderPartial("ViewPermissions", Model.PermissionsViewModel); %>        
        <br /> <br />
        
    <% if (Model.CanAssignPermissions)
       { %>
       <%=Html.ImageActionLink("~/Content/Images/Assign.png", Html.Resource("Core, AssignPermissions"), "Step1", "StaticPermissions", Html.Resource("Core, AssignPermissions"), new { staticId = Model.Item.StaticContent.Id })%>  
       <%= Html.ActionLink(Html.Resource("Core, AssignPermissions"), "Step1", "StaticPermissions", new { staticId = Model.Item.StaticContent.Id, area = "Network" }, new { })%>
    <%} %>
    </div>
    
            <%=Html.Hidden("notAssignPermissionChildren", Model.NotAssignPermissionChildren) %>
            <%=Html.CheckBox("notAssignPermissionChildrenCheck", Model.NotAssignPermissionChildren, new { onclick = "if(this.checked) {$('#notAssignPermissionChildren').val('True')}else{$('#notAssignPermissionChildren').val('False')}", style = "vertical-align:text-bottom"}) %>
            <%=Html.HelpTooltip("NotAssignChildrenHelp", 0)%>&nbsp;&nbsp;
            <% Html.RenderPartial("ViewActions", Model); %> 
    
<%}%>
      <div id="PopupFolderSelection" title="Seleccione una carpeta"></div> 
      <div id="PopupLink" title="<%= Html.Resource("Document, LinkToFolder") %>"></div> 
      <div id="PopupFolderCopySelection" title="Seleccione una carpeta"></div>
    
</asp:Content>
<asp:Content ID="MenuContent1" ContentPlaceHolderID="OtherActionsContent" runat="server">
    <%=Html.DrawRelatedActionBox(Model.RelatedActions)%>
</asp:Content>
