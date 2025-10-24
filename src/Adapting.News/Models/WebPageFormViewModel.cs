namespace Adapting.News.Models
{
    using System;
    using System.Collections.Generic;
    using System.Web;
    using System.Web.Mvc;
    using System.Web.Routing;
    using Common.Util;
    using Core.Contents;
    using Core.Portal;
    using Core.Web.Extensions;
    using Core.Web.Models;
    using Core.Web.Settings;
    using Domain;
    using Microsoft.Practices.ServiceLocation;
    using Core.Metadata;

    public class WebPageFormViewModel : FormViewModel<WebPage, Guid>
    {
        public IList<WebPageType> AllWebPageTypes { get; set; }
        public IList<StaticContentCategory> Categories { get; set; }
        
        public bool IsCodeEditable { get; set; }

        /// <summary>
        /// Obtiene o establece el listado de estados posibles en el alta de una página web
        /// </summary>
        public SelectList InitialStates { get; set; }

        public HttpPostedFileBase Banner { get; set; }
        public string Url { get; set; }

        public IList<SiteView> SiteViews { get; set; }
        public SiteView SiteView { get; set; }
        public string SiteViewUrl { get; set; }

        /// <summary>
        /// Indica si ha cambiado el padre de la página para reconstruir la cache del contenido
        /// </summary>
        public bool HasChangeParent { get; set; }

        /// <summary>
        /// Indica si se está previsulaizando la página web, para abrir una nueva ventana
        /// </summary>
        public bool Preview { get; set; }

        
        public override bool IsNew()
        {
            return (this.Id == Guid.Empty && (this.Code == Guid.Empty.ToString() || string.IsNullOrEmpty(this.Code)));
        }

        public override void UpdateItem(WebPage item)
        {
            item.Name = this.Item.Name;
            item.EntityType = this.Item.EntityType;
            item.Code = this.Item.Code.ConvertToAlias();
            item.Title = this.Item.Title;
            if (item.Parent != this.Item.Parent)
            {
                this.HasChangeParent = true;
            }
            item.Parent = Item.Parent;
            item.Category = Item.Category;

            if (IsNew())
            {
                // Si ha cambiado el estado, actualizo la fecha
                if (item.WorkflowState != this.Item.WorkflowState || string.IsNullOrEmpty(Item.WorkflowState))
                {
                    item.WorkflowStateDate = DateTime.Now.ToUniversalTime();
                }

                if (!string.IsNullOrEmpty(this.Item.WorkflowState))
                {
                    item.WorkflowState = this.Item.WorkflowState;
                }
            }

            if (!this.IsNew())
            {
                if (this.Item.Body != item.Body)
                {
                    item.BodyBackup = item.Body;
                }
            }
            else
            {
                item.BodyBackup = this.Item.Body;
            }

            item.Body = this.Item.Body;

            // Metadatos (añadimos los de tipo fichero que no se han actualizado, 
            // ya que solo vendrán con valor cuando se sustituye el fichero)
            foreach (var fieldValue in item.FieldValues)
            {
                if ((fieldValue.Field.Type == FieldType.File || fieldValue.Field.Type == FieldType.Flash || fieldValue.Field.Type == FieldType.Image || fieldValue.Field.Type == FieldType.Video) && !this.Item.FieldValues.Contains(fieldValue))
                {
                    this.Item.FieldValues.Add(fieldValue);
                }
            }

            // Actualizamos campos variables
            foreach (var fieldValue in this.Item.FieldValues)
            {
                item.SetFieldValue(fieldValue.Field, fieldValue.Value);
            }

            item.MetaTitle = this.Item.MetaTitle;
            item.MetaDescription = this.Item.MetaDescription;

            if (this.Item.MetaKeyWords != null && this.Item.MetaKeyWords.Count > 0)
            {
                item.MetaKeyWords.Clear();

                foreach (var element in this.Item.MetaKeyWords)
                {
                    item.MetaKeyWords.Add(element);
                }
            }

            item.FriendlyUrl = this.Item.FriendlyUrl;
            item.HasFriendlyUrl = this.Item.HasFriendlyUrl;
        }

        public override void Validate(Controller controller)
        {
            base.Validate(controller);

            var contentService = ServiceLocator.Current.GetInstance<IContentService>();

            if (string.IsNullOrEmpty(Item.Code))
            {
                controller.ModelState.AddModelError("Code", controller.S("NoCode", "Messages"));
            }

            if (IsNew())
            {
                if (contentService.GetContentByCode(Item.Code) != null)
                {
                    controller.ModelState.AddModelError("Code", controller.S("InvalidCode"));
                }
            }
            else
            {
                var content = contentService.FindContentsByCodeExceptActualContent(Item.Code, Id);

                if (content.Count > 0)
                {
                    controller.ModelState.AddModelError("Code", controller.S("InvalidCode"));
                }
            }

            if (Item.Category == null)
            {
                controller.ModelState.AddModelError("category", controller.S("SelectCategory", "Messages"));
            }

            // Comprobación de la extensión y tamaño de la foto
            if (this.Banner != null)
            {

                if (!Common.Validation.ValidationHelpers.IsSupportedExtension(this.Banner.FileName, GlobalSettings.Current.SupportedImageExtensions))
                {
                    controller.ModelState.AddModelError("banner", controller.S("NoSupportedImage"));
                }
                else
                {
                    if (Banner.ContentLength > 307200) // Máx. 300 kb
                    {
                        controller.ModelState.AddModelError("banner", controller.S("ImageSizeExceeded"));
                    }
                }
            }
        }

        public override RouteValueDictionary GetFormRouteValues()
        {
            return new RouteValueDictionary { { "Id", this.Item.Code }, { "SelectedTab", SelectedTab }, {"Preview" , this.Preview}, {"siteView", this.SiteView!=null ? this.SiteView.Id : 0}};
        }
    }
}
