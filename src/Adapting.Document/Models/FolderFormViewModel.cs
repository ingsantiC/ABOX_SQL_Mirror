namespace Adapting.Document.Models
{
    using System.Web;
    using System.Web.Routing;
    using Core.Membership;
    using System;
    using System.Collections.Generic;
    using System.Web.Mvc;
    using Core.Metadata;
    using Core.Contents;
    using Core.Web.Extensions;
    using Core.Web.Models;
    using Domain;
    using Services;
    using Microsoft.Practices.ServiceLocation;
    using Adapting.Document.Utils;

    public class FolderFormViewModel : FormViewModel<Folder, Guid>
    {
        public override bool IsNew()
        {
            return (Id == Guid.Empty && (Code == Guid.Empty.ToString() || string.IsNullOrEmpty(Code)));
        }

        public IList<Folder> RootFolders { get; set; }
        public Func<Folder, bool> ExcludeFolders { get; set; }
        public IList<Folder> UnlinkedFolders { get; set; }
        public string FolderHierarchy { get; set; }

        public IList<FolderType> AllFolderTypes { get; set; }

        public Folder SelectedFolder { get; set; }
        public Folder CurrentParentFolder { get; set; }
        public bool NewMode { get; set; }
        public bool CopyMode { get; set; }
        public bool MoveMode { get; set; }
        public string[] Cultures { get; set; }

        public string LabelName { get; set; }

        /// <summary>
        /// Indica si se ha enviado el form con Guardar y Continuar
        /// </summary>
        public bool SaveAndContinue { get; set; }

        /// <summary>
        /// Indica si ha cambiado el padre de la carpeta para reconstruir la cache del contenido
        /// </summary>
        public bool HasChangeParent { get; set; }

        /// <summary>
        /// Obtiene valor del nombre del autor de la carpeta
        /// </summary>
        /// <value>
        /// 	Nombe del autor de la carpeta
        /// </value>
        public string AuthorName { get; set; }

        /// <summary>
        /// campo utilizado para actializar la fecha de alta desde cambio de propiedades del folder/casefolder
        /// </summary>
        /// <value>
        /// nueva fecha de alta
        /// </value>
        public DateTime? NewDateCreated { get; set; }
        /// <summary>
        /// Campo utilizado para actulizar el codigo desde cambio de propiedades del folde/casefolder
        /// </summary>
        public string NewFolderCode { get; set; }

        /// <summary>
        /// obtiene una url para luego cargarla post quick new
        /// </summary>
        public string GoUrl { get; set; }

        /// <summary>
        /// Campo de fecha (Desde) para obtener los documentos para generar el zip de la carpeta.
        /// </summary>
        public DateTime? CreateZipFromDate { get; set; }

        /// <summary>
        /// Campo de fecha (Hasta) para obtener los documentos para generar el zip de la carpeta.
        /// </summary>
        public DateTime? CreateZipToDate { get; set; }

        public override void UpdateItem(Folder item)
        {
            item.EntityType = Item.EntityType;
            item.Title = Item.Title;
            item.Author = Item.Author;
            item.Code = Item.Code;
            
            if (item.Parent!=Item.Parent)
            {
                this.HasChangeParent = true;
            }

            item.Parent = Item.Parent;

            item.Description = Item.Description;
            item.Keywords = Item.Keywords;

            // Solo permito cambiar la condición de protegido al super o partner
            if (HttpContext.Current != null && (HttpContext.Current.User.IsInRole(Role.SuperUser) || HttpContext.Current.User.IsInRole(Role.Partner)))
            {
                item.IsProtected = Item.IsProtected;
            }

            // Metadatos (añadimos los de tipo fichero que no se han actualizado)
            foreach (var fieldValue in item.FieldValues)
            {
                if ((fieldValue.Field.Type == FieldType.File || fieldValue.Field.Type == FieldType.Flash || fieldValue.Field.Type == FieldType.Image || fieldValue.Field.Type == FieldType.Video) && !Item.FieldValues.Contains(fieldValue))
                {
                    Item.FieldValues.Add(fieldValue);
                }
            }

            foreach (var fieldValue in Item.FieldValues)
            {
                item.SetFieldValue(fieldValue.Field, fieldValue.Value);
            }

        }

        public override void Validate(Controller controller)
        {
            var contentService = ServiceLocator.Current.GetInstance<IContentService>();

            if (IsNew())
            {
                var f = contentService.GetContentByCode(Item.Code);
                if (f != null && (f is Folder))
                {
                    controller.ModelState.AddModelError("Code", controller.S("InvalidCode"));
                }               
            }
            else
            {
                var folderService = ServiceLocator.Current.GetInstance<IFolderService>();
                var content = contentService.GetContentByCode(Item.Code);

                if (content != null && content.Id != Id && (content is Folder))
                {
                    controller.ModelState.AddModelError("Code", controller.S("InvalidCode"));
                }
                if(Item.Parent!=null)
                {
                    var isChildFolder = folderService.IsChildFolder(Item, Item.Parent);
                    if(isChildFolder)
                    {
                        controller.ModelState.AddModelError("parentFolder", controller.S("TargetParentFolderIsSubfolder", "Messages", new object[] { Item.Parent.Name, Item.Name }));
                    }
                }
                
            }

            // Comprobamos si el contenido padre permite añadir contenidos (para ello se requiere Control Total)
            if (this.IsNew() && Item.Parent != null)
            {
                var authorizationService = ServiceLocator.Current.GetInstance<IAuthorizationService>();
                if (!authorizationService.CheckStaticAccess(ContentPermissionType.Edit.ToString(), controller.User, Item.Parent) ||
                    !authorizationService.CheckStaticAccess(ContentPermissionType.Delete.ToString(), controller.User, Item.Parent))
                {
                    controller.ModelState.AddModelError("parentFolder", controller.Resource("Core, ParentTotalControlPermissionRequired"));
                }
            }

            base.Validate(controller);
        }

        public override RouteValueDictionary GetFormRouteValues()
        {
            return new RouteValueDictionary { { "Id", this.Item.Code }, { "SelectedTab", SelectedTab } };
        }

        public  List<SelectListItem> TrdVersionlist()
        {

            var trdVersion = ServiceLocator.Current.GetInstance<ITrdVersionService>();

            List<SelectListItem> trdversionLabel = new List<SelectListItem>();
           
            
            
            foreach (var item in trdVersion.TrdVersions)
            {
                if (item.IsActive || ToolsTrdVersion.HasBeenActivated(item.Id)){

                    trdversionLabel.Add(new SelectListItem { Value = item.Id.ToString(), Text = item.IsActive ? $"{item.VersionLabel} \U0001F7E2" : $"{item.VersionLabel}" });
                }
               
            }


            return trdversionLabel;

        }

        public static string ViewFolder(Guid idFolder)
        {
            var _documentService = ServiceLocator.Current.GetInstance<IDocumentService>();
            var folder = _documentService.GetFolder(idFolder);
            if (folder != null)
            {
                return folder.Name;
            }

            return string.Empty;

        }

    }
}
