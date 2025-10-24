using System;
using Adapting.Core.Events;

namespace Adapting.Core.Web.Models
{
    using System.Collections.Generic;
    using System.Globalization;
    using System.Linq;
    using System.Text;
    using System.Web;
    using System.Web.Mvc;
    using System.Web.Routing;
    using Common;
    using Common.Interfaces;
    using Core.Contents;
    using Core.Metadata;
    using Extensions;
    using Helpers;
    using Interfaces;
    using Microsoft.Practices.ServiceLocation;
    using Portal;

    public abstract class FormViewModel<T, TId> : BaseViewModel where T : PersistentObjectWithTypedId<TId>
    {
        public DateTime? LastUpdate { get; set; }

        public abstract bool IsNew();
        public abstract void UpdateItem(T item);

        public virtual T Item { get; set; }
        public virtual TId Id { get; set; }

        /// <summary>
        /// Indica si se viene del formulario de alta rápida
        /// </summary>
        public bool IsQuickNew { get; set; }

        /// <summary>
        /// Indica si se salta la validación los metadatos obligatorios o no.
        /// </summary>
        public bool NotValidateCompulsoryMetadatas { get; set; }

        /// <summary>
        /// Indica si en la ficha se va a mostrar filtrada la lista de documentos del visor por tipo documental .
        /// </summary>
        public string ShowMenuFilterType { get; set; }

        public bool CanEditContent { get; set; }

        /// <summary>
        /// Código de la entidad (cada vez más entidades se pueden obtener por código además de por id)
        /// </summary>
        public virtual string Code { get; set; }

        public virtual RouteValueDictionary GetFormRouteValues()
        {
            return new RouteValueDictionary { { "Id", Item.Id }, { "SelectedTab", SelectedTab } };
        }

        public virtual RouteValueDictionary GetListRouteValues()
        {
            return new RouteValueDictionary();
        }

        public virtual void Validate(Controller controller)
        {
            var ve = ServiceLocator.Current.GetInstance<IEntityValidator>();

            var results = ve.Validate(Item);

            if (!NotValidateCompulsoryMetadatas)
            {

                // Validación de Metadatos
                if (Item is StaticContent)
                {
                    var staticContentItem = Item as StaticContent;

                    var entityType =
                        staticContentItem.GetType()
                            .GetProperties()
                            .Where(x => x.PropertyType == typeof (EntityTypeBase))
                            .FirstOrDefault();
                    var type = entityType != null
                        ? entityType.GetValue(staticContentItem, null) as EntityTypeBase
                        : null;

                    CustomFieldHelper.ValidateCustomFields(staticContentItem, type, controller.ValueProvider,
                        controller.ModelState, System.Threading.Thread.CurrentPrincipal);
                }
                else
                {
                    // Validación de Metadatos en clases que no son StaticContent (User, Organization)
                    var contentItem = Item as IHasContent;

                    if (contentItem != null)
                    {
                        var entityType =
                            contentItem.GetType()
                                .GetProperties()
                                .Where(x => x.PropertyType.BaseType == typeof (EntityTypeBase))
                                .FirstOrDefault();
                        var type = entityType.GetValue(contentItem, null) as EntityTypeBase;
                        CustomFieldHelper.ValidateCustomFields(contentItem.Content, type, controller.ValueProvider,
                            controller.ModelState,
                            System.Threading.Thread.CurrentPrincipal);
                    }
                }
            }

            var e = new ValidateEventArgs(controller);
            OnValidateItem(Item, e);

            results.ToModelState(controller.ModelState);
        }

        public virtual void ValidateFriendlyUrl(Controller controller, T item)
        {
            var hasfriendlyUrlEntity = item as IHasFriendlyUrl;

            if (hasfriendlyUrlEntity != null)
            {
                var unsaveditem = this.Item as IHasFriendlyUrl;

                if (unsaveditem != null)
                {
                    var siteService = ServiceLocator.Current.GetInstance<ISiteService>();

                    bool isvalid;

                    var invalidLanguages = siteService.ValidateFriendlyUrls(hasfriendlyUrlEntity, unsaveditem.FriendlyUrl, out isvalid);

                    if (!isvalid)
                    {
                        var sbLanguages = new StringBuilder();


                        foreach (var language in invalidLanguages)
                        {
                            var cInfo = new CultureInfo(language);

                            sbLanguages.AppendFormat("{0}, ", cInfo.DisplayName);
                        }

                        controller.ModelState.AddModelError("friendlyurl", controller.Resource("Messages, InvalidfFriendlyUrls", sbLanguages));
                    }
                }



            }
        }

        #region Events

        /// <summary>
        /// Evento para añadir validaciones adicionales a medida a las entidades de abox
        /// <remarks></remarks>
        /// </summary>
        public static event EventHandler<ValidateEventArgs> ValidateItem;

        public void OnValidateItem(T item, ValidateEventArgs e)
        {
            if (ValidateItem != null)
            {
                ValidateItem(item, e);
            }
        }
        #endregion
    }
}