namespace Adapting.Document.Workflow.Actions
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.Composition;
    using System.Linq;
    using System.Reflection;
    using Adapting.Core.Metadata;
    using Adapting.Core.Workflow.Guards;
    using Core.Workflow;
    using Core.Workflow.Actions;
    using Microsoft.Practices.ServiceLocation;
    using Services;

    [Export(typeof(IWorkflowAction))]
    public class ChangeDocumentDateAction : IWorkflowAction
    {
        public ICustomFieldService CustomFieldService { get; set; }
        public WorkflowResult Execute(WorkflowContextBase context, IList<WorkflowActionParam> actionParams)
        {
            if (context == null)
            {
                return new WorkflowResult(false, "El contexto al ejecutar \"ChangeDocumentDateAction\" no puede ser nulo.");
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

            var documentService = ServiceLocator.Current.GetInstance<IDocumentService>();

            var parametros = actionParams.FirstOrDefault(x => x.Name.ToLower() == "officialdate");
            var rootParamsOfficialDate = actionParams.FirstOrDefault(x => x.Name.ToLower() == "rootofficialdate");

            #region accion CompareValue

            if (actionParams.Any(x => x.Name == "metadata" || x.Name == "keyword"))
            {
                var guard = new WorkflowGuard("", "", "CompareValuesGeneric", new List<WorkflowGuardParam>());
                int paramPosition = 0;
                var instanceGuard = ServiceLocator.Current.GetInstance<IWorkflowGuard>(guard.Name + "Guard");
                foreach (var param in actionParams)
                {
                    if (param.Name == "metadata")
                    {
                        if (paramPosition == 0)
                        {
                            guard.WorkflowGuardParams.Add(new WorkflowGuardParam(".metadata_value", param.Value));
                        }

                        if (paramPosition == 2)
                        {
                            guard.WorkflowGuardParams.Add(new WorkflowGuardParam(".metadata_valueToCompare", param.Value));
                            paramPosition = 0;
                            WorkflowResult result = instanceGuard.Execute(context, guard.WorkflowGuardParams);
                            guard.WorkflowGuardParams.Clear();
                            if (!result.IsSuccess)
                                return new WorkflowResult(true);
                        }

                        paramPosition++;
                    }

                    if (param.Name == "keyword")
                    {
                        if (paramPosition == 0)
                        {
                            guard.WorkflowGuardParams.Add(new WorkflowGuardParam(".keyword_value", param.Value));
                        }

                        if (paramPosition == 2)
                        {
                            guard.WorkflowGuardParams.Add(new WorkflowGuardParam(".keyword_valueToCompare", param.Value));
                            paramPosition = 0;
                            WorkflowResult result = instanceGuard.Execute(context, guard.WorkflowGuardParams);
                            guard.WorkflowGuardParams.Clear();
                            if (!result.IsSuccess)
                                return new WorkflowResult(true);
                        }

                        paramPosition++;
                    }

                    if (param.Name == "operator")
                    {
                        guard.WorkflowGuardParams.Add(new WorkflowGuardParam(param.Name, param.Value));
                        paramPosition++;
                    }

                    if (param.Name == "constant")
                    {
                        guard.WorkflowGuardParams.Add(new WorkflowGuardParam(".constant_valueToCompare", param.Value));
                        paramPosition = 0;
                        WorkflowResult result = instanceGuard.Execute(context, guard.WorkflowGuardParams);
                        guard.WorkflowGuardParams.Clear();
                        if (!result.IsSuccess)
                            return new WorkflowResult(true);
                    }
                }
            }
            #endregion

            if (parametros != null)
            {
                if (rootParamsOfficialDate != null)
                {
                    string getPropertyOfficialDate = string.Empty;
                    var getOfficialDate = CustomFieldService.GetFieldValueContent(document, rootParamsOfficialDate?.Value);
                    if (getOfficialDate == null)
                    {
                        getPropertyOfficialDate = GetValue(document, rootParamsOfficialDate?.Value);
                    }

                    DateTime.TryParse(getOfficialDate?.Value, out var medatataDate);
                    if (medatataDate.Year != 0001)
                    {
                        document.DateModified = DateTime.Now.ToUniversalTime();

                        document.OfficialDate = medatataDate.ToUniversalTime();

                        var versions = documentService.GetVersionDocuments(document.VersionSerieId).ToList();

                        foreach (var version in versions)
                        {
                            version.DateModified = DateTime.Now.ToUniversalTime();
                            version.OfficialDate = medatataDate.ToUniversalTime();
                            documentService.SaveDocument(version, false);
                        }

                        return new WorkflowResult(true);
                    }
                    else
                    {
                        DateTime.TryParse(!string.IsNullOrEmpty(getPropertyOfficialDate)? getPropertyOfficialDate : string.Empty , out var propertyDate);
                        if (propertyDate.Year != 0001)
                        {
                            document.DateModified = DateTime.Now.ToUniversalTime();

                            document.OfficialDate = propertyDate;

                            var versions = documentService.GetVersionDocuments(document.VersionSerieId).ToList();

                            foreach (var version in versions)
                            {
                                version.DateModified = DateTime.Now.ToUniversalTime();
                                version.OfficialDate = propertyDate;
                                documentService.SaveDocument(version, false);
                            }

                            return new WorkflowResult(true);
                        }
                        else
                        {
                            bool isOfficialDate = Boolean.Parse(parametros.Value);
                            if (isOfficialDate)
                            {
                                document.DateModified = DateTime.Now.ToUniversalTime();

                                document.OfficialDate = DateTime.Now;

                                var versions = documentService.GetVersionDocuments(document.VersionSerieId).ToList();

                                foreach (var version in versions)
                                {
                                    version.DateModified = DateTime.Now.ToUniversalTime();
                                    version.OfficialDate = DateTime.Now.ToUniversalTime();
                                    documentService.SaveDocument(version, false);
                                }

                                return new WorkflowResult(true);
                            }
                            else
                            {
                                document.DateModified = DateTime.Now.ToUniversalTime();
                                var versions = documentService.GetVersionDocuments(document.VersionSerieId).ToList();

                                foreach (var version in versions)
                                {
                                    version.DateModified = DateTime.Now.ToUniversalTime();
                                    documentService.SaveDocument(version, false);
                                }

                                return new WorkflowResult(true);
                            }
                            
                        }
                        
                    }
                }
                else
                {
                    bool isOfficialDate = Boolean.Parse(parametros.Value);
                    if (isOfficialDate)
                    {
                        document.DateModified = DateTime.Now.ToUniversalTime();

                        document.OfficialDate = DateTime.Now.ToUniversalTime();

                        var versions = documentService.GetVersionDocuments(document.VersionSerieId).ToList();

                        foreach (var version in versions)
                        {
                            version.DateModified = DateTime.Now.ToUniversalTime();
                            version.OfficialDate = DateTime.Now.ToUniversalTime();
                            documentService.SaveDocument(version, false);
                        }

                        return new WorkflowResult(true);
                    }
                    else
                    {
                        document.DateModified = DateTime.Now.ToUniversalTime();

                        var versions = documentService.GetVersionDocuments(document.VersionSerieId).ToList();

                        foreach (var version in versions)
                        {
                            version.DateModified = DateTime.Now.ToUniversalTime();
                            documentService.SaveDocument(version, false);
                        }

                        return new WorkflowResult(true);
                    }
                }
                
            }
            else
            {
                document.DateModified = DateTime.Now.ToUniversalTime();

                var versions = documentService.GetVersionDocuments(document.VersionSerieId).ToList();

                foreach (var version in versions)
                {
                    version.DateModified = DateTime.Now.ToUniversalTime();
                    documentService.SaveDocument(version, false);
                }

                return new WorkflowResult(true);
            }
        }

        public WorkflowResult Validate(WorkflowAction workflowAction)
        {
            var parametros = workflowAction.WorkflowParams.FirstOrDefault(x => x.Name.ToLower() == "officialdate");
            if (parametros == null)
            {
                return new WorkflowResult(true);
            }

            if(!string.IsNullOrEmpty(parametros.Value))
            {
                try
                {
                    bool isOfficialDate = Boolean.Parse(parametros.Value);
                }
                catch(Exception)
                {
                    return new WorkflowResult(false, string.Format("La accion \"ChangeDocumentDateAction\", el parametro OfficialDate debe ser boolean"));
                }
                
            }
            else
            {
                return new WorkflowResult(false, string.Format("La accion \"ChangeDocumentDateAction\", el parametro OfficialDate no puede estar vacio"));
            }

            return new WorkflowResult(true);
        }

        public string GetDescription()
        {
            return "Actualiza la fecha de modificación de todas las versiones del documento actual";
        }

        public string GetDisplayName()
        {
            return "Actualiza fecha de modificación";
        }

        public IList<WorkflowArgumentInfo> GetArgumentsInfo()
        {
            return new List<WorkflowArgumentInfo>();
        }

        #region getproperty
        private static string GetValue(object obj, string value)
        {
            try
            {
                var parameters = value.Split('|');
                if (parameters.Length == 0)
                {
                    return "Debe colocar un parametro";
                }

                var propertyValue = GetPropertyValue(obj, parameters[0], out var valuefound);
                if (!valuefound) return "Propiedad " + parameters[0] + " no encontrado";

                if (parameters.Length == 1) return propertyValue == null ? "" : propertyValue.ToString();

                var resultMethod = propertyValue;
                for (var i = 1; i < parameters.Length; i++)
                {
                    bool error;
                    resultMethod = ResolveMethod(parameters[i].Split('.'), resultMethod, out error);
                    if (error) throw new Exception(resultMethod.ToString());
                }
                return resultMethod.ToString();
            }
            catch (Exception e)
            {
                return "ERROR: " + e.Message;
            }
        }

        public static object GetPropertyValue(object src, string propName, out bool valueFound)
        {
            if (src == null) throw new ArgumentException("Value cannot be null.", nameof(src));
            if (propName == null) throw new ArgumentException("Value cannot be null.", nameof(propName));

            if (propName.Contains("."))//complex type nested
            {
                var temp = propName.Split(new char[] { '.' }, 2);
                return GetPropertyValue(GetPropertyValue(src, temp[0], out valueFound), temp[1], out valueFound);
            }
            else
            {
                PropertyInfo prop;
                try
                {
                    prop = src.GetType().GetProperty(propName);
                }
                catch (Exception e)
                {
                    prop = e is System.Reflection.AmbiguousMatchException ? src.GetType().GetProperties().FirstOrDefault(x => x.Name == propName) : null;
                }
                valueFound = prop != null;
                return valueFound ? prop.GetValue(src, null) : null;
            }
        }

        public static object ResolveMethod(string[] methodVector, object propertyValue, out bool error)
        {
            var numOfParams = 0;
            if (methodVector.Length > 1)
            {
                numOfParams = methodVector.Skip(1).Count();
            }

            var method = propertyValue.GetType().GetMethods().FirstOrDefault(
                m => m.Name == methodVector[0] &&
                     m.GetParameters().Length == numOfParams &&
                     m.GetParameters()
                         .All(x => x.ParameterType == typeof(string) || x.ParameterType == typeof(int)));

            if (method == null)
            {
                error = true;
                return "Metodo " + methodVector[0] + " con " + numOfParams + " parametros, no encontrado";
            }
            if (methodVector.Length == 1)
            {
                error = false;
                return method.Invoke(propertyValue, null).ToString();
            }

            var methodParams = methodVector.Skip(1).Select(TryToParse).ToArray();
            try
            {
                var result = method.Invoke(propertyValue, methodParams);
                error = false;
                return result;
            }
            catch (Exception)
            {
                error = false;
                return "";
            }
        }

        public static object TryToParse(string value)
        {
            if (value == null) return "";
            int tint;
            if (int.TryParse(value, out tint)) return tint;
            return value;
        }
        #endregion

    }
}
