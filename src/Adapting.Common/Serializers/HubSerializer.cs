using System;
using Microsoft.AspNet.SignalR;
using Microsoft.AspNet.SignalR.Hubs;

namespace Adapting.Common.Serializers
{
    [HubName("hubSerializer")]
    public class HubSerializer : Hub
    {
        protected virtual string GetMessage()
        {
            return null;
        }

        protected virtual bool GetStatus()
        {
            return false;
        }

        public void ShowMessage(string message, bool last)
        {
            Clients.All.receiveNotification(message, last);
        }

        public void IsBusy()
        {
            Clients.All.changeImportStatus(GetStatus());
        }
    }

    public class HubImportSerializer
    {
        public void SendMessageWithMoreInfo(string message, int batchSize, int initialElement, int elementsSize, int elementIndex, bool isTest, SerializerFormatMessage formatMessage)
        {
            var batchNumber = 0;
            // Se valida si se le esta entregando lotes para validar si el mensaje es uno a uno o por lotes entregados Ticket #27961.
            if (batchSize == 1)
            {
                batchNumber = (batchSize != 0) ? (initialElement / batchSize) : 0;
            }
            else
            {
                batchNumber = (batchSize != 0) ? ((initialElement == batchSize) ? (initialElement / batchSize) : (initialElement / batchSize) + 1) : 0;
            }
            bool isLast = elementIndex == elementsSize;
            string htmlMessage = string.Empty;
            DateTime date = DateTime.Now.ToLocalTime();

            switch (formatMessage)
            {
                case SerializerFormatMessage.MessageByElement :
                    htmlMessage = string.Format("{0:s} - ({1}/{2}) {3}", date, elementIndex, elementsSize, message);
                    break;
                case SerializerFormatMessage.MessageByBatch:
                    htmlMessage = string.Format("{0:s} - Lote #{1}: {2}", date, batchNumber, message);
                    break;
            }
            this.SendMessage(htmlMessage, isLast, isTest);
        }

        public void SendMessage(string message, bool stop, bool isTest)
        {
            var context = GlobalHost.ConnectionManager.GetHubContext<HubSerializer>();
            string htmlMessage = "<p>" +  message + "</p>";
            context.Clients.All.receiveNotification(htmlMessage, stop, isTest);
        }
    }

    public enum SerializerFormatMessage
    {
        MessageByElement,
        MessageByBatch
    }
}
