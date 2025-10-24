namespace Adapting.Network.Services.CodeGenerators.WorkflowsCodeGenerators
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Adapting.Common.Attributes;
    using Adapting.Common.Interfaces;
    using Adapting.Core.Workflow;
    using Adapting.Network.Services.CodeGenerators.Context;

    [CodeGenerator(typeof(Workflow), Name = "BasicCodeGenerator", Description = "w-XX (donde XX = número incremental)")]
    public class WorkflowCodeGenerator : ICodeGenerator
    {
        public string Generate(ICodeGenerationContext context)
        {
            return Generate(context, false);
        }

        public string Generate(ICodeGenerationContext context, bool commit)
        {
            var c = context as WorkflowCodeGenerationContext;

            if (c == null)
            {
                throw new ArgumentNullException(nameof(context));
            }

            var workflowService = c.WorkflowService;


            var lastCode = (from p in workflowService.FindAllWorkflows()
                            orderby p.Code descending
                            select p.Code).FirstOrDefault();

            int codeInt = 1;
            if (int.TryParse(lastCode, out codeInt))
            {
                codeInt += 1;
                while (workflowService.GetWorkflow(codeInt.ToString()) != null)
                {
                    codeInt += 1;
                }
                return codeInt.ToString("00");
            }

            // Si el código del último tipo insertado no es entero le primer entero disponible
            // También si es el primer tipo que se inserta 
            var code = 1;
            while (workflowService.GetWorkflow(codeInt.ToString()) != null)
            {
                code += 1;
            }

            return code.ToString("00");
        }

        public List<string> GenerateMultiple(int count, ICodeGenerationContext context, bool commit = true)
        {
            throw new NotImplementedException();
        }

        public Tuple<int, int> GetEvaluatorForMultiple(string Entity, string Class, string Mode, int Increment)
        {
            throw new NotImplementedException();
        }

        public bool IsEditable()
        {
            return true;
        }

        public bool SetEvaluatorMultiple(string Entity, string Class, string Mode, string Id, int Last, int New)
        {
            throw new NotImplementedException();
        }
    }
}
