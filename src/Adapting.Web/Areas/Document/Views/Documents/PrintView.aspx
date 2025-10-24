<%@ Import Namespace="Adapting.Network.Web.Helpers"%>
<%@ Import Namespace="Adapting.Document.Helpers"%>
<%@ Import Namespace="Adapting.Document.Models" %>

<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master"
    AutoEventWireup="true" Inherits="System.Web.Mvc.ViewPage<DocumentPrintViewModel>" %>

<asp:Content ID="ContentHeader" ContentPlaceHolderID="Head" runat="server">
    <%= Html.AddScript(Url.Content("~/Content/Javascript/ListFunctions.js"))%>
 
    <link href="<%= Url.Content("~/Content/Css/print.css") %>" rel="stylesheet" type="text/css" />
    
    <script type="text/javascript">
        $(document).ready(function() {
            $("#tabMetadata").show();
        });
    </script>
</asp:Content>


<asp:Content ID="Content2" ContentPlaceHolderID="LocationWrapper" runat="server">
    <div id="Ubicacion">
        <%= Html.SmartBrowser("smartBrowser", Model.DocumentFormViewModel.Item.Folder, false)%>
    </div>
    
   <% Html.RenderPartial("Document", "DocumentHeader", Model.DocumentFormViewModel.Item); %>

 </asp:Content>  
 
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
        
        
        <div class="tab-content" id="tabBasicData">
            <h2><%=Html.Resource("Core, BasicData") %></h2>
                <%Html.RenderPartial("DocumentView", Model.DocumentFormViewModel); %>
            
            <h2><%=Html.Resource("Core, Metadatas") %></h2>
                <%=Html.CustomFieldsRecursive(Model.DocumentFormViewModel.Item.EntityType, Model.DocumentFormViewModel.Item, false, null, true, 0, Model.Schemas)%>
            
            <h2><%=Html.Resource("Document, Annexes") %></h2>
                <% Html.RenderPartial("DocumentAnnexesGrid", Model.DocumentAnnexListViewModel); %>
            
            
            
            <h2><%=Html.Resource("Document, Relations") %></h2>
                <%Html.RenderPartial("DocumentRelationsGrid", Model.DocumentRelationListViewModel); %>
            
            
            
            <h2><%=Html.Resource("Document, Versions") %></h2>
                <%Html.RenderPartial("DocumentVersionsGrid", Model.DocumentVersionListViewModel); %>
            
            
            <h2><%=Html.Resource("Document, Workflow") %></h2>
                <%Html.RenderPartial("DocumentWorkflowView", Model.DocumentWorkflowFormViewModel); %>
            
            
            <h2><%=Html.Resource("Document, History") %></h2>
           <% if (Model.EventLogListViewModel.Items.Count() > 0){ %>
                <% Html.RenderPartial("StaticContentEventLog", Model.EventLogListViewModel ); %>
           <%} else { %>
                <p>&nbsp;<%= Html.Resource("Document, HistoricEmpty") %></p>
           <%} %>
            
            <%if (Model.PermissionsViewModel!=null)
              { %>
            <h2><%=Html.Resource("Core, Permissions") %></h2>
               <% Html.RenderPartial("ViewPermissions", Model.PermissionsViewModel); %>        
            <%} %>
        </div>
        <!-- Fin #tabContent0 -->
</asp:Content>
