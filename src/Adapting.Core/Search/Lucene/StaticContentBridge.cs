using System;
using System.Collections.Generic;
using Adapting.Core.Contents;
using Lucene.Net.Documents;
using NHibernate.Search.Bridge;

namespace Adapting.Core.Search.Lucene
{
    public class StaticContentBridge : IFieldBridge
    {
        public void Set(string name, object value, global::Lucene.Net.Documents.Document document, Field.Store store, Field.Index index, float? boost)
        {
            Field field = null;
            var content = value as StaticContent;

            if (content != null)
            {
                field = new Field(name, content.Id.ToString(), store, index);

                if (content.Parent != null)
                {
                    var parent = content.Parent;
                    do
                    {
                        var parentField = new Field("Parents", parent.Id.ToString(), Field.Store.NO,
                                                    Field.Index.NO_NORMS);

                        document.Add(parentField);

                        parent = parent.Parent;

                    } while (parent != null);
                }
            }

            if (field != null)
            {
                if (boost.HasValue)
                {
                    field.SetBoost(boost.Value);
                }

                document.Add(field);
            }
        }
    }
}
