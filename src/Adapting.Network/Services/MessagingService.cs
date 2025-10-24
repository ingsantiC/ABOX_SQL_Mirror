namespace Adapting.Network.Services
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.Composition;
    using System.Text;
    using Adapting.Core.Application;
    using Adapting.Core.Contents;
    using Common.Data;
    using Common.Messaging;
    using Common.Providers;
    using Domain.Messaging;
    using Microsoft.Practices.ServiceLocation;

    [Export(typeof(IMessagingService))]
    public class MessagingService : IMessagingService
    {
        private readonly IRepository<MessageLogEntry> messageLogRepository;

        private readonly IRepository<MessageLog> MessageLogRepository;

        public void SaveMessage(MessageLog item)
        {
            MessageLogRepository.SaveOrUpdate(item);
        }

        public MessagingTransportProvider Provider { get; set; }




        // TODO :: Cuando MEF se integre con castle... quitar
        public MessagingService()
            : this(ServiceLocator.Current.GetInstance<IRepository<MessageLogEntry>>())
        {
        }

        public MessagingService(IRepository<MessageLogEntry> messageLogRepository)
        {
            this.messageLogRepository = messageLogRepository;
        }

        public void Initialize()
        {

        }

        public bool Send(ISingleAddress sender, ISingleAddress recipient, IMessageData messageData)
        {
            var result = this.SendWithTransport(Provider.DefaultTransport, sender, recipient, messageData);

            return result.IsSuccess;
        }

        public bool Send(ISingleAddress sender, IMultipleAddress recipients, IMessageData messageData)
        {
            var result = true;

            foreach (var address in recipients.Addresses)
            {
                var tSendresult = this.SendWithTransport(Provider.DefaultTransport, sender, address, messageData, recipients.Contents.ToString(), recipients.Contents);

                if (!tSendresult.IsSuccess)
                {
                    result = false;
                }
            }




            return result;
        }

        public TransportSendResult Send(ISingleAddress sender, IMultipleAddress recipients, IMessageData messageData, out bool success)
        {
            return Send(sender, recipients, messageData, out success, string.Empty);
        }
        public TransportSendResult Send(ISingleAddress sender, IMultipleAddress recipients, IMessageData messageData, out bool success, string fileCode)
        {
            var finalResult = new TransportSendResult(Provider.DefaultTransport.Name);

            finalResult.IsSuccess = true;

            var sbError = new StringBuilder();

            var isSuccess = true;
            
            List<string> mailsTo = new List<string>();
            Dictionary<string, List<string>> Emails=new Dictionary<string,List<string>>();

            foreach (var address in recipients.Addresses)
            {
                mailsTo.Add(address.Address);   
            }
            var mailRecipient = new MailAddress(string.Empty, mailsTo[0]);
            Emails.Add("TO",mailsTo);
            var result = this.SendWithTransport(Provider.DefaultTransport, sender, mailRecipient, messageData, fileCode, recipients.Contents, Emails);

            if (!result.IsSuccess)
            {
                sbError.AppendFormat("{0} para {1}, ", result.Error, result.Recipient);

                isSuccess = false;
            }
            if (!isSuccess)
            {
                finalResult.IsSuccess = false;
                finalResult.Error = sbError.ToString();
            }

            success = isSuccess;
            return finalResult;
        }

        public TransportSendResult Send(ISingleAddress sender, ISingleAddress recipient, IMessageData messageData, out bool success)
        {
            var result = this.SendWithTransport(Provider.DefaultTransport, sender, recipient, messageData);

            success = result.IsSuccess;

            return result;
        }
        public TransportSendResult Send(ISingleAddress sender, ISingleAddress recipient, IMessageData messageData, IDictionary<string, List<string>> Emails, IEnumerable<Guid> contents, out bool success)
        {
            var result = this.SendWithTransport(Provider.DefaultTransport, sender, recipient, messageData, Emails,contents);

            success = result.IsSuccess;

            return result;
        }
        public TransportSendResult SendMailOut(ISingleAddress sender, ISingleAddress recipient, IMessageData messageData, IDictionary<string, List<string>> Emails, IEnumerable<Guid> contents, out bool success)
        {
            var result = this.SendWithTransportMailOut(Provider.DefaultTransport, sender, recipient, messageData, string.Empty, contents, Emails);

            success = result.IsSuccess;

            return result;
        }
        /// <summary>
        /// Recarga la configuración del servicio de mensajeria.
        /// </summary>
        public void ResetConfiguration()
        {

            var defaultTransport = Provider.DefaultTransport;

            if (defaultTransport != null)
            {
                defaultTransport.ResetConfiguration();
            }
        }

        private TransportSendResult SendWithTransport(IMessageTransport transport, ISingleAddress sender, ISingleAddress recipient, IMessageData messageData)
        {
            return SendWithTransport(transport, sender, recipient, messageData,string.Empty);
        }
        private TransportSendResult SendWithTransport(IMessageTransport transport, ISingleAddress sender, ISingleAddress recipient, IMessageData messageData, IDictionary<string, List<string>> Emails, IEnumerable<Guid> contents)
        {
            return SendWithTransport(transport, sender, recipient, messageData,string.Empty,contents,Emails);
        }
        private TransportSendResult SendWithTransport(IMessageTransport transport, ISingleAddress sender, ISingleAddress recipient, IMessageData messageData, string fileCode, IEnumerable<System.Guid> idContent = null, IDictionary<string, List<string>> Emails=null)
        {
            var result = transport.Send(sender, recipient, messageData, fileCode,Emails);
            MessageLogEntry log = null;
            //TODO: Buscar content
            if (idContent != null)
            {
                foreach (var content in idContent)
                {
                    log = new MessageLogEntry(sender, recipient, messageData, result, content);
                    if (log != null)
                    {
                        messageLogRepository.SaveOrUpdate(log);
                    }
                }
            }
            else
            {
                log = new MessageLogEntry(sender, recipient, messageData, result);
                if (log != null)
                {
                    messageLogRepository.SaveOrUpdate(log);
                }
            }
            return result;
        }
        private TransportSendResult SendWithTransportMailOut(IMessageTransport transport, ISingleAddress sender, ISingleAddress recipient, IMessageData messageData, string fileCode, IEnumerable<System.Guid> idContent = null, IDictionary<string, List<string>> Emails = null)
        {
            var result = transport.SendMailOut(sender, recipient, messageData, fileCode, Emails, true);
            MessageLogEntry log = null;
            //TODO: Buscar content
            if (idContent != null)
            {
                foreach (var content in idContent)
                {
                    log = new MessageLogEntry(sender, recipient, messageData, result, content);
                    if (log != null)
                    {
                        messageLogRepository.SaveOrUpdate(log);
                    }
                }
            }
            else
            {
                log = new MessageLogEntry(sender, recipient, messageData, result);
                if (log != null)
                {
                    messageLogRepository.SaveOrUpdate(log);
                }
            }
            return result;
        }
        private TransportSendResult SendWithTransport(IMessageTransport transport, ISingleAddress sender, ISingleAddress recipient, IMessageData messageData, string fileCode)
        {
            var result = transport.Send(sender, recipient, messageData, fileCode);
            //TODO: Buscar content
            MessageLogEntry log = new MessageLogEntry(sender, recipient, messageData, result);
            if (log != null) messageLogRepository.SaveOrUpdate(log);

            return result;
        }
        public string SaveMessagingService(ISingleAddress sender,string recipient,IMessageData messageData,TransportSendResult result, Guid idContent )
        {
            MessageLogEntry log = null;
            //TODO: Buscar content
            try
            {
                log = new MessageLogEntry(sender, recipient, messageData, result,idContent);
                if (log != null)
                {
                    messageLogRepository.SaveOrUpdate(log);
                }
            }
            catch (Exception e)
            {
                return e.Message;
            }
            return "OK ";
        }
        public string SaveMessagingService(ISingleAddress sender, string recipient, IMessageData messageData, TransportSendResult result)
        {
            MessageLogEntry log = null;
            //TODO: Buscar content
            try
            {
                log = new MessageLogEntry(sender, recipient, messageData, result);
                if (log != null)
                {
                    messageLogRepository.SaveOrUpdate(log);
                }
            }
            catch (Exception e)
            {
                return e.Message;
            }
            return "OK ";
        }
    }
}
