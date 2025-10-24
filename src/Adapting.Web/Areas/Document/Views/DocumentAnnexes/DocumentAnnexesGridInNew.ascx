<%@ Import Namespace="Adapting.Core.Contents" %>
<%@ Import Namespace="Adapting.Common.Interfaces" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="Adapting.Network.Helpers"%>
<%@ Import Namespace="Adapting.Document.Models" %>
<%@ Import Namespace="MvcContrib.Pagination" %>
<%@ Import Namespace="MvcContrib.UI.Grid" %>
<%@ Import Namespace="Microsoft.Practices.ServiceLocation"%>
<%@ Import Namespace="Adapting.Core.Membership"%>
<%@ Import Namespace="System"%>
<%@ Import Namespace="System.Collections"%>
<%@ Import Namespace="System.Collections.Generic"%>
<%@ Import Namespace="System.Reflection"%>
<%@ Import Namespace="Adapting.Core.Web.Settings" %>
<%@ Import Namespace="System.Threading"%>
<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<DocumentAnnexFormViewModel>" %>
 <%=Html.AddScript(Url.Content("~/Content/Javascript/ListFunctions.js"),
                Url.Content("~/Content/Javascript/OrderFunctionsAnnex.js"))%>


<% var authorizationService = ServiceLocator.Current.GetInstance<IAuthorizationService>();
   var permissionEdit = authorizationService.CheckAccess(HttpContext.Current.User, new[] { "Document_Edit" });
   if (permissionEdit && authorizationService.CheckStaticAccess(ContentPermissionType.Edit.ToString(), HttpContext.Current.User, Model.Document))
   {
%>
<style>
    .pagination > span{
        margin:0 60px 0 0;

    }
</style>
  <script type="text/javascript">
      var IdPop = "";

      $(document).ready(function () {
          var ajaxText = $("#ajax-indicator > span").text();
          $("div[dzone='dropzoneJsAnnexes']").dropzone({
              url: "<%= Url.Action("QuickSaveDragAndDropMultiple", "DocumentAnnexes", new {area = "Document"}) %>",
                maxFiles: 50,
                parallelUploads: 50,
                dictDefaultMessage: "Seleccione/Arrastre el fichero",
                dictFileTooBig: "El tamaño máximo es: {{maxFilesize}}MiB.",
                dictInvalidFileType: "Tipo de archivo invalido",
                dictMaxFilesExceeded: "Solo puede subir {{maxFiles}} documentos.",
                autoProcessQueue: true,
                uploadMultiple: true,
                clickable: false,
                previewTemplate: "<div></div>",
                //acceptedFiles: extensionSupportedAbox,
                //maxFilesize: maxFileSizeAbox,
                init: function () {
                    this.on('sendingmultiple', function (file, xhr, formData) {
                        //formData["__RequestAntiForgeryToken"] = $(document.getElementsByName("__RequestVerificationToken")).val();
                        formData.append('id', '<%=Model.Id%>');
                        formData.append('itemId', '<%=Model.Document.Code%>');
                        formData.append('version', '<%=(Model.Document.IsActiveVersion ? string.Empty : Model.Document.VersionLabel)%>');
                        formData.append('fileName', '<%=Html.Encode(Model.Document.Title.SingleString)%>');
                        formData.append('language', '<%=Model.Document.Language%>');
                        //formData.append('language', 'es - ES');
                    });
                },
                processingmultiple: function () {
                    $("#ajax-indicator > span").text("Creando documentos...");
                    $("#ajax-indicator").show();
                },
                successmultiple: function (file, result) {
                    /*if (result.error) {
                        alert(result.reason);
                        location.reload();
                    } else {*/
                        location.reload();
                    //}
                },
                errormultiple: function () {
                    $("#ajax-indicator > span").text(ajaxText);
                    $("#ajax-indicator").hide();
                }
          });

            $(".PopupCommentInListAnnex").click(function () {
                IdPop = $(this).attr("value");
                $('.ui-dialog-buttonpane button:contains(Cancel)').html($("#cancel").val());
                $('#PopupCommentInListAnnex').dialog("open");
                return false;
            });

            $("#PopupCommentInListAnnex").dialog({
                bgiframe: true,
                modal: true,
                open: LoadPopupAnnexsForCommentary,
                autoOpen: false,
                height: 200,
                width: 150,
                buttons: {
                    Cancel: function () {
                        $(this).dialog('close');
                    }
                }
            });


      });

      function LoadPopupAnnexsForCommentary() {
          if (IdPop != "" ) {
              $("#PopupCommentInListAnnex").load(AppConfig.baseUrl + "Core/Comments/AddCommentForAnnex?IdAnnex=" + IdPop + "&Content=" + '<%=Model.Document.Id.ToString()%>');
          } 
      }

      $('.checkHashAnnex').live("click", function() {
          let id = $(this).attr("fileId");
          $.ajax({
              type: "POST",
              url: "<%=Url.Action("CheckHash","DocumentAnnexes",new { area="document"})%>",
              dataType: 'json',
              data: { id: id },
          })
            .done(function (response) {
                if (response) {
                    $("img#" + id).attr("alt", response.alt);
                    $("img#" + id).attr("title", response.alt);

                    if (response.State) {
                        $("img#" + id).attr("src", response.hashyes);
                    }
                    else {
                        $("img#" + id).attr("src", response.hashno);
                    }
                }
            });
      });
  </script>
<style>
    .pagination {
        width: auto !important;
    }
    img.checkHashAnnex {
        cursor: pointer;
    }
</style>
<% } %>


