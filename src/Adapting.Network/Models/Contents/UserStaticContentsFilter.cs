namespace Adapting.Network.Models.Contents
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Common.Interfaces;
    using Common.Util;
    using Core.Application;

    public class UserStaticContentsFilter : IViewFilter<StaticContentLog>
    {
        public string FilterString { get; set; }

        public int PageSize { get; set; }

        public string Code { get; set; }

        public DateTime? DateInit { get; set; }
        public DateTime? DateEnd { get; set; }

        public string Module { get; set; }
        public string Entity { get; set; }

        // Obtiene o establece los nombres de los módulos <código, traducción>
        public IDictionary<string, string> Modules { get; set; }

        public bool ShowFullFilter
        {
            get
            {
                return !(this.Module == string.Empty &&
                         this.Entity == string.Empty && DateInit==null && DateEnd==null);
            }
        }
        
        
        public void Validate()
        {
        }

        public IEnumerable<StaticContentLog> Apply(IEnumerable<StaticContentLog> collection)
        {
            if (!string.IsNullOrEmpty(FilterString))
            {
                collection =
                    collection.Where(x => x.StaticContent.Name.RemoveAccentsAndLowercase().Contains(FilterString.RemoveAccentsAndLowercase()));
            }

            if (!string.IsNullOrEmpty(Code))
            {
                collection =
                    collection.Where(x => x.StaticContent.Code.RemoveAccentsAndLowercase().Contains(Code.RemoveAccentsAndLowercase()));
            }

            if (DateInit != null)
            {
                collection = collection.Where(x => x.Date >= DateInit);
            }

            if (DateEnd != null)
            {
                collection = collection.Where(x => x.Date <= DateEnd);
            }

            if (!string.IsNullOrEmpty(Module))
            {
                collection = from c in collection
                             where c.Target.FullName.Contains(Module)
                             select c;
            }

            if (!string.IsNullOrEmpty(Entity))
            {
                collection = collection.Where(x => x.Target.Name == Entity);
            }

            return collection;
        }

        public bool IsActive
        {
            get { return (!string.IsNullOrEmpty(FilterString) || !string.IsNullOrEmpty(Code) || !string.IsNullOrEmpty(Module) || !string.IsNullOrEmpty(Entity) || DateInit != null || DateEnd != null); }
        }
    }
}
