namespace Adapting.Archivo.Models
{
    using System;
    using System.Collections.Generic;
    using System.Web.Mvc;
    using Adapting.Archivo.Domain;
    using Adapting.Common.Messaging;
    using Adapting.Common.Validation;
    using Adapting.Core.Contents;
    using Adapting.Core.Membership;
    using Adapting.Core.Web.Extensions;
    using Adapting.Core.Web.Models;
    using Adapting.Network.Domain.Messaging;

    public class ServiceNotifyViewModel : FormViewModel<Service, Guid>
    {

        public IRepositoryService RepositoryService { get; set; }
        public NotificationType NotifyType { get; set; }
        public string FormAction { get; set; }
        /// <summary>
        /// Usuarios destinatarios de la notificación
        /// </summary>
        public IList<string> ExtraRecipients { get; set; }
        public IList<User> Recipients { get; set; }
        public IMessageData Message { get;  set; }
        public string CustomMessage { get;  set; }
        public string Subject { get; set; }
        public string SourcePath { get; set; }
        /// <summary>
        /// Obtendrá el código del servicio a notificar para notificaciones simples
        /// </summary>
        public string ServiceCode { get; set; }
        public string Url { get; set; }

        public IMultipleAddress RecipientsMails
        {
            get
            {
                if (Recipients != null)
                {
                    return new UserListAddress(Recipients, ExtraRecipients);
                }
                return null;
            }
        }

        public IList<Service> ServiceToNotify { get; set; }

        public override bool IsNew()
        {
            return false;
        }

        public override void UpdateItem(Service item)
        {
            
        }

        public override void Validate(Controller controller)
        {

            if (string.IsNullOrEmpty(Subject))
            {
                controller.ModelState.AddModelError("Subject", controller.Resource("Document, NoSubjectNotify"));
            }

            if (ExtraRecipients != null)
            {
                foreach (var recipient in ExtraRecipients)
                {
                    if (!ValidationHelpers.IsEmail(recipient.TrimEnd('\r')))
                    {
                        controller.ModelState.AddModelError("extraRecipients", string.Format("{0} no es una dirección de correo válida",recipient));
                        break;
                    }
                }
            }

            if (this.Recipients != null && (this.Recipients.Count <= 0 && ExtraRecipients.Count <= 0))
            {
                controller.ModelState.AddModelError("Recipients", controller.Resource("Document, NoRecipientsSelected"));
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
}
