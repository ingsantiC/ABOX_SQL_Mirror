<%@ Import Namespace="Adapting.Document.Helpers"%>
<%@ Import Namespace="Adapting.Document.Domain"%>
<%@ Import Namespace="Adapting.Network.Web.Helpers"%>
<%@ Import Namespace="Microsoft.Practices.ServiceLocation"%>
<%@ Import Namespace="Adapting.Document.Services"%>

<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<Folder>" %>

<%@ Import Namespace="Adapting.Core.Contents" %>

<script type="text/javascript">
    $(document).ready(function () {
        var isRecord = $("#IsRecord").val();
        var url = '<%=Url.Action("CheckFileHash","File",new {area="Network"}) %>';

        if (isRecord == "True") {
            if ($("#recordFileId").val() == "") {
                $("#Datosdocumento").addClass("recordno");
                $("#Datosdocumento").attr("title", "Fallo en verificación de índice");
            } else {
                $.ajax({
                    url: url,
                    type: 'post',
                    dataType: "json",
                    data: 'id=' + $("#recordFileId").val(),
                    success: function(data) {
                        if (!data) {
                            $("#Datosdocumento").addClass("recordno");
                            $("#Datosdocumento").attr("title", "Fallo en verificación de índice");
                        } else {
                            $("#Datosdocumento").addClass("recordyes");
                            $("#Datosdocumento").attr("title", "Índice original verificado");

                            // Actualizamos fecha de comprobación del Hash
                            /*$.ajax({
                            url: '<!--%=Url.Action("UpdateRecordCheckHashDate","Documents", new {area="Document", id = Model.Id}) %>',
                            type: 'post',
                            dataType: "json",
                            data: '',
                            success: function (data) {
                                if (data) {
                                    $("#tdRecordDateHashChecked").html("<!--%=DateTime.Now.ToLocalTime()%>");
                                }
                            }
                        });*/
                        }
                    }
                });
            }
        }

        //Valida si la entidad tiene asignado un metadato tipo "InfoRiskAssessment" para modificar el estilo de "tabs". #4859 
        //var attributesTabs = '<%=CustomFieldExtensions.GetColorAssignPermissions(Html, Model)%>';
        //var attributesTabs = '<%=CustomFieldExtensions.GetAttributesMetadataInfoRiskAssessment(Html, Model)%>';
        //if (attributesTabs) {
          //  $.each(JSON.parse(attributesTabs), function (i, e) {
            //    $(".tabs").attr(i, e);
            //});
        //}

    });
       
</script>

<%=Html.Hidden("IsRecord", Model.IsRecord) %>
<%=Html.Hidden("recordFileId", Model.RecordFile != null ? Model.RecordFile.Id.ToString() : string.Empty ) %>
 <div id="Datosdocumento" class="<%= Model.IsClosed ? "cerrado" : string.Empty %>">        
    <div id="imagendocumento">
    <%
        var hasEntityTypeFixedImage = DocumentExtensions.HasEntityTypeFixedImage(Model.EntityType,
                                                                                 FolderType.LargeEmptyFolderImage);%>
    <%if (hasEntityTypeFixedImage)
      {
          var image = Html.ShowImageByEntity(
              (Model.EntityType != null) ? Model.EntityType.Id.ToString() : string.Empty,
              FolderType.LargeEmptyFolderImage, FileRepository.ImageTypeRepository,
              FolderType.DefaultLargeEmptyFolderImageSource, string.Empty, string.Empty);
          %>
      <%=Html.ImageActionLink(image, string.Empty, "Explore", "Browser", new { Id = Model.Id, area = "Document" })%>
      <%}
      else
      {%>
        <%= Html.ImageActionLink(Html.FolderImage(Model).ToString(), string.Empty, "Explore", "Browser", new { Id = Model.Id, area = "Document" })%> 
      <%
      }%>
    </div>
    <div id="datodocumento1">
        <%= Html.ParseString(Html.Encode(Model.Name),100) %>
        <%if (Model.IsClosed){ %>
            <%=Html.Image(Url.Content(string.Format("~/Content/Images/closed{0}.png", (Model.IsRecord) ? "Certified" : "")), Html.Resource("Document, closed"))%>
        <%} %>
        <%if (Model.IsArchived)
        {%>
            <%= Html.Image(Url.Content("~/Content/Images/archive.png"), "La carpeta esta archivada")%>
        <%} %>
    </div>
    <div id="datodocumento2">
        <%= Model.Code %>  
    </div>
    <div id="datodocumento3">
        <% var folderService = ServiceLocator.Current.GetInstance<IFolderService>();
            var numDocs = folderService.CountDocuments(Model);
            var numFolds = folderService.CountAllowChidFolders(Model, HttpContext.Current.User, "View");
            var numCfs = folderService.CountAllowedChildFoldersAndCaseFolders(Model, HttpContext.Current.User, "View") - numFolds;%>
        <%= numDocs %> <%= Html.Resource("Document, documents").ToLower() %> , <%= numFolds %> <%= Html.Resource("Document, subfolders").ToLower() %> y <%= numCfs %> <%= Html.Resource("Document, Subcasefolders").ToLower() %>     
        <%= Html.HelpTooltip("DocumentsCounterHelp", 0) %>
    </div>			
</div>