namespace Adapting.Document.Models
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web.Mvc;
    using System.Web.Routing;
    using Common.Messaging;
    using Common.Validation;
    using Core.Contents;
    using Core.Membership;
    using Core.Web.Extensions;
    using Core.Web.Models;
    using Domain;
    using Network.Domain.Messaging;

    public class DocumentNotifyFormViewModel : FormViewModel<Document, Guid>, IMailNotification
    {
        public IRepositoryService RepositoryService { get; set; }
        public NotificationType NotifyType { get; set; }
        public string FormAction { get; set; }

        /// <summary>
        /// Usuarios destinatarios de la notificación
        /// </summary>
        public IList<User> Recipients { get; set; }


        /// <summary>
        /// Grupos de usuarios destinatarios de la notificación
        /// </summary>
        public IList<UserGroup> UserGroupRecipients { get; set; }

        /// <summary>
        /// Obtiene o establece otras direcciones de correo electrónico
        /// </summary>
        public IList<string> ExtraRecipients { get; set; }
        public string CustomMessage { get; set; }
        public string Subject { get; set; }
        public string Url { get; set; }

        public string SourcePath { get; set; }

        /// <summary>
        /// Obtendrá el código del documento a notificar para notificaciones simples
        /// </summary>
        public string DocumentCode { get; set; }
        public string DocumentVersion { get; set; }

        /// <summary>
        /// Obtiene o establece el conjunto de documentos para notificaciones múltiples
        /// </summary>
        public IList<Document> DocumentsToNotify { get; set; }

        /// <summary>
        /// En caso de envío de documentos, indica si se incluirán los anexos secundarios en el envío
        /// </summary>
        public bool IncludeAnnexes { get; set; }

        public IMultipleAddress RecipientsMails
        {
            get
            {
                if (this.Recipients != null)
                {
                    return new UserListAddress(this.Recipients, ExtraRecipients);
                }

                return null;
            }
        }

        public IMessageData Message { get; set; }

        public override bool IsNew()
        {
            return false;
        }

        public override void UpdateItem(Document item)
        {

        }

        public override RouteValueDictionary GetFormRouteValues()
        {
            var route = new RouteValueDictionary {{"Id", this.Item.Code}, {"selectedTab", this.SelectedTab}};

            if (!this.Item.IsActiveVersion)
            {
                route.Add("version", this.Item.VersionLabel);
            }
            
            return route;

        }

        public override void Validate(Controller controller)
        {
            if (!this.DocumentsToNotify.Any())
            {
                controller.ModelState.AddModelError("Document", controller.Resource("Document, NoDocumentSelected"));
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

            if ((this.Recipients != null && (this.Recipients.Count <= 0 && this.ExtraRecipients != null && this.ExtraRecipients.Count <= 0)) && (this.UserGroupRecipients != null && !this.UserGroupRecipients.Any()))
            {
                controller.ModelState.AddModelError("Recipients", controller.Resource("Document, NoRecipientsSelected"));
            }

            if (this.NotifyType == NotificationType.SendByMail)
            {
                // Validamos que el tamaño de los ficheros a enviar no supere los 10 mb
                long totalSize = 0;

                foreach (var document in this.DocumentsToNotify.Where(x => !x.IsDraft && !x.IsLocked))
                {
                    totalSize += document.MainFile.Size;
                
                    if (this.IncludeAnnexes)
                    {
                        foreach (var file in document.Files)
                        {
                            totalSize += file.Size;
                        }
                    }
                }

                if (totalSize > 10485760) // 10 Mb
                {
                    controller.ModelState.AddModelError("Document", controller.Resource("Document, TotalSizeExceeded"));
                }
                else
                {
                    // Validamos que haya algún documento a enviar que no sea borrador ni esté bloqueado
                    if (!this.DocumentsToNotify.Any(x => !x.IsDraft && !x.IsLocked))
                    {
                        controller.ModelState.AddModelError("Document", controller.Resource("Document, NoDocumentsToSend"));    
                    }
                }
            }
        }
    }

    /// <summary>
    /// Tipos de notificación existente
    /// </summary>
    public enum NotificationType
    {
        /// <summary>
        /// Forma de envío con un link al contenido
        /// </summary>
        Notify,

        /// <summary>
        /// Envía el contenido como anexo
        /// </summary>
        SendByMail
    }
}