<div class="tab-content">
        <div class="listadoentabs">
        <div id="ListContent" <% if (!Model.Document.Folder.IsClosed) { %>dzone="dropzoneJsAnnexes" <% } %>>
            <%using (Html.BeginForm("MultipleDelete", "DocumentAnnexes", FormMethod.Post, new { id = "form", name = "form" }))
              {%>
            <%= Html.Hidden("itemId", Model.Document.Id) %>
            <%= Html.Hidden("Code", Model.Document.Code) %>
            <%= Html.Hidden("currentEnvironmentFolder", Model.Document.Folder == null ? Guid.Empty : Model.Document.Folder.Id)%>
            <%= Html.Hidden("version", Model.Document.IsActiveVersion ? string.Empty : Model.Document.VersionLabel)%>
            <%= Html.Hidden("destinationFolder","") %>
            <%= Html.Hidden("currentFolder", Model.Document.Folder == null ? Guid.Empty : Model.Document.Folder.Id)%>
            <%=Html.Hidden("ids_check", Model.Document.Id)%>
            
              <% if(Model.CanChangeDocumentTypeOnHolder)
               {%>
                    <%= Html.Hidden("changeDocumentTypeFromHolder", true) %>
            <% }else
               { %>
                    <%= Html.Hidden("changeDocumentTypeFromHolder", false) %>
            <% } %>

            <%= Html.Hidden("hHoldersId")%>
            <%= Html.Hidden("hholdersReference")%>
            
            <div>
            <%if (Model.CanEditDocument && !Model.Document.IsLocked && !Model.Document.IsRecord)
            {%>           
                <div class="Caccioneslistado">
                    <%= Html.DrawMultipleActions(Url, Model.ButtonActions, Model.DropDownActions, Model.Items.Count(), "Caccionesmultiples")%>
                    <%if (Model.Items != null && Model.Items.Count() > 0)
                        {%>
                        <span style="float: left; line-height: 30px; padding: 4px 10px; font-weight: bold;">
                        <a href="javascript:mostrarNuevo();" id="showNewL"><%= Html.Resource("Document, GoToNewAnnexe")%></a> 
                        </span>
                    <% } %>
                </div>
            <%} %>
            
            <% if (Model.Items.Count() > 0)
                   { %>
                    <div style="float: left;line-height: 30px;padding: 4px 10px">
                        <b><%=Html.Resource("Document, NumberOfPages") %> : </b>
                        <%= Model.GetNumOfPage(Html, Model.Items, Model.Document) %>
                    </div>
              <%=Html.ExtendedPager(Model.Items.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize), Html.Resource("Document, Annexes"), true, false)%>
                <% } %>  
               
            </div>
             <div id="ajaxGrid">
                     <% Html.RenderPartial("Grid", Model); %>

             </div>  
            <%}%>
            <%var metadataFileExplorer = Model.Document.FieldValues.FirstOrDefault(x => x.Field.Code == "fileExplorer");
                if (metadataFileExplorer != null)
                {
                    //Implementacion para el link de anexos externos
                    var type = metadataFileExplorer.Field.GetType();
                    MethodInfo methodInfo = type.GetMethod("DrawExternalLink");
                    object classInstance = Activator.CreateInstance(type, null);%>
                        <%=methodInfo != null ? methodInfo.Invoke(classInstance, new object[] { Html, metadataFileExplorer, Model }) : ""%>
                <% if (Model.AnnexesInServerValues.Count > 0)
               { %>
                    <% Html.RenderPartial("AnnexInServerGrid", Model); %>
             <% }%>
             <%};%>
        </div>
    </div>
     </div>

       <div id="PopupLink" title="<%= Html.Resource("Document, LinkToDocument") %>">
    <div id="PopupFolderSelection" title="Seleccione una carpeta"></div>
    <div id="PopupFolderSingleSelection" title="Buscar carpeta por codigo"></div>
    <div id="PopupFolderCopySelection" title="Seleccione una carpeta"></div>
    <div id="PopupHolderSelection" title="Seleccione un documento esperado"></div>
    <div id="PopupCommentInListAnnex" title="Ingrese un comentario"></div>

    </div>