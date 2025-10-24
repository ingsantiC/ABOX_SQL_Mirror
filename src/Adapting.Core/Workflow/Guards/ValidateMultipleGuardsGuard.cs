namespace Adapting.Core.Workflow.Guards
{
    using System;
    using System.Linq;
    using System.Collections.Generic;
    using System.ComponentModel.Composition;
    using System.Text;
    using Core.Workflow;    
    using Microsoft.Practices.ServiceLocation;

    [Export(typeof(IWorkflowGuard))]
    public class ValidateMultipleGuardsGuard : IWorkflowGuard
    {
        public WorkflowResult Execute(WorkflowContextBase context, IList<WorkflowGuardParam> guardParams)
        {
            try
            {
                IEnumerable<GuardGroup> groupGuardList = GetGuardGroupList(guardParams);
                List<WorkflowResult> globalResult = new List<WorkflowResult>();

                var groupAmount = groupGuardList.Count();
                for (int i = 0; i < groupAmount; i++)
                {
                    var guardGroup = groupGuardList.ElementAt(i);

                    List<string> guardNames = new List<string>();
                    List<WorkflowResult> guardResults = new List<WorkflowResult>();

                    // Ejecución de las guardas
                    ExecuteGuards(guardResults, guardNames, guardGroup.Guards, context);

                    string operador = guardGroup.Operator;

                    // Evaluación de guardas con operador and
                    if (!string.IsNullOrEmpty(operador) && operador.ToLower() == "and")
                    {
                        globalResult.Add(EvaluateAndGuards(groupAmount, i + 1, guardResults, guardNames, guardGroup.Guards));
                    }

                    // Evaluación de guardas con operador or
                    if (!string.IsNullOrEmpty(operador) && operador.ToLower() == "or")
                    {
                        globalResult.Add(EvaluateOrGuards(groupAmount, i + 1, guardResults, guardNames));
                    }
                }

                IEnumerable<WorkflowResult> workflowResults = globalResult.Where(x => !x.IsSuccess);

                if(workflowResults.Count() > 0)
                {
                    StringBuilder stringBuilder = new StringBuilder();
                    stringBuilder.Append("Error en la guarda \"ValidateMultipleGuard\": <br/><br/>");

                    foreach (var workflowResult in workflowResults)
                    {
                        stringBuilder.Append(string.Format("{0}<br/>", workflowResult.Message));
                    }

                    return new WorkflowResult(false, stringBuilder.ToString());
                }

                return new WorkflowResult(true);
            }
            catch(Exception ex)
            {
                return new WorkflowResult(false, string.Format("Error en \"ValidateMultipleGuards\": {0}", ex.Message));
            }
        }

        public WorkflowResult Validate(WorkflowGuard workflowGuard)
        {
            string errorMessage;

            if (workflowGuard.WorkflowGuardParams == null || workflowGuard.WorkflowGuardParams.Count == 0)
            {
                errorMessage = "La guarda \"ValidateMultipleGuards\" requiere parámetros.";

                return new WorkflowResult(false, errorMessage);
            }

            var wrongName = workflowGuard.WorkflowGuardParams.Any(x => x.Name.ToLower() != ValidateMetadataValueGuardArgs.LogicOperator.ToLower()
                                                                  && x.Name.ToLower() != ValidateMetadataValueGuardArgs.GuardType.ToLower()
                                                                  && x.Name.ToLower() != ValidateMetadataValueGuardArgs.ParamName.ToLower()
                                                                  && x.Name.ToLower() != ValidateMetadataValueGuardArgs.ParamValue.ToLower());

            if (wrongName)
            {
                errorMessage = "Uno o mas parámetros de la guarda \"ValidateMultipleGuards\" no son válidos.";

                return new WorkflowResult(false, errorMessage);
            }

            var noValue = workflowGuard.WorkflowGuardParams.Any(x => string.IsNullOrEmpty(x.Value));

            if (noValue)
            {
                errorMessage = "Uno o mas parámetros de la guarda \"ValidateMultipleGuards\" no tienen valor.";

                return new WorkflowResult(false, errorMessage);
            }

            var logicOperators = workflowGuard.WorkflowGuardParams.Where(x => x.Name.ToLower() == "logicoperator");

            if (logicOperators.Any(x => x.Value.ToLower() != "and" && x.Value.ToLower() != "or"))
            {
                errorMessage = "Alguno de los valores del operador lógico en la guarda \"ValidateMultipleGuards\" no es válido.";

                return new WorkflowResult(false, errorMessage);
            }

            IEnumerable<WorkflowGuard> guards = GetGuards(workflowGuard.WorkflowGuardParams);

            foreach (var guard in guards)
            {
                try
                {
                    var instance = ServiceLocator.Current.GetInstance<IWorkflowGuard>(guard.Name + "Guard");
                    
                    WorkflowResult workflowResult = instance.Validate(guard);

                    if (!workflowResult.IsSuccess)
                    {
                        if (!workflowResult.IsSuccess)
                        {
                            return new WorkflowResult(false, "Error: ValidateMultipleGuards. " + workflowResult.Message);
                        }
                    }
                }
                catch
                {
                    return new WorkflowResult(false, string.Format("La guarda \"{0}\" no se encontró en el repositorio de guardas.", guard.Name));
                }
            }

            return new WorkflowResult(true);
        }

        public string GetDescription()
        {
            return "Permite agrupar varias guardas para evaluarlas conjuntamente";
        }

        public string GetDisplayName()
        {
            return "Valida multiples guardas";
        }

        public IList<WorkflowArgumentInfo> GetArgumentsInfo()
        {
            var arguments = new List<WorkflowArgumentInfo>();

            var values = new Dictionary<string, string>() { { "AND", "AND" }, { "OR", "OR" } };

            var argument1 = new WorkflowArgumentInfo(ValidateMetadataValueGuardArgs.LogicOperator, "Operador lógico", "Operador para evaluar que supere todas las guardas (AND) ó solo una de ellas (OR)", 1, 1, "list", false) { FieldListValues = values };

            var argument2 = new WorkflowArgumentInfo(ValidateMetadataValueGuardArgs.GuardType, "Código de la guarda", "Código de la guarda", 1, -1, "string", false);
            var argument3 = new WorkflowArgumentInfo(ValidateMetadataValueGuardArgs.ParamName, "Código del parámetro", "Código del parámetro", 1, -1, "string", false);
            var argument4 = new WorkflowArgumentInfo(ValidateMetadataValueGuardArgs.ParamValue, "Valor del parámetro", "Valor del parámetro", 1, -1, "string", false);

            arguments.Add(argument1);
            arguments.Add(argument2);
            arguments.Add(argument3);
            arguments.Add(argument4);

            return arguments;
        }

        private static IEnumerable<WorkflowGuard> GetGuards(List<WorkflowGuardParam> guardParams)
        {
            WorkflowGuard guard = null;
            WorkflowGuardParam parameter = null;
            var guards = new List<WorkflowGuard>();

            int numParams = 0;

            foreach (var workflowGuardParam in guardParams)
            {
                switch (workflowGuardParam.Name)
                {
                    case ValidateMetadataValueGuardArgs.GuardType:

                        if (guard != null)
                        {
                            guards.Add(guard);
                        }

                        guard = new WorkflowGuard("", "", "", new List<WorkflowGuardParam>()) { Name = workflowGuardParam.Value };

                        break;

                    case ValidateMetadataValueGuardArgs.ParamName:

                        parameter = new WorkflowGuardParam("", "") { Name = workflowGuardParam.Value };

                        break;

                    case ValidateMetadataValueGuardArgs.ParamValue:

                        if (parameter != null && guard != null)
                        {
                            parameter.Value = workflowGuardParam.Value;
                            guard.WorkflowGuardParams.Add(parameter);
                        }

                        break;
                }

                numParams++;

                if (numParams == guardParams.Count)
                {
                    guards.Add(guard);
                }
            }

            return guards;
        }

        private static IEnumerable<GuardGroup> GetGuardGroupList(IEnumerable<WorkflowGuardParam> guardParams)
        {
            List<GuardGroup> guardGroupList = new List<GuardGroup>();
            GuardGroup guardGroup = null;
            WorkflowGuard guard = null;
            WorkflowGuardParam workflowGuardParam = null;

            for (int i = 0; i < guardParams.Count(); i++)
            {
                var guardParam = guardParams.ElementAt(i);

                switch (guardParam.Name.ToLower())
                {
                    case "logicoperator":

                        if(guardGroup != null)
                        {
                            guardGroup.Guards.Add(guard);
                            guard = null;
                            guardGroupList.Add(guardGroup);
                        }

                        guardGroup = new GuardGroup();
                        guardGroup.Operator = guardParam.Value;
                        guardGroup.Guards = new List<WorkflowGuard>();

                        break;

                    case "guardtype":

                        if(guard != null)
                        {
                            guardGroup.Guards.Add(guard);
                        }

                        guard = new WorkflowGuard("", "", "", new List<WorkflowGuardParam>()) { Name = guardParam.Value };
                        
                        break;

                    case "paramname":

                        workflowGuardParam = new WorkflowGuardParam(guardParam.Value, "");

                        break;

                    case "paramvalue":

                        workflowGuardParam.Value = guardParam.Value;
                        guard.WorkflowGuardParams.Add(workflowGuardParam);

                        break;
                }

                if(i == guardParams.Count() - 1)
                {
                    guardGroup.Guards.Add(guard);
                    guardGroupList.Add(guardGroup);
                }
            }

            return guardGroupList;
        }

        private static void ExecuteGuards(List<WorkflowResult> guardResults, List<string> guardNames, IEnumerable<WorkflowGuard> guards, WorkflowContextBase context)
        {
            for (int i = 0; i < guards.Count(); i++)
            {
                var workflowGuard = guards.ElementAt(i);
                var instanceGuard = ServiceLocator.Current.GetInstance<IWorkflowGuard>(workflowGuard.Name + "Guard");
                var result = instanceGuard.Execute(context, workflowGuard.WorkflowGuardParams);

                if (result != null)
                {
                    guardNames.Add(workflowGuard.Name);
                    guardResults.Add(result);
                }
            }
        }

        private static WorkflowResult EvaluateAndGuards(int groupAmount, int groupNumber, List<WorkflowResult> guardResults, List<string> guardNames, IEnumerable<WorkflowGuard> guards)
        {
            if (guardResults.All(x => x.IsSuccess))
                return new WorkflowResult(true);

            var failedGuards = guardResults.Count(x => !x.IsSuccess);

            var stringBuilder = new StringBuilder();

            if (groupAmount == 1)
            {
                stringBuilder.AppendFormat("({0} de {1}) guarda(s) no cumple(n) su condición.", failedGuards, guards.Count());
            }
            else
            {
                stringBuilder.AppendFormat("Grupo: " + groupNumber + ". ({0} de {1}) guarda(s) no cumple(n) su condición.<br/>", failedGuards, guards.Count());
            }

            for (int index = 0; index < guardResults.Count; index++)
            {
                var t = guardResults[index];
                if (!t.IsSuccess)
                    stringBuilder.Append(string.Format("{0}: {1}. <br/>", guardNames[index], t.Message));
            }

            return new WorkflowResult(false, stringBuilder.ToString());
        }

        private static WorkflowResult EvaluateOrGuards(int groupAmount, int groupNumber, List<WorkflowResult> guardResults, List<string> guardNames)
        {
            if (guardResults.Any(x => x.IsSuccess))
                return new WorkflowResult(true);

            var stringBuilder = new StringBuilder();

            if(groupAmount != 1)
                stringBuilder.AppendFormat("Grupo: " + groupNumber + ". Ninguna guarda cumple su condición, al menos una debe cumplirla.<br/>");

            for (int index = 0; index < guardResults.Count; index++)
            {
                var t = guardResults[index];
                stringBuilder.Append(string.Format("{0}: {1}. <br/>", guardNames[index], t.Message));
            }

            return new WorkflowResult(false, stringBuilder.ToString());
        }
    }

    internal class ValidateMetadataValueGuardArgs
    {
        public const string GuardType = "guardType";
        public const string ParamName = "paramName";
        public const string ParamValue = "paramValue";
        public const string LogicOperator = "logicOperator";
    }

    /// <summary>
    /// Clase Grupo de guardas
    /// </summary>
    internal class GuardGroup
    {
        /// <summary>
        /// Obtiene o establece las guarads.
        /// </summary>
        public List<WorkflowGuard> Guards { get; set; }

        /// <summary>
        /// Obtiene o establece el operador de las guarads (AND ú OR).
        /// </summary>
        public string Operator { get; set; }
    }
}