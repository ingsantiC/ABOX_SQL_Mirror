namespace Adapting.Core.Workflow.Keywords
{
    using System.ComponentModel.Composition;    
    using Contents;
    using Interfaces;
    using Metadata;

    /// <summary>
    /// Obtiene el código del padre del contenido actual (Carpeta de un documento, Categoría de una noticia, etc)
    /// </summary>
    [Export(typeof(IWorkflowKeyword))]
    public class CurrentContentParentCodeKeyword : IWorkflowKeyword
    {
        public WorkflowKeyword GetValue(WorkflowContextBase context)
        {
            var result = new WorkflowKeyword(GetFieldType(), GetDisplayName(), GetDescription())
            {                
                Value = string.Empty
            };            

            if (context != null && context.Content != null)
            {
                var staticContent = context.Content as StaticContent;

                if (staticContent != null && staticContent.Parent != null)
                {
                    var staticContentParent = staticContent.Parent as StaticContent;

                    if (staticContentParent != null)
                    {
                        result.Value = staticContentParent.Code;
                    }
                }                
            }

            return result;
        }

        public string GetDescription()
        {
            return "Obtiene el código del padre del contenido actual";
        }

        public string GetDisplayName()
        {
            return "Código del padre del contenido actual";
        }

        public string GetFieldType()
        {
            return FieldType.String;
        }
    }
}
