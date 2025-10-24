<%@ Import Namespace="Adapting.Common.Util" %>
<%@ Import Namespace="Adapting.Document" %>
<%@ Import Namespace="Adapting.Document.Domain"%>
<%@ Import Namespace="Adapting.Network.Helpers" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers"%>
<%@ Import Namespace="Adapting.Document.Models" %>

<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ViewAndEdit.Master" AutoEventWireup="true" Inherits="System.Web.Mvc.ViewPage<DocumentFormViewModel>" %>

<asp:Content ID="ContentHead" ContentPlaceHolderID="Head" runat="server">
    <!--Generar etiquetas del documento-->
    <%= Html.DrawPopupLabelOptions("popupLabelOptions", 
        "(function(firstPosition,elementsAmount,printers){ "+
            "var action='"+Url.Action("CreateLabel", "CustomTags", new { area = "Network", Id = Model.Item.Code, entity = "document"})+"';"+
            "if(action.indexOf(\"?\")!=-1){"+
                    "action+=\"&firstPosition=\"+firstPosition+\"&elementsAmount=\"+elementsAmount+\"&printers=\"+printers" +
            "}else{"+
                    "action+=\"?firstPosition=\"+firstPosition+\"&elementsAmount=\"+elementsAmount+\"&printers=\"+printers" +
            "}"+
            "window.location.href = action;"+
             "$('#popupLabelOptions').dialog('close');" +
            "return true;"+
        "})",
         "function(){$('#popupLabelOptions').dialog('close');}", true, true)%>

   <!--Generar etiquetas de metadatos OrganizationDataBaseLink-->
        <%if(!Model.IsNew())
          {%>
        <%=Html.DrawPopupLabelOptions("popupLabelMetadataOptions", "javaScript:fCreateLabelForMetadata();",
                                                      "function(){$('#popupLabelMetadataOptions').dialog('close');}", true,
                                                      true)%>
        <%=Html.Hidden("orgId")%>
         <%=Html.Hidden("code", Model.Item.Code)%>
         <% } %>
    <!--EndAdd-->
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="TitleDocument" runat="server">
    <table style="margin-left: 0px;">
        <tr>
            <td>
          <% var nameParent = Model.Item.Parent.Name; var icon = Model.Item.Parent as CaseFolder != null ? "emptycasefolder.png" : "emptyfolder.png";%>
          <%=Html.ImageActionLink(Url.Content("~/Content/Images/"+icon), "", Model.Item.Parent as CaseFolder != null ? "Contents": "Explore", Model.Item.Parent as CaseFolder != null ? "CaseFolders": "Browser",nameParent,new{id=Model.Item.Parent.Id}) %>

            </td>
            <td>
                <div style="display: flex; align-items: center;">
                <% var nameDoc = (Model.Item == null ? string.Empty : Model.Item.Name); %>     
        <!-- Añadido botones de avanzar y retroceder --> 
        <%
            //botones de avanzar y retroceder
            //a partir del item actual podemos saber cual es el item anterior y siguiente
             var strTitle = Html.Resource("Document, CasefolderContent");

             if (Model.RelatedActions != null )
             {
                 var docsRelacionados = Model.RelatedActions.FirstOrDefault(x => x.Title == strTitle || x.Title == Html.Resource("Document, OtherDocuments"));
                 if (docsRelacionados != null)
                 {
                     var relatedDocuments = docsRelacionados.RelatedActions;
                     for (int i = 0; i < relatedDocuments.Count; i++)
                     {
                         var relatedDocument = relatedDocuments[i];
                         var linkDoc = relatedDocument.LinkUrl;

                         if (string.Equals(linkDoc, "#")) //significa que es el item actual!!!
                         {
                             //buscamos el item anterior para poner el boton anterior
                             if (i - 1 >= 0)
                             {
                                 //pintamos el botón anterior
                                 var prevDocument = relatedDocuments[i - 1];
                                 var linkPrevDocument = prevDocument.LinkUrl;%>
                             <a href="<%= linkPrevDocument %>"><img border="0" alt="<%=Html.Resource("Document, back")%>" title="<%=Html.Resource("Document, back")%>" src="<%=Url.Content("~/Content/Images/back.png") %>"></a>
                         <% }
                             else
                             {%>
                                 <img border="0" alt="<%=Html.Resource("Document, back")%>" title="<%=Html.Resource("Document, back")%>" src="<%=Url.Content("~/Content/Images/back-stop.png") %>">
                            <%}%>
                                &nbsp;<%= string.Format("({0}/{1})",i + 1,relatedDocuments.Count) %>&nbsp;
                             <%//buscamos el item siguiente para poner el boton siguiente
                             if (i + 1 < relatedDocuments.Count)
                             {
                                 //pintamos el botón siguiente
                                 var nextDocument = relatedDocuments[i + 1];
                                 var linkNextDocument = nextDocument.LinkUrl;%>
                            <a href="<%= linkNextDocument %>" style="margin-left:.3em;"><img border="0" alt="<%=Html.Resource("Document, forward")%>" title="<%=Html.Resource("Document, forward")%>" src="<%=Url.Content("~/Content/Images/forward.png") %>"></a>
                         <% }else
                             {%>
                            <img border="0" alt="<%=Html.Resource("Document, forward")%>" title="<%=Html.Resource("Document, forward")%>" src="<%=Url.Content("~/Content/Images/forward-stop.png") %>">
                             <%}
                             break;
                         }
                     }
                 }
             } %>
        <!-- fin añadido -->
         
    <h1 style="padding-right: 8px;padding-left: 8px;">
          <%= Html.Resource("Document, Document") %> : 
          <%= Html.ActionLink(nameDoc,"Show","Documents",new {Id=Model.Item.Code}, new {}) %>
          <% if (Model.Item.MainFile != null)
           { %>
               <%= Html.ImageActionLink(Url.Content("~/Content/Images/downloadv.png"), Html.Resource("Core, Download"), "GetFile", "Documents", string.Format("{0}: {1}",Html.Resource("Core, Download"),Model.Item.MainFile.Name), new { area = "Document", id = Model.Item.Code, version = Model.Item.VersionLabel })%>
        (<%=Model.Item.MainFile.Size.ParseFileSize()%>)
         <%} %>   
    </h1>
            </div>
            </td>
            <td>
               <% if (DocumentSettings.Current.HasDocumentWorkflow && !string.IsNullOrEmpty(Model.Item.WorkflowState))
                    { %>
                <span style="font-size: small;">
                    <strong>
                        <%= Html.Resource("Core, State") %>:
                        <%= Html.Resource("Workflow, " + Model.Item.WorkflowState).SanitizeWorkflow() %>
                    </strong>
                    <%= Html.ParseDate(Model.Item.WorkflowStateDate.ToLocalTime()) %>
                </span>
                <% } %>
            </td>
            <td> <%=Html.ImageActionLink(Url.Content("~/Content/Images/cancel.png"), "", "Show","Documents",Html.Resource("Core, Cancel"),new{id=Model.Item.Code, version = Model.Item.VersionLabel}) %></td>
            <%if (Model.Item.Parent.Parent is CaseFolder)
                { %>
                    <td><%=Html.ImageActionLink(Url.Content("~/Content/Images/return-action.png"), "", "Contents","CaseFolders",Html.Resource("Core, BackTo",Html.Resource("Document, CaseFolderRoot")),new{id=Model.Item.Parent.Parent.Id}) %></td>
               <% } %>
        </tr>
    </table>
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="Annex" runat="server">
     <style type="text/css" media="screen"> 
			html, body	{ height:100%; }
			body { margin:0; padding:0; overflow:auto; }   
			#pdf_doc { display:none; }
        </style> 
		

         <%= Html.AddScript(Url.Content("~/Content/FlexPaper/js/swfobject/swfobject.js"),
                                       Url.Content("~/Content/FlexPaper/js/flexpaper_flash.js")
             )%>

 
    
    <script type="text/javascript">
            var swfVersionStr = "10.0.0";

            var xiSwfUrlStr = "../../../Content/flexpaper/playerProductInstall.swf";
            
            var flashvars = {
                SwfFile: escape('<%= Url.Action("GetSwf", "File", new RouteValueDictionary(new{id=Model.Item.MainFile.Id, area="Network"})) %>'),
				  Scale : 0.6, 
				  ZoomTransition : "easeOut",
				  ZoomTime : 0.5,
  				  ZoomInterval : 0.1,
  				  FitPageOnLoad : false,
  				  FitWidthOnLoad : true,
  				  PrintEnabled : true,
  				  FullScreenAsMaxWindow : false,
  				  ProgressiveLoading : true,
  				  
  				  PrintToolsVisible : true,
  				  ViewModeToolsVisible : true,
  				  ZoomToolsVisible : true,
  				  FullScreenVisible : true,
  				  NavToolsVisible : true,
  				  CursorToolsVisible : true,
  				  SearchToolsVisible : true,
  				  
  				  localeChain: "en_US"
				  };

            var params = {
                
            };
            params.quality = "high";
            params.bgcolor = "#ffffff";
            params.allowscriptaccess = "sameDomain";
            params.allowfullscreen = "true";
            var attributes = {};
            attributes.id = "FlexPaperViewer";
            attributes.name = "FlexPaperViewer";
            swfobject.embedSWF(
                "../../../Content/flexpaper/FlexPaperViewer.swf", "pdf_doc",
                "90%", "550",
                swfVersionStr, xiSwfUrlStr,
                flashvars, params, attributes);
			
   </script>
     
     <div id="pdf_doc"> 
	        	<p> 
		        	To view this page ensure that Adobe Flash Player version 
					10.0.0 or greater is installed. 
				</p> 
				<script type="text/javascript">
				    var pageHost = ((document.location.protocol == "https:") ? "https://" : "http://");
				    document.write("<a href='http://www.adobe.com/go/getflashplayer'><img src='"
									+ pageHost + "www.adobe.com/images/shared/download_buttons/get_flash_player.gif' alt='Get Adobe Flash player' /></a>"); 
				</script> 
	        </div>
   
