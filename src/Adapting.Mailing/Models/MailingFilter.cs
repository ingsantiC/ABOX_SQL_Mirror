namespace Adapting.Mailing.Models
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Common.Interfaces;
    using Adapting.Mailing.Domain;
    using Common.Util;

    public class MailingFilter : IViewFilter<Mailing>
    {
        public DateTime? InitSendDate { get; set; }
        public DateTime? EndSendDate { get; set; }
        public string FilterString { get; set; }
        public bool? IsSended { get; set; }
        public IDictionary<int , string> SendOptions { get; set; }
        public DateTime? InitDate { get; set; }
        public DateTime? EndDate { get; set; }
        public int SendedValue { get; set; }

        public int PageSize { get; set; }

        public void Validate()
        {

        }

        public IEnumerable<Mailing> Apply(IEnumerable<Mailing> collection)
        {
            if (!string.IsNullOrEmpty(this.FilterString))
            {
                var filterString = this.FilterString.RemoveAccentsAndLowercase();

                collection = from m in collection
                             where
                                 m.Code.RemoveAccentsAndLowercase().Contains(filterString) ||
                                     m.Name.RemoveAccentsAndLowercase().Contains(filterString) ||
                                     m.Body.RemoveAccentsAndLowercase().Contains(filterString)

                             select m;
            }

            if (this.InitDate.HasValue && this.EndDate.HasValue)
            {
                collection = from m in collection
                             where m.DateCreated >= this.InitDate.Value && m.DateCreated <= this.EndDate.Value
                             select m;
            }

            if (this.InitSendDate.HasValue && this.EndSendDate.HasValue)
            {
                collection = from m in collection
                             where
                                 m.SendDate != null && m.SendDate >= this.InitSendDate.Value &&
                                 m.SendDate <= this.EndSendDate.Value
                             select m;
            }

            if (this.IsSended.HasValue)
            {
                collection = from m in collection where m.IsSended == this.IsSended select m;
            }

            return collection;
        }

        public bool IsActive
        {
            get {
                return this.IsSended.HasValue || (this.InitDate.HasValue && this.EndDate.HasValue) ||
                       (this.InitSendDate.HasValue || this.EndSendDate.HasValue) ||
                       !string.IsNullOrEmpty(this.FilterString);
                }
        }
    }
}
