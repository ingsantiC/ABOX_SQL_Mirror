<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<Adapting.Core.Web.Models.UploadFileFormViewModel>" %>

<%-- TODO -- Esto debería ir al final de la página en un contenedor de scripts --%>
<script src="<%= Url.Content("~/Content/swfupload/js/handlers.js") %>" type="text/javascript"></script>
<script src="<%= Url.Content("~/Content/swfupload/js/swfupload.js") %>" type="text/javascript"></script>
<link rel="stylesheet" href="<%= Url.Content("~/Content/swfupload/css/default.css") %>" type="text/css" />
<script type="text/javascript">

        var selectFileText  = '<%=Html.Resource("Core, SelectFile") %>';
        var fileRecieved = '<%=Html.Resource("Core, FileRecieved") %>';
        var uploading = '<%=Html.Resource("Core, Uploading") %>';
   
	    window.onload = function() {

	        var url = "<%= Url.Action("UploadSwf", "SwfUploader", new {area = "Network"}) %>";
            if(window.LoadSwfUpload){
	            LoadSwfUpload(url,selectFileText);
            }           
                 
	    };   

        
</script>
<div id="content">
    <div id="swfu_container" style="margin: 0px 10px;">
        <div id="divFileProgressContainer">
        </div>
        <span class="swfuploader"><span id="spanButtonPlaceholder"></span></span>
        <div id="thumbnails">
        </div>
    </div>
</div>
<%=Html.Hidden("fileTempId", Model.FileTempId)%>
<%=Html.Hidden("uploading")%>
<%=Html.Hidden("submited") %>