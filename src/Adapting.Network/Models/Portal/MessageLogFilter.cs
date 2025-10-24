namespace Adapting.Network.Web.Models.Portal
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Common.Interfaces;
    using Adapting.Core.Application;
    using NHibernate;
    using Adapting.Common.Culture;
    using Adapting.Common.Util;
    using Adapting.Core.Web.Models;

    public class MessageLogFilter : INhViewFilter<MessageLog>
    {
        public bool IsActive
        {
            get
            {
                return !(string.IsNullOrEmpty(Sender) &&
                         this.StartDate == null &&
                         this.EndDate == null &&
                         string.IsNullOrEmpty(Recipient) &&
                         string.IsNullOrEmpty(Subject) &&
                         string.IsNullOrEmpty(Transport) &&
                         string.IsNullOrEmpty(Status));
            }
        }

        public bool ShowFullFilter
        {
            get
            {
                return !(this.Recipient == string.Empty);
            }
        }

        /// <summary>
        /// Obtiene o establece el filtro para el listado de noticias
        /// </summary>
        public string Sender { get; set; }
        public string Status { get; set; }
        public string Subject { get; set; }
        public string Transport { get; set; }
        public string Recipient { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public int PageSize { get; set; }
        public void Validate()
        {
        }

        public IEnumerable<MessageLog> Apply(IEnumerable<MessageLog> collection)
        {
            var queryableCollection = collection.AsQueryable();

            if (!string.IsNullOrEmpty(this.Sender))
            {
                queryableCollection = queryableCollection.Where(x => x.Sender.Contains(this.Sender));
            }

            if (!string.IsNullOrEmpty(this.Subject))
            {
                queryableCollection = queryableCollection.Where(x => x.Subject.Contains(this.Subject));
            }
            if (!string.IsNullOrEmpty(this.Transport))
            {
                queryableCollection = queryableCollection.Where(x => x.Transport.Contains(this.Transport));
            }
            if (!string.IsNullOrEmpty(this.Status))
            {
                queryableCollection = queryableCollection.Where(x => x.Status.Contains(this.Status));
            }

            if (!string.IsNullOrEmpty(this.Recipient))
            {
                queryableCollection = queryableCollection.Where(x => x.Recipient.Contains(this.Recipient));
            }

            if (StartDate.HasValue)
            {
                queryableCollection = queryableCollection.Where(a => a.SentDate > StartDate.Value.ToUniversalTime());
            }

            if (EndDate.HasValue)
            {
                queryableCollection = queryableCollection.Where(a => a.SentDate < EndDate.Value.ToUniversalTime());
            }


            return queryableCollection;
        }

        public IQueryOver<MessageLog, MessageLog> Apply(IQueryOver<MessageLog, MessageLog> collection)
        {
            if (StartDate.HasValue)
            {
                collection = collection.Where(a => a.SentDate >= StartDate.Value.ToUniversalTime());
            }

            if (EndDate.HasValue)
            {
                collection = collection.Where(a => a.SentDate <= EndDate.Value.ToUniversalTime());
            }

            if (!string.IsNullOrEmpty(Status))
            {
                collection = collection.Where(x => x.Status == Status);

            }

            if (!string.IsNullOrEmpty(Sender))
            {
                var collectionClone = collection.Clone();

                var collectionSummary = collectionClone.Select(x => x.Sender,
                        x => x.Id).List<object[]>()
                    .Select(properties => new
                    {
                        SenderSingleString = (String)properties[0],
                        Id = (Guid)properties[1]
                    });

                var collectionSummaryFiltered = collectionSummary.Where(x => x.SenderSingleString != null && x.SenderSingleString.RemoveAccentsAndLowercase().Contains(Sender.RemoveAccentsAndLowercase())).Select(x => x.Id);

                //Se genera excepcion cuando el numero de elementos del filtro superan los 2000.
                if (collectionSummaryFiltered.Count() < 2000)
                {
                    collection = collection.WhereRestrictionOn(x => x.Id).IsIn(collectionSummaryFiltered.ToArray());
                }
                else
                {
                    throw new Exception("Messages, ImpreciseFilter");
                }

            }

            if (!string.IsNullOrEmpty(Subject))
            {
                var collectionClone = collection.Clone();

                var collectionSummary = collectionClone.Select(x => x.Subject,
                        x => x.Id).List<object[]>()
                    .Select(properties => new
                    {
                        SubjectSingleString = (String)properties[0],
                        Id = (Guid)properties[1]
                    });

                var collectionSummaryFiltered = collectionSummary.Where(x => x.SubjectSingleString != null && x.SubjectSingleString.RemoveAccentsAndLowercase().Contains(Subject.RemoveAccentsAndLowercase())).Select(x => x.Id);

                //Se genera excepcion cuando el numero de elementos del filtro superan los 2000.
                if (collectionSummaryFiltered.Count() < 2000)
                {
                    collection = collection.WhereRestrictionOn(x => x.Id).IsIn(collectionSummaryFiltered.ToArray());
                }
                else
                {
                    throw new Exception("Messages, ImpreciseFilter");
                }

            }

            if (!string.IsNullOrEmpty(Transport))
            {
                var collectionClone = collection.Clone();

                var collectionSummary = collectionClone.Select(x => x.Transport,
                        x => x.Id).List<object[]>()
                    .Select(properties => new
                    {
                        TransportSingleString = (String)properties[0],
                        Id = (Guid)properties[1]
                    });

                var collectionSummaryFiltered = collectionSummary.Where(x => x.TransportSingleString != null && x.TransportSingleString.RemoveAccentsAndLowercase().Contains(Transport.RemoveAccentsAndLowercase())).Select(x => x.Id);

                //Se genera excepcion cuando el numero de elementos del filtro superan los 2000.
                if (collectionSummaryFiltered.Count() < 2000)
                {
                    collection = collection.WhereRestrictionOn(x => x.Id).IsIn(collectionSummaryFiltered.ToArray());
                }
                else
                {
                    throw new Exception("Messages, ImpreciseFilter");
                }

            }

            if (!string.IsNullOrEmpty(Recipient))
            {
                var collectionClone = collection.Clone();

                var collectionSummary = collectionClone.Select(x => x.Recipient,
                        x => x.Id).List<object[]>()
                    .Select(properties => new
                    {
                        RecipientSingleString = (String)properties[0],
                        Id = (Guid)properties[1]
                    });

                var collectionSummaryFiltered = collectionSummary.Where(x => x.RecipientSingleString != null && x.RecipientSingleString.RemoveAccentsAndLowercase().Contains(Recipient.RemoveAccentsAndLowercase())).Select(x => x.Id);

                //Se genera excepcion cuando el numero de elementos del filtro superan los 2000.
                if (collectionSummaryFiltered.Count() < 2000)
                {
                    collection = collection.WhereRestrictionOn(x => x.Id).IsIn(collectionSummaryFiltered.ToArray());
                }
                else
                {
                    throw new Exception("Messages, ImpreciseFilter");
                }

            }

            return collection;
        }
    }
}
