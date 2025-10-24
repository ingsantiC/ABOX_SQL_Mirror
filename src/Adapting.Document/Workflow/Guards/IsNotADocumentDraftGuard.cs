using System.Linq;
using Adapting.Core.Metadata;

namespace Adapting.Document.Workflow.Guards
{
    using System.Collections.Generic;
    using System.ComponentModel.Composition;
    using Core.Workflow;
    using Core.Workflow.Guards;

    [Export(typeof(IWorkflowGuard))]
    public class IsNotADocumentDraftGuard : IWorkflowGuard
    {
        private const string negation = "negation";
        private const string MessageToShow = "messageToShow";

        public WorkflowResult Execute(WorkflowContextBase context, IList<WorkflowGuardParam> methodParams)
        {
            if (context == null)
            {
                return new WorkflowResult(false, "El contexto al ejecutar \"IsNotADocumentDraftGuard\" no puede ser nulo.");
            }

            if (context.Content == null)
            {
                return new WorkflowResult(false, "El contenido no puede ser nulo.");
            }

            var document = context.Content as Domain.Document;

            if (document == null)
            {
                return new WorkflowResult(false, "El contenido no puede convertir a un documento.");
            }


            return Negation(!document.IsDraft, methodParams, negation, "El documento no puede cambiar de estado porque debe ser un borrador",
                            "El documento no puede cambiar de estado hasta que deje de ser un borrador");
        }

        /// <summary>
        /// Valida que la guarda esta bien definida en el xml
        /// </summary>
        public WorkflowResult Validate(WorkflowGuard workflowGuard)
        {
            return new WorkflowResult(true);
        }

        public WorkflowResult Negation(bool result, IList<WorkflowGuardParam> guardParams, string negationParam, string msgErrorNegation, string msgError)
        {
            var parameters = from guardParam in guardParams
                             where guardParam.Name.ToLower() == negationParam.ToLower()
                             select guardParam;
            var workflowGuardParams = parameters as WorkflowGuardParam[] ?? parameters.ToArray();
            if (workflowGuardParams.Any() && workflowGuardParams.First().Value.ToLower() == "true")

                if (!result)
                    return new WorkflowResult(true);
                else
                {
                    var mes = msgErrorNegation;

                    WorkflowGuardParam mts = guardParams.FirstOrDefault(x => x.Name.ToLower() == MessageToShow.ToLower());

                    if (mts != null)
                    {
                        mes = "<strong>" + mts.Value + "</strong> (" + mes + ").";
                    }

                    return new WorkflowResult(false, mes);
                }
            else
                if (result)
                    return new WorkflowResult(true);
                else
                {
                    var mes = msgError;

                    WorkflowGuardParam mts = guardParams.FirstOrDefault(x => x.Name.ToLower() == MessageToShow.ToLower());

                    if (mts != null)
                    {
                        mes = "<strong>" + mts.Value + "</strong> (" + mes + ").";
                    }

                    return new WorkflowResult(false, mes);
                }
        }

        public string GetDescription()
        {
            return "Comprueba que el documento no sea un borrardor";
        }

        public string GetDisplayName()
        {
            return "Comprobar borrador";
        }

        public IList<WorkflowArgumentInfo> GetArgumentsInfo()
        {
            var arguments = new List<WorkflowArgumentInfo>
                                {
                                    new WorkflowArgumentInfo("negation", "Negación",
                                                             "Colocar en true si se desea negar la guarda", 0, 1,
                                                             FieldType.Boolean, false),
                                    new WorkflowArgumentInfo(MessageToShow, "Mensaje para mostrar",
                                                             "Mensaje para mostrar", 0, 1, FieldType.String, false)
                                };
            return arguments;
        }
    }
}
