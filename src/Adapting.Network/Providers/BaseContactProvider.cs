using System.ComponentModel.Composition;
using System.Linq;
using Adapting.Common.Attributes;

namespace Adapting.Network.Providers
{
    using System;
    using System.Collections.Generic;
    using Adapting.Common.Interfaces;
    using Core.Membership; 

    [Provider]
    public class BaseContactProvider : IProvider
    {
        [ImportMany]
        public IEnumerable<Lazy<BaseContact, IBaseContactMetadata>> Contacts { get; set; }


        [ImportMany]
        public IEnumerable<Lazy<BaseContact>> clases { get; set; }


        [ImportMany]
        public IEnumerable<Lazy<IBaseContactService>> BaseContactServices { get; set; }       
        
        public Type GetContactType(string contactType)
        {
            var baseContact = (from f in Contacts where f.Metadata.Type == contactType select f.Value).FirstOrDefault();

            if (baseContact != null)
            {
                return baseContact.GetType();
            }

            return null;            
        }

        public IEnumerable<IBaseContactService> GetServices()
        {
            var baseContact = from f in BaseContactServices where f.Value != null select f.Value;

            return baseContact;
        }

        public IEnumerable<string> FindAllContactTypes()
        {
            var fieldTypes = new List<string>();

            foreach (var contact in Contacts)
            {
                fieldTypes.Add(contact.Metadata.Type);
            }

            return fieldTypes;
        }

        public BaseContact BaseContact { get; set; }
    }
}