namespace Adapting.News.Models
{
    using System;
    using System.Collections.Generic;
    using System.Web;
    using System.Web.Mvc;
    using System.Web.Routing;
    using Common.Util;
    using Core.Contents;
    using Core.Metadata;
    using Core.Portal;
    using Core.Web.Extensions;
    using Core.Web.Models;
    using Core.Web.Settings;
    using Domain;
    using Microsoft.Practices.ServiceLocation;
    using Network.Web.Helpers;

    public class ArticleFormViewModel : FormViewModel<Article, Guid>
    {
        public  IList<StaticContentCategory> Categories { get; set; }
        public IList<ArticleType> ArticleTypes { get; set; }

        public HttpPostedFileBase Image { get; set; }

        /// <summary>
        /// Obtiene o establece el listado de estados posibles en el alta de una noticia
        /// </summary>
        public SelectList InitialStates { get; set; }

        public string[] Cultures { get; set; }

        public string CategoryNames
        {
            get
            {
                return Categories.ConcatCollectionNames(-1);
            }
        }

        public SelectList States { get; set; }

        public IList<SiteView> SiteViews { get; set; }
        public SiteView SiteView { get; set; }
        public string SiteViewUrl { get; set; }
        /// <summary>
        /// Indica si se está previsulaizando la página web, para abrir una nueva ventana
        /// </summary>
        public bool Preview { get; set; }

        /// <summary>
        /// Indica si ha cambiado el padre de la noticia para reconstruir la cache del contenido
        /// </summary>
        public bool HasChangeParent { get; set; }

        public override bool IsNew()
        {
            return (this.Id == Guid.Empty && (this.Code == Guid.Empty.ToString() || string.IsNullOrEmpty(this.Code)));
        }

        public override void UpdateItem(Article item)
        {
            item.Summary = Item.Summary;
            item.Title = Item.Title;
            item.Body = Item.Body;
            item.ExpirationDate = Item.ExpirationDate;
            item.PublishDate = Item.PublishDate;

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

            item.EntityType = Item.EntityType;
            item.Code = Item.Code.ConvertToAlias();
            if (item.Category != this.Item.Category)
            {
                this.HasChangeParent = true;
            }
            item.Parent = Item.Parent;
            item.EntityType = Item.EntityType;
            item.Category = Item.Category;
            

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

            if (this.Item.ExpirationDate < this.Item.PublishDate)
            {
                controller.ModelState.AddModelError("expirationDate", "La fecha de caducidad debe ser posterior a la fecha de publicación");
            }

            // Comprobación de la extensión y tamaño de la foto
            if (this.Image != null)
            {
                
                if (!Common.Validation.ValidationHelpers.IsSupportedExtension(this.Image.FileName, GlobalSettings.Current.SupportedImageExtensions))
                {
                    controller.ModelState.AddModelError("image", controller.S("NoSupportedImage"));
                }
                else
                {
                    if (Image.ContentLength > 307200) // Máx. 300 kb
                    {
                        controller.ModelState.AddModelError("image", controller.S("ImageSizeExceeded"));
                    }
                }
            }
        }

        public override RouteValueDictionary GetFormRouteValues()
        {
            return new RouteValueDictionary { { "Id", this.Item.Code }, { "SelectedTab", SelectedTab }, { "Preview", this.Preview }, { "siteView", this.SiteView.Id } };
        }
    }
}
