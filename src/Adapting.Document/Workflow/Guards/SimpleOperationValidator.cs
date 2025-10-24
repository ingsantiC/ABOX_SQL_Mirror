namespace Adapting.Document.Workflow.Guards
{
    using System;
    using Core.Workflow;
    using Core.Metadata;

    /// <summary>
    /// Representa un validador para una operación simple de la guarda CompareMetadataValue
    /// </summary>
    public class SimpleOperationValidator
    {
        /// <summary>
        /// Campo de metadato que se va a comparar (operando1)
        /// </summary>
        private Field Field;

        /// <summary>
        /// Valor con el que se va a comparar (operando2)
        /// </summary>
        private string Value;

        /// <summary>
        /// Operador a utilizar
        /// </summary>
        private string Operator;

        /// <summary>
        /// Palabra clave
        /// </summary>
        private WorkflowKeyword WorkflowKeyword;

        public IWorkflowService WorkflowService { get; set; }

        public SimpleOperationValidator(Field field, string theOperator, string value)
        {
            this.Field = field;
            this.Operator = theOperator;
            this.Value = value;
        }

        public SimpleOperationValidator(WorkflowKeyword keyword, string theOperator, string value)
        {
            this.WorkflowKeyword = keyword;            
            this.Operator = theOperator;
            this.Value = value;
        }

        /// <summary>
        /// Valida que la definición de la operación simple de una guarda ComparaMetadataValue es correcta
        /// </summary>
        /// <returns></returns>
        public WorkflowResult Validate()
        {
            const string errorMissingParamMessage = "No se ha especificado el parámetro \"{0}\" en la guarda \"CompareMetadataValue\"";

            if (Field == null && WorkflowKeyword == null)
            {
                return new WorkflowResult(false, string.Format(errorMissingParamMessage, "fieldCode"));
            }

            if (string.IsNullOrEmpty(Value))
            {
                return new WorkflowResult(false, string.Format(errorMissingParamMessage, "fieldValue"));
            }

            if (string.IsNullOrEmpty(Operator))
            {
                return new WorkflowResult(false, string.Format(errorMissingParamMessage, "operator"));
            }

            CompareMetadataValueGuard.Operator currentOperator;
            try
            {
                currentOperator = (CompareMetadataValueGuard.Operator)Enum.Parse(typeof(CompareMetadataValueGuard.Operator), Operator);
            }
            catch (Exception)
            {
                return new WorkflowResult(false, "El valor del parámetro \"operator\" de la acción \"CompareMetadaValue\" no es válido. Valores válidos: Equal, Less, LessOrEqual, Greater, GreaterOrEqual, Contains, StartsWith, EndsWith.");
            }

            // Validamos el tipo del campo para ver si se puede aplicar el operador seleccionado           
            string errorParseMessage = string.Empty;
            
            if (Field == null)
            {
                errorParseMessage = string.Format("En la guarda \"CompareMetadataValue\" a la palabra clave {0}, que es de tipo {1}, no se le puede aplicar el operador {2}", WorkflowKeyword.DisplayName, WorkflowKeyword.FieldType, Operator);
            }
            else
            {
                errorParseMessage = string.Format("En la guarda \"CompareMetadataValue\" al campo {0} ({1}), que es de tipo {2}, no se le puede aplicar el operador {3}", Field.Name.SingleString, Field.Code, Field.Type, Operator);
            }
            

            var fieldType = Field != null ? Field.Type : WorkflowKeyword != null ? WorkflowKeyword.FieldType : FieldType.String;

            if (fieldType == FieldType.String || fieldType == FieldType.Memo)
            {
                if (currentOperator != CompareMetadataValueGuard.Operator.Equal &&
                    currentOperator != CompareMetadataValueGuard.Operator.NotEqual &&
                    currentOperator != CompareMetadataValueGuard.Operator.Contains &&
                    currentOperator != CompareMetadataValueGuard.Operator.StartsWith &&
                    currentOperator != CompareMetadataValueGuard.Operator.EndsWith)
                {
                    return new WorkflowResult(false, errorParseMessage);
                }
            }
            else if (fieldType == FieldType.Int || fieldType == FieldType.Decimal || fieldType == FieldType.Date || fieldType == FieldType.AdvancedDate)
            {
                if (currentOperator != CompareMetadataValueGuard.Operator.Equal &&
                    currentOperator != CompareMetadataValueGuard.Operator.NotEqual &&
                    currentOperator != CompareMetadataValueGuard.Operator.Less &&
                    currentOperator != CompareMetadataValueGuard.Operator.LessOrEqual &&
                    currentOperator != CompareMetadataValueGuard.Operator.Greater &&
                    currentOperator != CompareMetadataValueGuard.Operator.GreaterOrEqual)
                {
                    return new WorkflowResult(false, errorParseMessage);
                }
            }
            else if (fieldType == FieldType.Boolean)
            {
                if (currentOperator != CompareMetadataValueGuard.Operator.Equal &&
                        currentOperator != CompareMetadataValueGuard.Operator.NotEqual)
                {
                    return new WorkflowResult(false, errorParseMessage);
                }
            }
            else if (fieldType == FieldType.RoleLink)
            {
                if (currentOperator != CompareMetadataValueGuard.Operator.Equal &&
                        currentOperator != CompareMetadataValueGuard.Operator.NotEqual)
                {
                    return new WorkflowResult(false, errorParseMessage);
                }
            }
            else if (fieldType == FieldType.Organization)
            {
                if (currentOperator != CompareMetadataValueGuard.Operator.Equal && 
                    currentOperator != CompareMetadataValueGuard.Operator.Contains && 
                    currentOperator != CompareMetadataValueGuard.Operator.NotEqual)
                {
                    return new WorkflowResult(false, errorParseMessage);
                }
            }
            else
            {
                 return new WorkflowResult(false, errorParseMessage);
            }

            return new WorkflowResult(true);
        }
    }
}