</asp:Content>

<asp:Content ID="Content4" ContentPlaceHolderID="MainContent" runat="server">
    
    <% if(Model.CanChangeDocumentTypeOnHolder)
        {%>
            <%= Html.Hidden("messageToShowOnChangeTypeHolder",Html.Resource("Messages, ChangeTypeForHolder")) %> 
     <% }%>

 <%using (Html.BeginForm("Save", "Documents", FormMethod.Post, new { id = "form", name = "form", enctype = "multipart/form-data" }))
    {
    %>
        <%= Html.HiddenFor(x => x.Id) %>
    <%= Html.Hidden("destinationFolder","") %>
     <%= Html.Hidden("currentEnvironmentFolder", Model.Item.Parent == null ? Guid.Empty : Model.Item.Parent.Id)%>
    <%= Html.Hidden("hHoldersId")%>
    <%=Html.Hidden("ids_check",Model.Item.Id)%>
	<% if(Model.CanChangeDocumentTypeOnHolder)
       {%>
            <%= Html.Hidden("changeDocumentTypeFromHolder", true) %>
    <% }else
       { %>
            <%= Html.Hidden("changeDocumentTypeFromHolder", false) %>
    <% } %>
    <%=Html.Hidden("usingDocFree",false)%>
    <%=Html.Hidden("newDocTypeToDocFree",string.Empty)%>

    <%= Html.Hidden("version", Model.Item.VersionLabel)%>
    <%= Html.Hidden("currentFolder", Model.Item.Folder != null ? Model.Item.Folder.Id : Guid.Empty) %>

       <%-- <%= Html.Hidden("fileTempId", Model.FileTempId) %>  --%>      
        <%= Html.Hidden("fileTempName", Model.FileTempName) %>
                
        <%= Html.Hidden("versionSerieId", Model.Item.VersionSerieId) %>
        <%= Html.Hidden("versionLabel", Model.Item.VersionLabel) %>
        <%= Html.Hidden("versionDetail", Model.Item.VersionDetail) %>    
        <%= Html.Hidden("latestVersion", Model.Item.IsActiveVersion) %>  
        <%= Html.Hidden("hSaveAndContinue") %>   

        <%= Html.Hidden("Holder", Model.Holder) %>
        <%= Html.Hidden("caseFolderId", Model.CaseFolderId) %>
        <%= Html.Hidden("caseFolderElementId", Model.CaseFolderElementId) %>
       
        <%= Html.CustomFieldTabsWithComments(Model.Item.EntityType, Model.Item, true)%>
        
        <% if (!Model.IsNew())
           { %>
            <% var listActionsAnnexos = Model.RigthTabsActions[0]; %>
        
        <div class="tabs1" style="width: auto"><ul><li><a target="_blank" href="<%= listActionsAnnexos.LinkUrl %>"><%= listActionsAnnexos.LinkName %></a></li></ul></div>
        <%} %>
    
        <% Html.RenderPartial("DocumentEdit"); %>
            
        <div id="Caccionesficha">
        <%= Html.AntiForgeryToken() %>
        <%= Html.Hidden("actionToRedirect", "") %>

        <% if (Model.CanEditContent)
           { %>
            <%= Html.Button("saveCloseButton", Html.Resource("Core, Save"), HtmlButtonType.Submit, string.Format("javaScript:saveCloseMethod(\'{0}\');", Url.Action(Model.Item.Parent != null && Model.Item.Parent.GetType() == typeof (CaseFolder) ? "CaseFolderExplore" : "Explore", "Browser", new {Id = Model.Item.Parent != null ? Model.Item.Parent.Id : Guid.Empty}))) %>
            <%= Html.Button("saveContinueButton", Html.Resource("Core, SaveAndContinue"), HtmlButtonType.Submit, string.Format("saveCloseMethod(\'{0}\');$(\"#hSaveAndContinue\").val(\"true\");", Url.Action("ViewAndEditFlash", "Documents", new {Id = Model.Item.Id, ShowMenuOtherDocuments = string.IsNullOrEmpty(Model.DocumentsCodeListToShow) ?  Model.ShowMenuOtherDocuments+"" : "", DocumentsCodes = Model.DocumentsCodeListToShow }))) %>        
        <% } %>
            <%= Html.ActionLink(Html.Resource("Core, Cancel"),"Show","Documents",new {Id=Model.Item.Code, version = Model.Item.VersionLabel}, new {}) %>
             <% if (Model.CancelAction != null)
           {%>
       <%= Html.ActionLink(Model.CancelAction.ActionName, Model.CancelAction.Action,
                                                   Model.CancelAction.RouteValues) %>
    <% } %>
    </div>
<%} %>

</asp:Content>

<asp:Content ID="Content1" ContentPlaceHolderID="OtherActionsContent" runat="server">
    <%= Html.DrawRelatedActionBox(Model.RelatedActions)%>
</asp:Content>

