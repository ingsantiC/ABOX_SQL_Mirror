using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Adapting.Core.Contents;
using Lucene.Net.Documents;
using NHibernate.Search.Bridge;

namespace Adapting.Core.Tests.Search.Lucene
{
    public class AclCacheBridge : IFieldBridge
    {
        public void Set(string name, object value, global::Lucene.Net.Documents.Document document, Field.Store store, Field.Index index, float? boost)
        {
            var acl = value as IEnumerable<AclCacheEntry>;

            if(acl != null)
            {
                var viewRoles = acl.Where(x => x.ViewPermission).Select(x => x.Role);

                foreach (var role in viewRoles)
                {
                    var parentField = new Field("ViewRoles", role.Id.ToString(), Field.Store.NO,
                                                    Field.Index.NO_NORMS);
                    document.Add(parentField);
                }

            }

        }
    }
}
