using Adapting.Common.Interfaces;

namespace Adapting.Core.Metadata
{
    using Common.Util;
    using Lucene.Net.Documents;
    using NHibernate.Search.Bridge;

    //TODO:Mover a Core.Common

    public class EntityTypeBridge : IFieldBridge
    {
        public void Set(string name, object value, Document document, Lucene.Net.Documents.Field.Store store, Lucene.Net.Documents.Field.Index index, float? boost)
        {
            var entityType = value as EntityTypeBase;

            if (entityType != null)
            {
                //No se tienen que analizar el valor que se va a indexar ya que es un código y se necesita tal como está. #3190
                var field = new Lucene.Net.Documents.Field(name, entityType.Code.RemoveAccentsAndLowercase(), Lucene.Net.Documents.Field.Store.YES,
                                                       Lucene.Net.Documents.Field.Index.NOT_ANALYZED);
                
                document.Add(field);

                //Añadimos los tipos padres


                var compositeType = entityType;

                do
                {
                    var parentPropertyInfo = compositeType.GetType().GetProperty("Parent");

                    if (parentPropertyInfo!=null)
                    {
                        var parentValue = parentPropertyInfo.GetValue(compositeType, null) as EntityTypeBase;

                        if (parentValue!=null )
                        {
                            var parentField = new Lucene.Net.Documents.Field("ParentTypes", parentValue.Code.RemoveAccentsAndLowercase(),
                                                                             Lucene.Net.Documents.Field.Store.NO,
                                                                             Lucene.Net.Documents.Field.Index.NO_NORMS);

                            document.Add(parentField);

                            compositeType = parentValue;
                        }
                        else
                        {
                            compositeType = null;
                        }
                    }
                    else
                    {
                        compositeType = null;
                    }

                } while (compositeType!=null);

                // Si tiene workflow, indexamos también el id del workflow
                
                Workflow.Workflow workflow = null;                               
                
                if (entityType.Workflow != null)
                {
                    workflow = entityType.Workflow;
                }
                else
                {
                    // Comprobamos si hay algun workflow heredado               
                    do
                    {
                        // Obtenemos el tipo padre
                        var propInfo = entityType.GetType().GetProperty("Parent");

                        if (propInfo != null)
                        {
                            var parent = propInfo.GetValue(entityType, null);

                            var parentEntity = parent as EntityTypeBase;

                            if (parentEntity != null && parentEntity.Workflow != null)
                            {
                                workflow = parentEntity.Workflow;
                                break;
                            }

                            entityType = parentEntity;
                        }
                        else
                        {
                            entityType = null;
                        }

                    } while (entityType != null);
                }

                // Añadimos el índice
                if (workflow != null)
                {
                    var workflowField = new Lucene.Net.Documents.Field("workflowId", workflow.Id.ToString(), store, index);

                    document.Add(workflowField);
                }
            }
        }
    }
}
