<%@ Import Namespace="Adapting.Document.Models" %>

<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ViewFlash.Master" AutoEventWireup="true" Inherits="System.Web.Mvc.ViewPage<DocumentFormViewModel>" %>

<asp:Content ID="Content2" ContentPlaceHolderID="TitleDocument" runat="server">
    <div style="display: table">
    <h1>
        <%= Html.Resource("Document, Document") %>: <%= Model.Item == null ? string.Empty : Model.Item.Name %>
    </h1>

     <%= Html.ImageActionLink(Url.Content("~/Content/Images/download.png"), Html.Resource("Core, Download"), "GetFile", "Documents", Html.Resource("Core, Download"), new { area = "Document", id = Model.Code, version = Model.Item.VersionLabel })%>
     <%= Html.ActionLink(Html.Resource("Core, Download"), "GetFile", "Documents", new { area = "Document", id = Model.Code, version = Model.Item.VersionLabel }, null)%>
</div>
     <br/>
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="MainContent" runat="server">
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
            Scale: 0.6,
            ZoomTransition: "easeOut",
            ZoomTime: 0.5,
            ZoomInterval: 0.1,
            FitPageOnLoad: false,
            FitWidthOnLoad: true,
            PrintEnabled: true,
            FullScreenAsMaxWindow: false,
            ProgressiveLoading: true,

            PrintToolsVisible: true,
            ViewModeToolsVisible: true,
            ZoomToolsVisible: true,
            FullScreenVisible: true,
            NavToolsVisible: true,
            CursorToolsVisible: true,
            SearchToolsVisible: true,

            localeChain: "en_US"
        };

        var params = {};
        params.quality = "high";
        params.bgcolor = "#ffffff";
        params.allowscriptaccess = "sameDomain";
        params.allowfullscreen = "true";
        var attributes = {};
        attributes.id = "FlexPaperViewer";
        attributes.name = "FlexPaperViewer";
        swfobject.embedSWF(
            "../../../Content/flexpaper/FlexPaperViewer.swf", "pdf_doc",
            "100%", "800",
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


