namespace Adapting.Document.Workflow.Guards
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.Composition;    
    using Core.Contents;
    using Core.Workflow;
    using Core.Workflow.Guards;
    using Core.Metadata;    
    using Microsoft.Practices.ServiceLocation;
    using System.Linq;

    [Export(typeof(IWorkflowGuard))]
    public class CompareMetadataValueGuard : IWorkflowGuard
    {
        private string MessageToShow = "messageToShow";

        public WorkflowResult Execute(WorkflowContextBase context, IList<WorkflowGuardParam> guardParams)
        {
            if (context == null)
            {
                return new WorkflowResult(false, "El contexto al ejecutar \"CompareMetadataValue\" no puede ser nulo.");
            }            

            if (context.Content == null)
            {
                return new WorkflowResult(false, "El contenido no puede ser nulo.");
            }

            var fieldCode = string.Empty;
            var value = string.Empty;
            var comparator = string.Empty;

            FieldValue fieldValue = null;
            WorkflowKeyword sourceWorkflowKeyword = null;
            WorkflowKeyword targetWorkflowKeyword = null;
            

            var simpleOperations = new List<SimpleOperation>();
            var globalOperators = new List<string>();            
            
            var workflowService = ServiceLocator.Current.GetInstance<IWorkflowService>();
            var mes = "El contenido no puede cambiar de estado porque no supero la condición. Guarda \"CompareMetadataValue\".";

            WorkflowGuardParam mts =
                        guardParams.Where(x => string.Equals(x.Name, MessageToShow, StringComparison.OrdinalIgnoreCase)).FirstOrDefault();

            if (mts != null)
            {
                mes = "<strong>" + mts.Value + "</strong> (" + mes + ").";
            }

            foreach (var guardParam in guardParams)
            {
                switch (guardParam.Name.TrimStart('.'))
                {
                    case CompareMetadataValueGuardArgs.FieldCode:

                        fieldCode = guardParam.Value;

                        if (workflowService.IsWorkflowKeyword(guardParam.Value))
                        {
                            sourceWorkflowKeyword = workflowService.GetWorkflowKeyword(context, guardParam.Value);                            
                        }
                        else
                        {
                            var staticContent = context.Content as StaticContent;
                            if (staticContent != null)
                            {
                                fieldValue = staticContent.GetFieldValue(fieldCode);
                            }

                            if (fieldValue == null)
                            {
                                return new WorkflowResult(false, string.Format("{0}, \"{1}\" no tiene ningún metadato asociado con código {2}.", mes, context.Content.Name, fieldCode));
                            }
                        }                       

                        break;

                    case CompareMetadataValueGuardArgs.FieldValue:

                        if (workflowService.IsWorkflowKeyword(guardParam.Value))
                        {
                            targetWorkflowKeyword = workflowService.GetWorkflowKeyword(context, guardParam.Value);                            
                        }
                        else
                        {
                            value = guardParam.Value;
                        }                        
                                                        
                        break;
                    case CompareMetadataValueGuardArgs.FieldValue2:

                        if (workflowService.IsWorkflowKeyword(guardParam.Value))
                        {
                            targetWorkflowKeyword = workflowService.GetWorkflowKeyword(context, guardParam.Value);
                        }
                        else
                        {
                            value = guardParam.Value;
                        }

                        break;

                    case CompareMetadataValueGuardArgs.Keyword:

                        if (workflowService.IsWorkflowKeyword(guardParam.Value))
                        {
                            targetWorkflowKeyword = workflowService.GetWorkflowKeyword(context, guardParam.Value);
                        }

                        break;

                    case CompareMetadataValueGuardArgs.Operator:
                        comparator = guardParam.Value;
                 
                        break;

                    case CompareMetadataValueGuardArgs.GlobalOperator:
                        globalOperators.Add(guardParam.Value);

                        // Cada vez que hay un operador global, guardamos la operación simple precedente
                        var theOperator = (Operator) Enum.Parse(typeof (Operator), comparator, true);                        

                        var simpleOperation = GetSimpleOperation(fieldValue, theOperator, value, sourceWorkflowKeyword, targetWorkflowKeyword);

                        simpleOperations.Add(simpleOperation);

                        sourceWorkflowKeyword = null;
                        targetWorkflowKeyword = null;

                        break;
                }                    
            }               

            var currentComparator = (Operator) Enum.Parse(typeof (Operator), comparator, true);

            var simpleResult = GetSimpleOperation(fieldValue, currentComparator, value, sourceWorkflowKeyword, targetWorkflowKeyword);

            if (globalOperators.Count > 0)
            {
                simpleOperations.Add(simpleResult);

                int i = 1;
                var firstSimpleOperation = simpleOperations[0].Evalue();
                var messagePartialResult = firstSimpleOperation.Message;
                var isSuccessPartialResult = firstSimpleOperation.IsSuccess;
                foreach (var globalOperator in globalOperators)
                {
                    var op2 = simpleOperations[i].Evalue();

                    if (!string.IsNullOrEmpty(op2.Message))
                    {
                        messagePartialResult = string.Format("{0}.<br/>{1}", messagePartialResult, op2.Message);
                    }

                    switch (globalOperator.ToLower())
                    {
                        case "and":
                            isSuccessPartialResult = isSuccessPartialResult && op2.IsSuccess;
                            break;
                        case "or":
                            isSuccessPartialResult = isSuccessPartialResult || op2.IsSuccess;
                            break;
                    }
                    i++;
                }

                return new WorkflowResult(isSuccessPartialResult, isSuccessPartialResult ? messagePartialResult : mes);
            }

            
            return simpleResult.Evalue().IsSuccess ? simpleResult.Evalue() : new WorkflowResult(false,mes);
        }

        private static SimpleOperation GetSimpleOperation(FieldValue fieldValue, Operator theOperator, string value,
                                                          WorkflowKeyword sourceWorkflowKeyword,
                                                          WorkflowKeyword targetWorkflowKeyword)
        {
            SimpleOperation simpleOperation;
            if (sourceWorkflowKeyword == null)
            {
                simpleOperation = targetWorkflowKeyword == null
                                      ? new SimpleOperation(fieldValue, theOperator, value)
                                      : new SimpleOperation(fieldValue, theOperator, targetWorkflowKeyword);
            }
            else
            {
                simpleOperation = targetWorkflowKeyword == null
                                      ? new SimpleOperation(sourceWorkflowKeyword, theOperator, value)
                                      : new SimpleOperation(sourceWorkflowKeyword, theOperator, targetWorkflowKeyword);
            }
            return simpleOperation;
        }

        /// <summary>
        /// Valida que la guarda esta bien definida en el xml
        /// Estructura de ejemplo:
        /// <code>
        ///     <guard type="CompareMetadataValue">
        ///       <param name="fieldCode">01234</param>
        ///       <param name="fieldValue">100</param>
        ///		  <param name="operator">Less</param>
        ///       <param name="glogalOperator">AND</param>
        ///       <param name="fieldCode">021</param>
        ///       <param name="fieldValue">15/10/2010</param>
        ///		  <param name="operator">Greater</param>
        ///	    </guard>
        /// </code>
        /// </summary>
        public WorkflowResult Validate(WorkflowGuard workflowGuard)
        {
            var mts = string.Empty;

            WorkflowGuardParam paramMts =
                        workflowGuard.WorkflowGuardParams.Where(x => string.Equals(x.Name, MessageToShow, StringComparison.OrdinalIgnoreCase)).FirstOrDefault();

            if (paramMts != null)
            {
                mts = paramMts.Value;
            }

            if (workflowGuard.WorkflowGuardParams == null || workflowGuard.WorkflowGuardParams.Count == 0)
            {
                return new WorkflowResult(false, string.Format("<strong>{0}</strong> (La guarda \"CompareMetadataValue\" requiere al menos tres parámetros: \"fieldCode\", \"fieldValue\" y \"operator\".)",mts));
            }

            var simpleOperations = new List<SimpleOperationValidator>();            

            var customFieldService = ServiceLocator.Current.GetInstance<ICustomFieldService>();

            var workflowService = ServiceLocator.Current.GetInstance<IWorkflowService>();

            Field field = null;
            
            var operatorSelected = string.Empty;
            var value = string.Empty;

            WorkflowKeyword workflowKeyword = null;

            const string errorMessageValueEmpty = "Debe indicarse un valor en el parámetro \"{0}\" de la guarda \"CompareMetadataValue\".";

            foreach (var guardParam in workflowGuard.WorkflowGuardParams)
            {
                switch (guardParam.Name.TrimStart('.'))
                {
                    case CompareMetadataValueGuardArgs.FieldCode:
                        if (string.IsNullOrEmpty(guardParam.Value))
                        {
                            return new WorkflowResult(false, string.Format(errorMessageValueEmpty, "fieldCode"));
                        }

                        if (workflowService.IsWorkflowKeyword(guardParam.Value))
                        {
                            workflowKeyword = workflowService.GetWorkflowKeyword(null, guardParam.Value);
                        }
                        else
                        {
                            if (customFieldService.ExistsField(guardParam.Value))
                            {
                                field = customFieldService.GetField(guardParam.Value);                                
                            }
                            else
                            {
                                return new WorkflowResult(false, string.Format("<strong>{0}</strong> (No existen ninguna palabra reservada o campo de metadatos con el código \"{1}\" indicado en el parámetro \"fieldCode\" de la guarda \"CompareMetadataValue\")", mts, guardParam.Value));
                            }
                        }
                                                                        
                        break;

                    case CompareMetadataValueGuardArgs.FieldValue:
                        if (string.IsNullOrEmpty(guardParam.Value))
                        {
                            return new WorkflowResult(false, string.Format(errorMessageValueEmpty, CompareMetadataValueGuardArgs.FieldValue));
                        }

                        value = guardParam.Value;

                        break;
                    case CompareMetadataValueGuardArgs.FieldValue2:
                        if (string.IsNullOrEmpty(guardParam.Value))
                        {
                            return new WorkflowResult(false, string.Format(errorMessageValueEmpty, CompareMetadataValueGuardArgs.FieldValue));
                        }

                        value = guardParam.Value;

                        break;

                    case CompareMetadataValueGuardArgs.Keyword:
                        var characters = guardParam.Value.ToCharArray(0, guardParam.Value.Length);
                        if (!characters.First().Equals('[') && !characters.Last().Equals(']'))
                        {
                            return new WorkflowResult(false, string.Format("<strong>{0}</strong> (Error en la guarda \"{1}\": Si el tercer parámetro es \".keyword_valueToCompare\" debe estar entre corchetes.", mts,"CompareMetadataValue"));
                        }

                        if (!workflowService.IsWorkflowKeyword(guardParam.Value))
                        {
                            return new WorkflowResult(false, string.Format(errorMessageValueEmpty, CompareMetadataValueGuardArgs.Keyword));
                        }

                        value = guardParam.Value;

                        break;

                    case CompareMetadataValueGuardArgs.Operator:
                        if (string.IsNullOrEmpty(guardParam.Value))
                        {
                            return new WorkflowResult(false, string.Format(errorMessageValueEmpty, "operator"));
                        }
                        
                        operatorSelected = guardParam.Value;

                        break;

                    case CompareMetadataValueGuardArgs.GlobalOperator:
                        if (string.IsNullOrEmpty(guardParam.Value))
                        {
                            return new WorkflowResult(false, string.Format(errorMessageValueEmpty, "globaloperator"));
                        }
                        if (guardParam.Value.ToLower() != "and" && guardParam.Value.ToLower() != "or")
                        {
                            return new WorkflowResult(false, string.Format("<strong>{0}</strong> (El valor del parámetro \"globaloperator\" debe ser \"and\" o \"or\")",mts));
                        }

                        // Cada vez que hay un operador global, guardamos la operación simple precedente                        


                        var simpleOperation = workflowKeyword != null
                            ? new SimpleOperationValidator(workflowKeyword, operatorSelected, value)
                            : new SimpleOperationValidator(field, operatorSelected, value);                        

                        simpleOperations.Add(simpleOperation);

                        // Inicializamos valores para la próxima operación
                        field = null; 
                        operatorSelected = string.Empty;
                        value = string.Empty;
                        workflowKeyword = null;

                        break;

                    case CompareMetadataValueGuardArgs.MessageToShow:
                            mts = guardParam.Value;
                        break;
                    default:
                        return new WorkflowResult(false, string.Format("<strong>{0})</strong> (El parámetro {1} no es reconocido por la guarda \"CompareMetadataValue\".)", mts, guardParam.Name));
                }
            }

            var lastSimpleOperation = field == null
                            ? new SimpleOperationValidator(workflowKeyword, operatorSelected, value)
                            : new SimpleOperationValidator(field, operatorSelected, value); 
           
            simpleOperations.Add(lastSimpleOperation);

            foreach (var simpleOperationValidator in simpleOperations)
            {
                var result = simpleOperationValidator.Validate();

                if (!result.IsSuccess)
                {
                    return result;
                }
            }
            
            return new WorkflowResult(true);
        }

        public string GetDescription()
        {
            return "Comprueba una operación lógica entre el valor de un código de metadato y el valor indicado. Estas operaciones se pueden concatenar utilizando AND y OR.";
        }

        public string GetDisplayName()
        {
            return "Comparar metadatos";
        }

        public IList<WorkflowArgumentInfo> GetArgumentsInfo()
        {
            return new List<WorkflowArgumentInfo>()
                       {
                           new WorkflowArgumentInfo(CompareMetadataValueGuardArgs.FieldCode, "Código del campo", "Código del campo a validar o bien una palabra reservada", 1, 0, FieldType.String, true),
                           new WorkflowArgumentInfo(CompareMetadataValueGuardArgs.FieldValue, "Valor", "Valor a comparar", 1, 0, FieldType.String),
                           new WorkflowArgumentInfo(CompareMetadataValueGuardArgs.Operator, "Operador", "Tipo de comparación, operadores disponibles: Equal, Less, Greater, LessOrEqual, GreaterOrEqual, StartsWith, EndsWith, Contains", 1, 0, FieldType.String),
                           new WorkflowArgumentInfo(CompareMetadataValueGuardArgs.GlobalOperator, "Operador global", "Operador para concatenar operaciones simples. Disponibles: AND y OR. Los bloques se van evaluando de izquierda a derecha.", 1, 0, FieldType.String)
                       };
        }

        public enum Operator
        {
            Equal,
            Less,
            Greater,
            LessOrEqual,
            GreaterOrEqual,
            StartsWith,
            EndsWith,
            Contains,
            NotEqual
        }
    }

    internal class CompareMetadataValueGuardArgs
    {
        public const string FieldCode = "fieldCode";
        public const string FieldValue = "constant_valueToCompare";
        public const string FieldValue2 = "fieldValue";
        public const string Keyword = "keyword_valueToCompare";
        public const string Operator = "operator";
        public const string GlobalOperator = "globalOperator";
        public const string MessageToShow = "messageToShow";
    }
}
