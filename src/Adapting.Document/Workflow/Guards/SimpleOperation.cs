namespace Adapting.Document.Workflow.Guards
{
    using System;
    using Adapting.Core.Membership;
    using Core.Metadata;
    using Core.Workflow;
    using Microsoft.Practices.ServiceLocation;

    /// <summary>
    /// Representa una operación simple con dos operandos y un operador
    /// </summary>
    public class SimpleOperation
    {
        /// <summary>
        /// Valor del campo de metadato que se va a comparar (operando1)
        /// </summary>

        /// <summary>
        /// Valor del operando 2
        /// </summary>
        private string TargetValue;

        /// <summary>
        /// Valor del operando 1
        /// </summary>
        private string SourceValue;

        /// <summary>
        /// Representa el primer operando, será un FieldValue o un WorkflowKeyword
        /// </summary>
        private object Source;

        /// <summary>
        /// Representa el segundo operando, será una cadena o un WorkflowKeyword
        /// </summary>
        private object Target;        

        /// <summary>
        /// Operador a utilizar
        /// </summary>
        private CompareMetadataValueGuard.Operator Operator;
        
        public SimpleOperation(WorkflowKeyword keywordSource, CompareMetadataValueGuard.Operator theOperator, WorkflowKeyword keywordTarget)
        {            
            this.SourceValue = (keywordSource == null ? string.Empty : keywordSource.Value) ?? string.Empty;
            this.TargetValue = (keywordTarget == null ? string.Empty : keywordTarget.Value) ?? string.Empty;

            this.Source = keywordSource;
            this.Target = keywordTarget;
            this.Operator = theOperator;            
        }

        public SimpleOperation(FieldValue fieldValueSource, CompareMetadataValueGuard.Operator theOperator, WorkflowKeyword keywordTarget)
        {
            this.SourceValue = (fieldValueSource == null ? string.Empty : fieldValueSource.Value) ?? string.Empty;
            this.TargetValue = (keywordTarget == null ? string.Empty : keywordTarget.Value) ?? string.Empty;

            this.Source = fieldValueSource;
            this.Target = keywordTarget;
            this.Operator = theOperator;
        }

        public SimpleOperation(FieldValue fieldValueSource, CompareMetadataValueGuard.Operator theOperator, string valueTarget)
        {
            this.SourceValue = (fieldValueSource == null ? string.Empty : fieldValueSource.Value) ?? string.Empty;
            this.TargetValue = valueTarget ?? string.Empty;

            this.Source = fieldValueSource;
            this.Target = valueTarget;
            this.Operator = theOperator;
        }

        public SimpleOperation(WorkflowKeyword keywordSource, CompareMetadataValueGuard.Operator theOperator, string valueTarget)
        {
            this.SourceValue = (keywordSource == null ? string.Empty : keywordSource.Value) ?? string.Empty;
            this.TargetValue = valueTarget ?? string.Empty;

            this.Source = keywordSource;
            this.Target = valueTarget;
            this.Operator = theOperator;
        }

        /// <summary>
        /// Evalua la operación
        /// </summary>
        public WorkflowResult Evalue()
        {
            var messageSource = string.Empty;
            WorkflowKeyword sourceWorkflowKeyword = null;
            if (this.Source as WorkflowKeyword != null)
            {
                sourceWorkflowKeyword = this.Source as WorkflowKeyword;
                messageSource = sourceWorkflowKeyword.DisplayName;
            }

            var messageTarget = string.Empty;
            WorkflowKeyword targetWorkflowKeyword = null;
            if (this.Target as WorkflowKeyword != null)
            {
                targetWorkflowKeyword = this.Target as WorkflowKeyword;
                messageTarget = targetWorkflowKeyword.DisplayName;
            }
            
            FieldValue sourceFieldValue = null;
            if (Source as FieldValue != null)
            {
                sourceFieldValue = Source as FieldValue;
                messageSource = string.Format("El valor del campo {0} (cód. {1})", sourceFieldValue.Field.Name.SingleString, sourceFieldValue.Field.Code);
            }

            string fieldType = null;

            switch (Operator)
            {
                case CompareMetadataValueGuard.Operator.Equal:
                    if (SourceValue == TargetValue)
                    {
                        return new WorkflowResult(true);
                    }

                    return new WorkflowResult(false, string.Format("{0} no es igual a \"{1}\"", messageSource, TargetValue));

                case CompareMetadataValueGuard.Operator.NotEqual:
                    if (SourceValue != TargetValue)
                    {
                        return new WorkflowResult(true);
                    }

                    return new WorkflowResult(false, string.Format("{0} no es diferente a \"{1}\"", messageSource, TargetValue));

                case CompareMetadataValueGuard.Operator.Contains:
                    if(Guid.TryParse(SourceValue,out var newGuid))
                    {
                        var documentService = ServiceLocator.Current.GetInstance<IUserService>();
                        var org = documentService.GetOrganization(newGuid);
                        if(org != null)
                        {
                            SourceValue = org.Code;
                            if (TargetValue.Contains(SourceValue))
                            {
                                SourceValue = org.Id.ToString();
                                return new WorkflowResult(true);
                            }
                        }                        
                    }
                    else
                    {
                        if (SourceValue.Contains(TargetValue))
                        {
                            return new WorkflowResult(true);
                        }
                    }
                    

                    return new WorkflowResult(false, string.Format("{0} no contiene el valor \"{1}\"", messageSource, TargetValue));

                case CompareMetadataValueGuard.Operator.StartsWith:
                    if (SourceValue.StartsWith(TargetValue))
                    {
                        return new WorkflowResult(true);
                    }

                    return new WorkflowResult(false, string.Format("{0} no empieza por \"{1}\"", messageSource, TargetValue));

                case CompareMetadataValueGuard.Operator.EndsWith:
                    if (SourceValue.EndsWith(TargetValue))
                    {
                        return new WorkflowResult(true);
                    }

                    return new WorkflowResult(false, string.Format("{0} no acaba en \"{1}\"", messageSource, TargetValue));

                case CompareMetadataValueGuard.Operator.Less:

                    fieldType = sourceFieldValue != null ? sourceFieldValue.Field.Type : sourceWorkflowKeyword != null ? sourceWorkflowKeyword.FieldType : FieldType.String;
                    var resultL = ValidateParams(new LessCompare(), fieldType, messageSource);
                    if (resultL != null)
                        return resultL;
                    
                    break;

                case CompareMetadataValueGuard.Operator.LessOrEqual:

                    fieldType = sourceFieldValue != null ? sourceFieldValue.Field.Type : sourceWorkflowKeyword != null ? sourceWorkflowKeyword.FieldType : FieldType.String;
                    var resultLoE = ValidateParams(new LessOrEqualCompare(), fieldType, messageSource);
                    if (resultLoE != null)
                        return resultLoE;
                    
                    break;

                case CompareMetadataValueGuard.Operator.Greater:

                    fieldType = sourceFieldValue != null ? sourceFieldValue.Field.Type : sourceWorkflowKeyword != null ? sourceWorkflowKeyword.FieldType : FieldType.String;
                    var resultG = ValidateParams(new GreaterCompare(), fieldType, messageSource);
                    if (resultG != null)
                        return resultG;

                    break;

                case CompareMetadataValueGuard.Operator.GreaterOrEqual:

                    fieldType = sourceFieldValue != null ? sourceFieldValue.Field.Type : sourceWorkflowKeyword != null ? sourceWorkflowKeyword.FieldType : FieldType.String;
                    var resultGoE = ValidateParams(new GreaterOrEqualCompare(), fieldType, messageSource);
                    if (resultGoE != null)
                        return resultGoE;

                    break;                
            }

            return new WorkflowResult(false);
        }


        private WorkflowResult ValidateParams(ICompareFunction compareFunction, string fieldType, string messageSource)
        {
            if (fieldType == FieldType.Date)
            {
                DateTime dateValue, dateValueToCompare;

                if (DateTime.TryParse(TargetValue, out dateValueToCompare) && DateTime.TryParse(SourceValue, out dateValue) && compareFunction.Compare(dateValue, dateValueToCompare))
                {
                    return new WorkflowResult(true);
                }

                return new WorkflowResult(false, string.Format("{0} no tiene una fecha menor que {1}", messageSource, TargetValue));
            }
            else if (fieldType == FieldType.Int)
            {
                int intValue, intValueToCompare;

                if (int.TryParse(TargetValue, out intValueToCompare) && int.TryParse(SourceValue, out intValue) && compareFunction.Compare(intValue, intValueToCompare))
                {
                    return new WorkflowResult(true);
                }

                return new WorkflowResult(false, string.Format("{0} no es menor que {1}", messageSource, TargetValue));
            }
            else if (fieldType == FieldType.Decimal)
            {
                decimal decimalValue, decimalValueToCompare;

                if (decimal.TryParse(TargetValue, out decimalValueToCompare) && decimal.TryParse(SourceValue, out decimalValue) && compareFunction.Compare(decimalValue,decimalValueToCompare))
                {
                    return new WorkflowResult(true);
                }

                return new WorkflowResult(false, string.Format("{0} no es menor que {1}", messageSource, TargetValue));
            }
            else
            {
                //Para ningun caso
            }

            return null;
        }



        private interface ICompareFunction
        {
            bool Compare<T>(T arg1, T arg2) where T : IComparable<T>;
        }

        private class GreaterCompare : ICompareFunction
        {
            public bool Compare<T>(T arg1, T arg2) where T : IComparable<T>
            {
                return arg1.CompareTo(arg2) > 0;
            }
        }

        private class GreaterOrEqualCompare : ICompareFunction
        {
            public bool Compare<T>(T arg1, T arg2) where T : IComparable<T>
            {
                return arg1.CompareTo(arg2) >= 0;
            }
        }

        private class LessCompare : ICompareFunction
        {
            public bool Compare<T>(T arg1, T arg2) where T : IComparable<T>
            {
                return arg1.CompareTo(arg2) < 0;
            }
        }

        private class LessOrEqualCompare : ICompareFunction
        {
            public bool Compare<T>(T arg1, T arg2) where T : IComparable<T>
            {
                return arg1.CompareTo(arg2) <= 0;
            }
        }

    }
}
