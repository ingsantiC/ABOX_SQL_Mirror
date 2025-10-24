namespace Adapting.Document.Metadata
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Web;
    using System.Web.Mvc;
    using Core.Attributes;
    using Core.Contents;
    using Core.Metadata;
    using Core.Web.Extensions;
    using Domain;
    using Microsoft.Practices.ServiceLocation;
    using Services;
    using Common.Interfaces;
    using Helpers;

    [FieldImpl("Folder", Description = "Campo que permite asignar una carpeta como valor de un metadato")]
    public class FolderField : Field
    {
        public override string Type
        {
            get { return FieldType.Folder; }
        }

        public virtual IDocumentService DocumentService
        {
            get { return ServiceLocator.Current.GetInstance<IDocumentService>(); }
        }

        public virtual FolderType FolderType
        {
            get
            {
                Guid id;

                if (Guid.TryParse(this.MaxValue, out id))
                {

                    var folderType = this.DocumentService.GetFolderType(id);

                    return folderType;
                }

                return null;
            }


        }

        public static IList<EntityTypeBase> RootFolderTypes
        {
            get
            {
                var documentService = ServiceLocator.Current.GetInstance<IDocumentService>();

                var alltypes = documentService.FindAllFolderTypes();

                var list = new List<EntityTypeBase>();

                foreach (var tp in alltypes.ToList())
                {
                    list.Add(tp);
                }

                return list;

            }

        }

        public override MvcHtmlString ViewMinMaxValues(HtmlHelper helper, Field field)
        {
            var sb = new StringBuilder();


            if (!string.IsNullOrEmpty(this.MaxValue) && this.FolderType != null)
            {

                sb.AppendFormat("Tipo de carpeta es: {0}", this.FolderType.Name.SingleString);
            }

            return MvcHtmlString.Create(sb.ToString());
        }

        public override IDictionary<string, string> ValidateDefinition()
        {
            var result = new Dictionary<string, string>();

            Guid defaulValue;

            var hasDefault = false;

            Guid.TryParse(this.DefaultValue.TrimEnd(','), out defaulValue);

            if (defaulValue != Guid.Empty)
            {
                hasDefault = true;
            }

            if (hasDefault)
            {
                var folder = this.DocumentService.GetFolder(defaulValue);
                if (folder == null)
                {
                    result.Add("DefaultValue", "El folder no existe en la base de datos");

                    return result;
                }

                if (this.FolderType != null)
                {
                    if (!folder.EntityType.IsEqualsOrIsChildType(this.FolderType))
                    {
                        result.Add("DefaultValue",
                              string.Format(
                                  "La carpeta seleccionada no es del tipo {0}, del cual debe ser este metadato",
                                  this.FolderType.Name.SingleString));
                    }
                }

            }
            return result;
        }

        public override string ValidateValue(string attemptedValue)
        {
            if (this.Compulsory && string.IsNullOrEmpty(attemptedValue))
            {
                return "El campo es obligatorio";
            }

            if (string.IsNullOrEmpty(attemptedValue))
            {
                return string.Empty;
            }


            Guid folderId;
            if (!Guid.TryParse(attemptedValue, out folderId))
            {
                return "El valor no se puede convertir a un Guid";
            }

            var folder = this.DocumentService.GetFolder(folderId);

            if (this.Compulsory&& folder == null)
            {
                return "El folder no existe en la base de datos";
            }


            return string.Empty;
        }

        public override string FormatValue(HtmlHelper helper, string value)
        {
            Guid folderId;
            if (!Guid.TryParse(value, out folderId))
            {
                Folder folder = DocumentService.GetFolder(value);
                if (folder != null)
                    return folder.Id + "";
            }

            return value;
        }

        public override object Clone()
        {
            var copy = new FolderField();

            return this.CloneValues(copy);
        }

        public override string StringValue(HtmlHelper helper, string value, StaticContent content)
        {
            if (string.IsNullOrEmpty(value)) return helper.Resource("Core, None");
            var clearValue = value.TrimEnd(',');
            Guid folderId;
            if (Guid.TryParse(clearValue, out  folderId))
            {
                var folder = this.DocumentService.GetFolder(folderId);
                if (folder != null)
                {
                    return string.Format("{0}({1})", folder.Name, folder.Code);
                }
            }
            return helper.Resource("Core, None");
        }

        public override MvcHtmlString ViewValue(HtmlHelper helper, string value,StaticContent content)
        {
            // En el caso de que el documento tenga un valor de metadato con el id del folder.
            if (!string.IsNullOrEmpty(value))
            {
                var clearValue = value.TrimEnd(',');
                Guid folderId;
                if (Guid.TryParse(clearValue, out  folderId))
                {
                    var selectedFolder = this.DocumentService.GetFolder(folderId);

                    if (selectedFolder != null)
                    {

                            var folderLink = helper.DrawFolderInheritance(selectedFolder, "Browser");
                        
                        return folderLink;
                    }
                }
            }

            return new MvcHtmlString(helper.Resource("Core, None"));
            
        }
        public override MvcHtmlString DrawHtml(HtmlHelper helper, Field field, FieldValue fieldValue, StaticContent content)
        {
            Folder selectedFolder = null;

            // Evalua si el documento tiene un valor en el metadato
            if (fieldValue != null)
            {
                // En el caso de que el documento tenga un valor de metadato con el id del folder.
                if (!string.IsNullOrEmpty(fieldValue.Value))
                {
                    // Convierte el valor que esta guardado en un GUID
                    Guid FolderId;
                    if (Guid.TryParse(fieldValue.Value, out  FolderId))
                    {
                        //Busco en Abox el folder con ese id.
                        selectedFolder = this.DocumentService.GetFolder(FolderId);
                    }
                }
            }

            // Contiene metodos para construir urls en aplicaciones Asp.Net MVC
            var urlhelper = new UrlHelper(HttpContext.Current.Request.RequestContext);

            //Llamamos al helper de Abox que crea el popup.
            var popup = CreateHtmlPopup("field" + field.Id + "_" + field.Schema.Id, this.DefaultValue, helper, urlhelper,
                                        selectedFolder);

            var image = helper.FolderImage((IEntity<Guid>)selectedFolder);

            return MvcHtmlString.Create(image.ToHtmlString()+" "+popup.ToHtmlString());
        }

        /// <summary>
        ///  Método para crear el Popup del folder en el momento de definir el metadato
        /// </summary>
        /// <param name="helper"></param>
        /// <param name="url"></param>
        /// <param name="defaultValue"></param>
        /// <returns></returns>
        public static MvcHtmlString DefaultValuePopup(HtmlHelper helper, UrlHelper url, string defaultValue)
        {
            return DefaultValuePopup(helper, url, defaultValue, "FolderDefaultValue");
        }

        public static MvcHtmlString DefaultValuePopup(HtmlHelper helper, UrlHelper url, string defaultValue, string name)
        {
            var popup = CreateHtmlPopup(name, defaultValue, helper, url, null);
            var image = helper.FolderImage("folder.gif");
            return MvcHtmlString.Create(image.ToHtmlString() + " " + popup.ToHtmlString());
        }


        private static MvcHtmlString CreateHtmlPopup(string name, string folderDefaultValue, HtmlHelper helper, UrlHelper url, Folder selectedFolder)
        {

            var documentService = ServiceLocator.Current.GetInstance<IDocumentService>();

            if (!string.IsNullOrEmpty(folderDefaultValue))
            {
                if (selectedFolder == null)
                {
                    Guid folderId;
                    if (Guid.TryParse(folderDefaultValue, out folderId))
                    {
                        selectedFolder = documentService.GetFolder(folderId);
                    }
                }

            }

            var urlPopup = url.Action("ShowPopupFolderSelectionWithFilter", "Folders",
                                          new
                                          {
                                              id = selectedFolder == null ? Guid.Empty : selectedFolder.Id,
                                              area = "Document",
                                              singleResult = true,
                                              labelName = name,
                                              popupHolderSelector = false, 
                                              allowOnlyFolders = true, 
                                              SimpleCaseFolderResult = true,
                                              prefix = name,
                                              popupName = name
                                          });

            var popup = helper.ModalPopupWithUniqueResult<Folder, Guid>(name,
                                                               urlPopup,
                                                              "Selección de carpeta",
                                                              selectedFolder, "900", "400", true);

            return MvcHtmlString.Create(popup.ToHtmlString());
        }
    }
}
