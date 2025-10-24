namespace Adapting.Document.Models
{
    using System.Collections.Generic;
    using System.Web.Mvc;
    using System.Web.Routing;
    using Adapting.Common.Messaging;
    using Adapting.Common.Validation;
    using Adapting.Core.Contents;
    using Adapting.Core.Membership;
    using Adapting.Core.Web.Extensions;
    using Adapting.Core.Web.Models;
    using Adapting.Document.Domain;
    using System;
    using Adapting.Network.Domain.Messaging;

    using NHibernate.Util;

    public class CaseFolderNotifyFormViewModel : FormViewModel<CaseFolder, Guid>, IMailNotification
    {
        public IRepositoryService RepositoryService { get; set; }
        public NotificationType NotifyType { get; set; }
        public string FormAction { get; set; }

        /// <summary>
        /// Obtendrá el código del expediente a notificar para notificaciones simples
        /// </summary>
        public string CaseFolderCode { get; set; }

        /// <summary>
        /// Usuarios destinatarios de la notificación
        /// </summary>
        public IList<User> Recipients { get; set; }

        /// <summary>
        /// Obtiene o establece otras direcciones de correo electrónico
        /// </summary>
        public IList<string> ExtraRecipients { get; set; }
        public string CustomMessage { get; set; }
        public string Subject { get; set; }
        public string Url { get; set; }

        /// <summary>
        /// Obtiene o establece el conjunto de expedientes para notificaciones múltiples
        /// </summary>
        public IList<CaseFolder> CaseFoldersToNotify { get; set; }
        public string CaseFolderIdsToNotify { get; set; }

        public IMultipleAddress RecipientsMails
        {
            get
            {
                if (this.Recipients != null)
                {
                    var contentsList = new List<StaticContent>();
                    foreach (var cfToNotify in this.CaseFoldersToNotify)
                    {
                        contentsList.Add(cfToNotify);
                    }
                    
                    return new UserListAddress(this.Recipients, ExtraRecipients, contentsList);
                }

                return null;
            }
        }

        public IMessageData Message { get; set; }

        public override bool IsNew()
        {
            return false;
        }

        public override void UpdateItem(CaseFolder item)
        {

        }

        public override RouteValueDictionary GetFormRouteValues()
        {
            var route = new RouteValueDictionary {{"Id", this.Item.Code}, {"selectedTab", this.SelectedTab}};

            return route;
        }

        public override void Validate(Controller controller)
        {
            if (!this.CaseFoldersToNotify.Any())
            {
                controller.ModelState.AddModelError("Document", controller.Resource("Document, NoCaseFolderSelected"));
            }

            if (string.IsNullOrEmpty(this.Subject))
            {
                controller.ModelState.AddModelError("Subject", controller.Resource("Document, NoSubjectNotify"));
            }

            if (ExtraRecipients != null)
            {
                foreach (var recipient in ExtraRecipients)
                {
                    if (!ValidationHelpers.IsEmail(recipient.TrimEnd('\r')))
                    {
                        controller.ModelState.AddModelError("extraRecipients",
                                                            string.Format("{0} no es una dirección de correo válida",
                                                                          recipient));
                        break;
                    }
                }
            }

            if (this.Recipients != null && (this.Recipients.Count <= 0 && this.ExtraRecipients.Count <= 0))
            {
                controller.ModelState.AddModelError("Recipients", controller.Resource("Document, NoRecipientsSelected"));
            }

        }
    }
}
