<%@ Import Namespace="Adapting.Core.Membership" %>
<%@ Import Namespace="Adapting.Network.Helpers" %>
<%@ Import Namespace="MvcContrib.UI.Grid"%>
<%@ Import Namespace="System"%>
<%@ Import Namespace="System.Threading"%>
<%@ Import Namespace="Adapting.Document"%>
<%@ Import Namespace="Adapting.Document.Domain"%>
<%@ Import Namespace="Adapting.Network.Web.Helpers"%>
<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<Adapting.Document.Models.DocumentListViewModel>" %>
<%@ Import Namespace="Adapting.Common.Util" %>
<%@ Import Namespace="Adapting.Core.Contents" %>
<%@ Import Namespace="Adapting.Core.Web.Settings" %>
<%@ Import Namespace="Adapting.Document.Models" %>
<%@ Import Namespace="System.Web.Mvc" %>





<!--Add-->
   <!--Generar etiquetas-->
   <script type="text/javascript">
       $(document).ready(function () {

           var a = $('#documentListContent>table').find('a[href*="/Tags/CreateLabel/"]');
           a.click(function (e) {
               e.preventDefault();
               var code = this.id;
               $("#popupLabelOptions").dialog("option", "buttons",
			   [{
			       text: "Aceptar", click: function (firstPosition, elementsAmount, printers) {
			           var action = AppConfig.baseUrl + 'Core/CustomTags/CreateLabel/' + code + '?entity=document';
			           var first = $("#popupLabelOptionsfirstPosition").val();
			           //var first = $("#firstPosition").select().val();
			           var amount = $("#popupLabelOptionselementsAmount").val();
			           //var amount = $("#elementsAmount").val();
			           var printer = $("#popupLabelOptionsprinters").val();
			           //var printer = $("#printers").select().val();
			           if (action.indexOf("?") != -1) {
			               action += "&firstPosition=" + first + "&elementsAmount=" + amount + "&printers=" + printer;
			           } else {
			               action += "?firstPosition=" + first + "&elementsAmount=" + amount + "&printers=" + printer;
			           }
			           window.location.href = action;
			           $('#' + code).css('visibility', 'hidden');
			           $('#popupLabelOptions').dialog('close');
			       }
			   },
			   { text: "Cancelar", click: function () { $('#popupLabelOptions').dialog('close'); } }]);
               $("#popupLabelOptions").dialog("open");
			   document.getElementById('ui-dialog-title-popupLabelOptions').innerHTML = 'Etiqueta nuevo radicado';
           });

           <% if (!GlobalSettings.Current.UseRecycleBin || !(Request.QueryString["includeRemoved"] ?? string.Empty).Contains("true"))
              { %>
                    $("#moreMultipleActions>option[value*='Restore']").hide();
           <% }
              else
              { %>
                    $("#moreMultipleActions>option").not("[value*='Restore']").hide();
           <% } %>

           //DragAndDrop listado de documentos
           var ajaxText = $("#ajax-indicator > span").text();
           $("tr[dzone='dropzoneJsDocuments']").dropzone({
               url: "<%=Url.Action("AttachFileDragAndDrop", "Documents", new {area = "Document"})%>",
               maxFiles: 1,
               dictDefaultMessage: "Seleccione/Arrastre el fichero",
               dictFileTooBig: "El tamaño máximo es: {{maxFilesize}}MiB.",
               dictInvalidFileType: "Tipo de archivo invalido",
               autoProcessQueue: true,
               previewTemplate: "<div></div>",
               //acceptedFiles: extensionSupportedAbox,
               //maxFilesize: maxFileSizeAbox,
               init: function () {
                   //Para reemplazar el archivo, que solo se pueda subir uno a la vez
                   this.on("maxfilesexceeded", function (file) {
                       this.removeAllFiles();
                       this.addFile(file);
                   });
                   this.on('sending', function (file, xhr, formData) {
                       //formData["__RequestAntiForgeryToken"] = $(document.getElementsByName("__RequestVerificationToken")).val();
                       formData.append('id', $(file.previewElement).parent().attr('documentId'));
                   });
               },
               success: function (file, result) {
                   if (!result.error) {
                       location.reload();
                   } else {
                       alert(result.reason);
                       $("#ajax-indicator > span").text(ajaxText);
                       $("#ajax-indicator").hide();
                   }
               },
               processing: function () {
                   $("#ajax-indicator > span").text("Creando documento...");
                   $("#ajax-indicator").show();
               },
               error: function () {
                   $("#ajax-indicator > span").text(ajaxText);
                   $("#ajax-indicator").hide();
               }
           });
       });
   </script>

    <%= Html.DrawPopupLabelOptions("popupLabelOptions", 
        "(function(firstPosition,elementsAmount,printers){ "+
            "var action='"+Url.Action("CreateLabel", "Tags", new { area = "Network", Id = "", entity = "document"})+"';"+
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

<div id="dialog" title="Basic dialog">

</div>    
       
<!--EndAdd-->
<%
    Html.Grid(Model.Items).Columns(column =>
    {
        var listHidden = DocumentSettings.Current.ListPropertiesHiddenForDocument ?? string.Empty;
        var url = HttpContext.Current.Request.Url.ToString();
        bool isRemoved = url.ToLower().Contains("list?includeremoved=true"); 
                                      
                                      
        if (Model.IsSelectable)
        {
            column.For(p => "<span class='notdraggablezone'>" + Html.CheckThis(p.Id) + "</span>").Named(Html.CheckAll("documentListContent")).Encode(false);
        }
        column.For(p => p.IsLocked && this.ViewContext.HttpContext.User.Identity.Name.ToLower() != p.LockedBy.ToLower() && this.ViewContext.HttpContext.User.Identity.Name.ToLower() != p.Author.ToLower() && !this.ViewContext.HttpContext.User.IsInRole(Role.Admin) && !this.ViewContext.HttpContext.User.IsInRole(Role.Partner) && !this.ViewContext.HttpContext.User.IsInRole(Role.SuperUser)
            ? Html.Image(MimeHelper.MimeTypeImageSource(p.MainFile != null ? p.MainFile.MimeType : string.Empty, true), p.MainFile != null ? p.MainFile.Name : string.Empty)
            : Html.FileImageActionLink(p.MainFile, "GetFile", "Documents", new { area = "Document", id = p.Code, version = p.VersionLabel })).HeaderAttributes(new Hash(Class => "tcolumnapeq", scope => "col")).Encode(false).Named(Model.IsSelectable ? Html.Label("countCheckDocument", "(0)", new { id = "countCheckDocument" }).ToString() : "");
        if (Model.IsShowColumn("Title", listHidden)) column.For(p => p.IsLocked || p.Folder.IsClosed
            ? string.Format("{0} {1}", Html.ActionLink(p.Title.SingleString, "Show", "Documents", new { Id = p.Code, version = p.VersionLabel }, null), p.IsLocked ? string.Format("({0})", Html.Resource("Document, Locked")) : string.Empty)
        : Html.EditViewLink(p.Title.ToString(Thread.CurrentThread.CurrentCulture.Name), "Show", "Edit", "Documents", new { Id = p.Code, version = p.VersionLabel }, Model.CanEditDocuments)).Attributes(Class => "tdhidden").Encode(false).HeaderAttributes(new Hash(Class => "tcolumnagran hiddenth", scope => "col")).Named( isRemoved ? Html.Resource("Document, Affair") : Html.OrderbyLink(Html.Resource("Document, Affair"), "Title", "document"));


        if (DocumentSettings.Current.HasRelations)
        {
            if (Model.IsShowColumn("Relations", listHidden)) column.For(p => Html.ImageActionLink(Url.Content("~/Content/Images/documentlink.png"), Html.Resource("Document, Relations"), "List", "DocumentRelations", Html.Resource("Document, Relations"), new { itemId = p.Code })).HeaderAttributes(new Hash(Class => "tcolumnapeq", scope => "col")).CellCondition(x => x.HasRelations).Encode(false);
        }

        // Muestra icono si el documento es de entrada/salida/interno

        // column.For(p => p.Class!= null && p.Class.Id!= Guid.Empty &&!String.IsNullOrEmpty(p.Class.Icon) ? Html.Image(Url.Content("~/Content/Images/"+p.Class.Icon+""),Html.Resource("Document,"+p.Class.Name+"")):  p.Mode == DocumentRegistryMode.In ? Html.Image(Url.Content("~/Content/Images/ico_cunyo_in.png"), Html.Resource("Document, IN")) : p.Mode == DocumentRegistryMode.Out ? Html.Image(Url.Content("~/Content/Images/ico_cunyo_out.png"), Html.Resource("Document, OUT")) : p.Mode == DocumentRegistryMode.Normal ? Html.Image(Url.Content("~/Content/Images/ico_cunyo_normal.png"), Html.Resource("Document, NORMAL")) : new MvcHtmlString(string.Empty)).HeaderAttributes(new Hash(Class => "tcolumnapeq", scope => "col")).Encode(false);

        if (Model.IsShowColumn("Mode", listHidden)) column.For(p => p.Mode == DocumentRegistryMode.In ? Html.Image(Url.Content("~/Content/Images/ico_cunyo_in.png"), p.Class != null ? p.Class.Name.ToString()+"("+p.Mode+")" : "") : p.Mode == DocumentRegistryMode.Out ? Html.Image(Url.Content("~/Content/Images/ico_cunyo_out.png"), p.Class != null ? p.Class.Name.ToString()+"("+p.Mode+")" : "") : p.Mode == DocumentRegistryMode.Normal ? Html.Image(Url.Content("~/Content/Images/ico_cunyo_normal.png"), p.Class != null ? p.Class.Name.ToString()+"("+p.Mode+")" : "" ) : new MvcHtmlString(string.Empty)).HeaderAttributes(new Hash(Class => "tcolumnapeq", scope => "col")).Encode(false);
        
        if (Model.IsShowColumn("MainFile", listHidden)) column.For(p => p.MainFile !=null ? p.MainFile.Name : string.Empty).Attributes(Class => "tdhidden", style=>"display:none").Encode(false).Named(Html.Resource("Document , MainFile")).HeaderAttributes(new Hash(Class => "tcolumnapeq hiddenth", scope => "col", style=>"display:none")).Encode(false);
        if (Model.IsShowColumn("FileAnnexes", listHidden)) column.For(p => Model.FileAnnexesName(p.FileAnnexes)).Attributes(Class => "tdhidden", style=>"display:none").Encode(false).Named(Html.Resource("Core, Files")).HeaderAttributes(new Hash(Class => "tcolumnapeq hiddenth", scope => "col", style=>"display:none")).Encode(false);
        
        if (Model.IsShowColumn("Mode", listHidden)) column.For(p => p.Mode.ToString()).Attributes(Class => "tdhidden", style=>"display:none").Encode(false).Named(Html.Resource("Core, Mode")).HeaderAttributes(new Hash(Class => "tcolumnapeq hiddenth", scope => "col", style=>"display:none")).Encode(false);


        if (Model.CanLabel)
        {
            // Muestra icono si el documento no esta etiquetado
            column.For(p => Html.ImageActionLink(Url.Content("~/Content/Images/label.png"), "", "CreateLabel", "Tags", Html.Resource("Document, GenerateTag"), new { area = "Network", Id = p.Code, entity = "document" }, new { onClick = "javascript:if($(this) != null){$(this).hide();}", Id = p.Code })).HeaderAttributes(new Hash(Class => "tcolumnapeq", scope => "col")).CellCondition(x => (!x.IsLabeled && (x.Mode == DocumentRegistryMode.In || x.Mode == DocumentRegistryMode.Out)&& !x.EntityType.Code.ToLower().Contains(".el."))).Encode(false);
        }

        // Muestra icono si el documento esta bloqueado
        if (Model.IsShowColumn("Locked", listHidden)) column.For(p => Html.Image(Url.Content("~/Content/Images/doclocked.png"), p.LockedBy.ToLower() != this.ViewContext.HttpContext.User.Identity.Name.ToLower() ? string.Format("Documento bloqueado por el usuario {0}", p.LockedBy) : "Usted esta bloqueando este documento")).HeaderAttributes(new Hash(Class => "tcolumnapeq", scope => "col")).CellCondition(x => x.IsLocked).Encode(false);

        // Muestra icono si el documento esta archivado          
        if (Model.IsShowColumn("Archived", listHidden)) column.For(p => Html.Image(Url.Content("~/Content/Images/archive.png"), Html.Resource("Document, archived"))).HeaderAttributes(new Hash(Class => "tcolumnapeq", scope => "col")).CellCondition(x => x.IsArchived).Encode(false);

        // Muestra icono si el documento no ha sido descargado por el usuario actual
        if (Model.IsShowColumn("Downloaded", listHidden)) column.For(p => Html.Image(Url.Content("~/Content/Images/downloaded.gif"), Html.Resource("Core, Downloaded"))).CellCondition(x => x.MainFile != null && x.MainFile.DownloadedUsers.Any(y => y.UserName.ToLower() == this.ViewContext.HttpContext.User.Identity.Name.ToLower())).HeaderAttributes(new Hash(Class => "tcolumnapeq", scope => "col")).Encode(false);

        // Muestra icono si el documento es un record
        if (Model.IsShowColumn("Record", listHidden)) column.For(p => Html.Image(Url.Content("~/Content/Images/record.png"), Html.Resource("Document, Record")).ToString()).CellCondition(x => x.IsRecord).Encode(false);

        if (Model.IsShowColumn("Author", listHidden)) column.For(p => !p.Author.IsNullOrEmpty()
              ? string.Format("{0}", Html.ActionLink(p.Author, "Show", "Users", new { Id = p.Author, Area = "Network" }, null) ) : "").Attributes(Class => "tdhidden").Encode(false).Named(Html.Resource("Core, Author")).HeaderAttributes(new Hash(Class => "hiddenth"));

        column.For(p => "<span id='code' class='notdraggablezone'>" + p.Code + "</span>").Attributes(Class => "tdhidden").Named(isRemoved ? Html.Resource("Core, Code") : Html.OrderbyLink<Document>(Html.Resource("Core, Code"), x => x.Code, "document")).HeaderAttributes(new Hash(Class => "hiddenth")).Encode(false);

        if (Model.ShowParent)
        {
            if (Model.IsShowColumn("Location", listHidden)) column.For(p => (p.Folder.EntityDiscriminator == "folder" ? Html.ImageActionLink(Url.Content("~/Content/Images/folder_small.png"),string.Format("{0} ({1})",p.Folder.Name,p.Folder.Code),"Show","Folders",new {id = p.Folder.Code}).ToString():
                                                                     Html.ImageActionLink(Url.Content("~/Content/Images/casefolder_small.png"),string.Format("{0} ({1})",p.Folder.Name,p.Folder.Code),"Show","CaseFolders",new {id = p.Folder.Code}).ToString()) +
                           (p.Folder.IsArchived ? Html.Image(Url.Content("~/Content/Images/archive.png"), Html.Resource("Document, archived"),new {style = "width: 10px" }).ToString() : "") +
                           (p.Folder.IsClosed ? Html.Image(Url.Content("~/Content/Images/closed.png"), Html.Resource("Document, closed"),new {style = "width: 10px" }).ToString() : "")).Named(Html.Resource("Document, Location")).Encode(false);

            if (Model.IsShowColumn("Location", listHidden)) column.For(p =>  p.Folder != null ? p.Folder.Code : string.Empty).Attributes(Class => "tdhidden", style => "display:none").Named(Html.Resource("Document, Location")).HeaderAttributes(new Hash(Class => "hiddenth", style => "display:none"));
        }


        if (GlobalSettings.Current.UseRecycleBin && (Request.QueryString["includeRemoved"]??string.Empty).Contains("true"))
        {
            column.For(p => p.IsRemoved ? Html.ActionLink(p.Folder.Title.SingleString, "Explore", "Browser", new { Id = p.Folder.Code }, null) : MvcHtmlString.Empty).Encode(false).Named(Html.Resource("Document, Folder"));
            //column.For(p => p.Author).Encode(false).Named(Html.Resource("Document, Author"));
        }

        if (DocumentSettings.Current.HasVersions)
        {
            if (Model.IsShowColumn("DocumentTypeVersionable", listHidden))  column.For(p => p.IsDocumentTypeVersionable ? p.VersionLabel : string.Empty).Attributes(Class => "tdhidden").Encode(false).Named(isRemoved ? Html.Resource("Document, Version") : Html.OrderbyLink<Document>(Html.Resource("Document, Version"), x => x.VersionLabel, "document")).HeaderAttributes(new Hash(Class => "hiddenth"));
        }

       
        if (DocumentSettings.Current.HasDocumentWorkflow)
        {
            if (Model.IsShowColumn("WorkflowState", listHidden)) column.For(p => Html.Resource("Workflow, " + p.WorkflowState).SanitizeWorkflow()).Attributes(Class => "tdhidden").Named(isRemoved ? Html.Resource("Core, State"): Html.OrderbyLink<Document>(Html.Resource("Core, State"), x => x.WorkflowState, "document")).HeaderAttributes(new Hash(Class => "hiddenth")).CellCondition(p => !string.IsNullOrEmpty(p.WorkflowState));
        }
        if (Model.IsShowColumn("Locked", listHidden)) column.For(p =>  p.IsLocked ? p.LockedBy.ToString() : string.Empty).Attributes(Class => "tdhidden", style=>"display:none").Encode(false).Named(Html.Resource("Core, LockedBy")).HeaderAttributes(new Hash(Class => "tcolumnapeq hiddenth", scope => "col", style=>"display:none")).Encode(false);
        if (Model.IsShowColumn("Class", listHidden)) column.For(p =>  p.Class != null ?  p.Class.Code.ToString(): string.Empty).Attributes(Class => "tdhidden", style => "display:none").Named(Html.Resource("Core, Class")).HeaderAttributes(new Hash(Class => "hiddenth", style => "display:none"));
        if (Model.IsShowColumn("RiskLevelInformation", listHidden)) column.For(p =>  !string.IsNullOrEmpty(p.RiskLevelInformation) ?  p.RiskLevelInformation : string.Empty).Attributes(Class => "tdhidden", style => "display:none").Named(Html.Resource("Core, CaptionLevelRiskPermission")).HeaderAttributes(new Hash(Class => "hiddenth", style => "display:none"));
        
        if (Model.IsShowColumn("DateCreated", listHidden)) column.For(p => Html.ParseDate(p.DateCreated.ToLocalTime())).Attributes(Class => "tdhidden").Encode(false).Named(isRemoved ? Html.Resource("Core, DateCreated") : Html.OrderbyLink(Html.Resource("Core, DateCreated"), "DateCreated", "document")).HeaderAttributes(new Hash(Class => "hiddenth"));
        if (Model.IsShowColumn("DateModified", listHidden)) column.For(p => Html.ParseDate(p.DateModified.ToLocalTime())).Attributes(Class => "tdhidden").Named(isRemoved ? Html.Resource("Core, DateModified") : Html.OrderbyLink(Html.Resource("Core, DateModified"), "DateModified", "document")).HeaderAttributes(new Hash(Class => "hiddenth"));
        if (Model.IsShowColumn("OfficialDate", listHidden)) column.For(p => p.OfficialDate != null ? p.OfficialDate.Value.ToLocalTime().ToString() : string.Empty).Attributes(Class => "tdhidden").Named(isRemoved ? Html.Resource("Core, OfficialDate") : Html.OrderbyLink(Html.Resource("Core, OfficialDate"), "OfficialDate", "document")).HeaderAttributes(new Hash(Class => "hiddenth"));
        if (Model.IsShowColumn("TrdVersionId", listHidden)) column.For(p => Model.ConvertIdVersionTrd(p.TrdVersionId)).Attributes(Class => "tdhidden", style=>"display:none").Encode(false).Named(Html.Resource("Core, VersionTrd")).HeaderAttributes(new Hash(Class => "tcolumnapeq hiddenth", scope => "col", style=>"display:none")).Encode(false);
        if (Model.IsShowColumn("TrdEntityType", listHidden)) column.For(p => Model.ConvertIdTrdEntityType(p.TrdEntityType)).Attributes(Class => "tdhidden", style=>"display:none").Encode(false).Named(Html.Resource("Core, TrdEntityType")).HeaderAttributes(new Hash(Class => "tcolumnapeq hiddenth", scope => "col", style=>"display:none")).Encode(false);
    })
        .Attributes(@id => "Doc-grid")
  .Empty(string.Format("<span class=\"tdempty\" >{0}</span>", Html.Resource("Core, NoEntityFound", Html.Resource("Document, documents").ToLower())))
  .RowAttributes(x => new Dictionary<string, object> { { "dzone", "dropzoneJsDocuments" }, { "documentId", x.Item.Id }, { "draggable", "contentBrowser" } })
  .Render();

%>