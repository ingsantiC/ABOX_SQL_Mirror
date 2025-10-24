namespace Adapting.TRD.Workflow.Actions
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.Composition;
    using System.Linq;
    using Core.Contents;
    using Core.Metadata;
    using Core.Workflow;
    using Core.Workflow.Actions;
    using Services;
    using Microsoft.Practices.ServiceLocation;


    [Export(typeof(IWorkflowAction))]
    public class SetTimerAction : IWorkflowAction
    {
        private IContentService contentService;
        private IContentService ContentService { get { return this.contentService ?? (this.contentService = ServiceLocator.Current.GetInstance<IContentService>()); } }
        public ICustomFieldService CustomFieldService { get; set; }

        private string ActionName = "SetTimer";


        public WorkflowResult Execute(WorkflowContextBase context, IList<WorkflowActionParam> actionParams)
        {
            WorkflowActionParam workflowResultDate = actionParams.Where(x => x.Name.ToLower() == ActionArguments.WorkflowResultDate.ToLower()).FirstOrDefault();
            WorkflowActionParam initialDateMetadata = actionParams.Where(x => x.Name.ToLower() == ActionArguments.InitialDateMetadata.ToLower()).FirstOrDefault();
            WorkflowActionParam timePeriod = actionParams.Where(x => x.Name.ToLower() == ActionArguments.TimePeriod.ToLower()).FirstOrDefault();
            WorkflowActionParam ResultDateMetadata = actionParams.Where(x => x.Name.ToLower() == ActionArguments.ResultDateMetadata.ToLower()).FirstOrDefault();
            WorkflowActionParam metadataTrd = actionParams.Where(x => x.Name.ToLower() == ActionArguments.DaysOfResponseTimeTrdCode.ToLower()).FirstOrDefault();
            try
            {
                if (!(context?.Content is StaticContent))
                {
                    return new WorkflowResult(false, "No se ha especificado un contexto válido.");
                }

                var metadataCode = "";
                var metadataValue = "";
                var metadataTrdValue = "";
                string metadatatype = "";
                FieldValue resultField = null;
                double resultTime = 0;
                var entity = context.Content is Document.Domain.Document ? "document" : "casefolder";
                var trdService = ServiceLocator.Current.GetInstance<ITrdService>();
                var staticContent = context.Content as StaticContent;
                StaticContent Static = ContentService.GetContent(staticContent.Id);
                if (!string.IsNullOrEmpty(initialDateMetadata?.Value))
                {
                    metadataCode = actionParams.First(x => x.Name == ActionArguments.InitialDateMetadata).Value;
                    resultField = staticContent.GetFieldValue(metadataCode);
                    metadatatype = resultField.Field.Type;
                }


                int daysToAdd = 0;
                if (actionParams.Any(x => x.Name == ActionArguments.DaysOfResponseTimeTrdCode))
                {
                    metadataTrdValue = findTrdMetadataValue(context.Content.EntityType, entity, actionParams, ActionArguments.DaysOfResponseTimeTrdCode, trdService, out metadataCode);
                    if (!int.TryParse(metadataTrdValue, out daysToAdd))
                    {
                        return new WorkflowResult(false,
                            "En la acción: " + ActionName + ", el valor del metadato en la trd " + metadataCode +
                            " del parámetro " + ActionArguments.DaysOfResponseTimeTrdCode + ", no es un entero: " +
                            metadataTrdValue + ".");
                    }
                }
                else if (actionParams.Any(x => x.Name == ActionArguments.DaysOfResponseTimeListMetadata))
                {
                    metadataTrdValue = findListMetadataValue(staticContent, actionParams, ActionArguments.DaysOfResponseTimeListMetadata, out metadataCode);
                    if (string.IsNullOrWhiteSpace(metadataCode))
                    {
                        return new WorkflowResult(false,
                            "En la acción: " + ActionName + ", no se encuentra el metadato definido en el " +
                            "parámetro " + ActionArguments.DaysOfResponseTimeListMetadata + ".");
                    }
                    if (!int.TryParse(metadataTrdValue, out daysToAdd))
                    {
                        return new WorkflowResult(false,
                            "En la acción: " + ActionName + ", el valor del metadato " + metadataCode +
                            " del parámetro " + ActionArguments.DaysOfResponseTimeListMetadata + ", no es un entero: " +
                            metadataTrdValue + ".");
                    }
                }

                //Fecha inicial
                var exist = actionParams.Where(x => x.Name.ToLower() == ActionArguments.InitialDateMetadata.ToLower()).FirstOrDefault();
                if (exist != null)
                {
                    metadataValue = findMetadataValue(staticContent, actionParams, ActionArguments.InitialDateMetadata, out metadataCode);
                   
                }
                else
                {
                    metadataValue = DateTime.Now.ToString();
                }

                if (!DateTime.TryParse(metadataValue, out DateTime initialDate))
                {
                    if (metadatatype == "Int")
                    {
                    }
                    else
                    {
                        return new WorkflowResult(false, "En la acción: " + ActionName + ", el valor del metadato " + metadataCode + " del parámetro " + ActionArguments.InitialDateMetadata + ", no es una fecha: " + metadataValue + ".");
                    }
                }

                try
                {
                    if (!string.IsNullOrEmpty(workflowResultDate?.Value))
                    {
                        if (workflowResultDate.Value.ToLower() == "globaldate")
                        {
                            if (metadatatype == "Int" && timePeriod.Value.ToLower() == "years")
                            {
                                var addfecha = resultField.Value;
                                var todaydate = DateTime.Now;
                                todaydate = todaydate.AddYears(int.Parse(addfecha));
                                var resultfield = CustomFieldService.GetField(ResultDateMetadata.Value);
                                if (resultfield != null)
                                {
                                    staticContent.SetFieldValue(resultfield, todaydate.ToString());
                                }
                                staticContent.GlobalDate = todaydate.ToString();
                            }
                            else if (metadatatype == "Int" && timePeriod.Value.ToLower() == "months")
                            {
                                var addfecha = resultField.Value;
                                var todaydate = DateTime.Now;
                                todaydate = todaydate.AddMonths(int.Parse(addfecha));
                                var resultfield = CustomFieldService.GetField(ResultDateMetadata.Value);
                                if (resultfield != null)
                                {
                                    staticContent.SetFieldValue(resultfield, todaydate.ToString());
                                }
                                staticContent.GlobalDate = todaydate.ToString();
                            }
                            else if (metadatatype == "Int" && timePeriod.Value.ToLower() == "days")
                            {
                                var addfecha = resultField.Value;
                                var todaydate = DateTime.Now;
                                var xmlFileName = actionParams.Any(x => x.Name == ActionArguments.HolidaysXmlFileName) ? actionParams.First(x => x.Name == ActionArguments.HolidaysXmlFileName).Value : "Holidays";
                                if (!trdService.ExistHolidaysFile(xmlFileName))
                                {
                                    return new WorkflowResult(false, "En la acción: " + ActionName + ", el valor fichero xml \"" + xmlFileName + "\" no se encuentra en la ruta designada. (Ver key \"holidaysFile\" del appSetting).");
                                }
                                var newdate = trdService.AddDaysWithHolidays(todaydate, int.Parse(addfecha), xmlFileName);
                                var resultfield = CustomFieldService.GetField(ResultDateMetadata.Value);
                                if (resultfield != null)
                                {
                                    staticContent.SetFieldValue(resultfield, newdate.ToString());
                                }
                                staticContent.GlobalDate = newdate.ToString();
                            }
                            else if (!string.IsNullOrEmpty(metadataTrd?.Value) && metadatatype.ToLower() == "date" || metadatatype.ToLower() == "advanceddate")
                            {
                                var xmlFileName = actionParams.Any(x => x.Name == ActionArguments.HolidaysXmlFileName) ? actionParams.First(x => x.Name == ActionArguments.HolidaysXmlFileName).Value : "Holidays";
                                if (!trdService.ExistHolidaysFile(xmlFileName))
                                {
                                    return new WorkflowResult(false, "En la acción: " + ActionName + ", el valor fichero xml \"" + xmlFileName + "\" no se encuentra en la ruta designada. (Ver key \"holidaysFile\" del appSetting).");
                                }
                                //Calculo de fecha resultante
                                var totalDaysToAdd = trdService.AddDaysWithHolidays(DateTime.Parse(resultField.Value), int.Parse(metadataTrdValue), xmlFileName);
                                var resultfield = CustomFieldService.GetField(ResultDateMetadata.Value);
                                if (resultfield != null)
                                {
                                    staticContent.SetFieldValue(resultfield, totalDaysToAdd.ToString());
                                }
                                staticContent.GlobalDate = totalDaysToAdd.ToString();
                            }
                            else
                            {
                                if (string.IsNullOrEmpty(initialDateMetadata?.Value))
                                {
                                    staticContent.GlobalDate = metadataValue;
                                }
                                else
                                {
                                    staticContent.GlobalDate = resultField.Value.ToString();
                                }
                                
                            }

                        }
                        else if (workflowResultDate.Value.ToLower() == "localdate")
                        {

                            if (metadatatype == "Int"  && timePeriod.Value.ToLower() == "years")
                            {
                                var addfecha = resultField.Value;
                                var todaydate = DateTime.Now;
                                todaydate = todaydate.AddYears(int.Parse(addfecha));
                                var resultfield = CustomFieldService.GetField(ResultDateMetadata.Value);
                                if (resultfield != null)
                                {
                                    staticContent.SetFieldValue(resultfield, todaydate.ToString());
                                }
                                staticContent.LocalDate = todaydate.ToString();
                            }
                            else if (metadatatype == "Int"  && timePeriod.Value.ToLower() == "months")
                            {
                                var addfecha = resultField.Value;
                                var todaydate = DateTime.Now;
                                todaydate = todaydate.AddMonths(int.Parse(addfecha));
                                var resultfield = CustomFieldService.GetField(ResultDateMetadata.Value);
                                if (resultfield != null)
                                {
                                    staticContent.SetFieldValue(resultfield, todaydate.ToString());
                                }
                                staticContent.LocalDate = todaydate.ToString();
                            }
                            else if (metadatatype == "Int"  && timePeriod.Value.ToLower() == "days")
                            {
                                var addfecha = resultField.Value;
                                var todaydate = DateTime.Now;
                                var xmlFileName = actionParams.Any(x => x.Name == ActionArguments.HolidaysXmlFileName) ? actionParams.First(x => x.Name == ActionArguments.HolidaysXmlFileName).Value : "Holidays";
                                if (!trdService.ExistHolidaysFile(xmlFileName))
                                {
                                    return new WorkflowResult(false, "En la acción: " + ActionName + ", el valor fichero xml \"" + xmlFileName + "\" no se encuentra en la ruta designada. (Ver key \"holidaysFile\" del appSetting).");
                                }
                                var newdate = trdService.AddDaysWithHolidays(todaydate, int.Parse(addfecha), xmlFileName);
                                var resultfield = CustomFieldService.GetField(ResultDateMetadata.Value);
                                if (resultfield != null)
                                {
                                    staticContent.SetFieldValue(resultfield, newdate.ToString());
                                }
                                staticContent.LocalDate = newdate.ToString();
                            }
                            else if (!string.IsNullOrEmpty(metadataTrd?.Value) && metadatatype.ToLower() == "date" || metadatatype.ToLower() == "advanceddate" )
                            {
                                var xmlFileName = actionParams.Any(x => x.Name == ActionArguments.HolidaysXmlFileName) ? actionParams.First(x => x.Name == ActionArguments.HolidaysXmlFileName).Value : "Holidays";
                                if (!trdService.ExistHolidaysFile(xmlFileName))
                                {
                                    return new WorkflowResult(false, "En la acción: " + ActionName + ", el valor fichero xml \"" + xmlFileName + "\" no se encuentra en la ruta designada. (Ver key \"holidaysFile\" del appSetting).");
                                }
                                //Calculo de fecha resultante
                                var totalDaysToAdd = trdService.AddDaysWithHolidays(DateTime.Parse(resultField.Value), int.Parse(metadataTrdValue), xmlFileName);
                                var resultfield = CustomFieldService.GetField(ResultDateMetadata.Value);
                                if (resultfield != null)
                                {
                                    staticContent.SetFieldValue(resultfield, totalDaysToAdd.ToString());
                                }
                                staticContent.LocalDate = totalDaysToAdd.ToString();
                            }
                            else
                            {
                                if (string.IsNullOrEmpty(initialDateMetadata?.Value))
                                {
                                    staticContent.LocalDate = metadataValue;
                                }
                                else
                                {
                                    staticContent.LocalDate = resultField.Value.ToString();
                                }
                            }

                        }

                        ContentService.SaveContent(staticContent);

                    }
                }
                catch (Exception)
                {

                    return new WorkflowResult(false, "La acción \"" + ActionName + "\" requiere parámetros obligatorios.");
                }

               
                return new WorkflowResult(true);
            }
            catch (Exception e)
            {
                return new WorkflowResult(false, "En la acción: " + ActionName + ", " + e.Message);
            }
        }

        private string findMetadataValue(StaticContent content, IList<WorkflowActionParam> actionParams, string paramName, out string metadataCode)
        {
            metadataCode = actionParams.First(x => x.Name == paramName).Value;
            var fv = content.GetFieldValue(metadataCode);
            var result = fv.Field.GetFieldRawValue(fv.Value, content);
            return result;
        }

        private string findListMetadataValue(StaticContent content, IList<WorkflowActionParam> actionParams, string paramName, out string metadataCodes)
        {
            var paramValues = actionParams.Where(x => x.Name == paramName);
            var value = "0";
            int result = 0;
            metadataCodes = "";
            foreach (var actionParam in paramValues)
            {
                var paramValue = actionParam.Value;
                if (paramValue.Split('(').Length == 2)
                {
                    metadataCodes = paramValue.Split('(')[0];
                    var valuesDays = paramValue.Split('(')[1].TrimEnd(')');
                    var metadataListValues = new List<string>();
                    foreach (var metadataCode in metadataCodes.Split('#'))
                    {
                        var fv = content.GetFieldValue(metadataCode);
                        if (fv != null && fv.Value != null)
                        {

                            if (fv.Field.MasterList != null)
                            {
                                var listLevel = 1;
                                var currentList = fv.Field.MasterList;

                                foreach (var reference in fv.Value.Split(','))
                                {
                                    if (listLevel == 1)
                                    {
                                        var rootElement = (from e in fv.Field.MasterList.ListElements
                                                           where e.Id == int.Parse(reference)
                                                           select e).FirstOrDefault();

                                        if (rootElement != null)
                                        {
                                            metadataListValues.Add(rootElement.Code);
                                            currentList = rootElement.ChildList;
                                        }
                                    }
                                    else
                                    {
                                        if (!string.IsNullOrEmpty(reference))
                                        {
                                            var element = currentList.ListElements.SingleOrDefault(x => x.Id == int.Parse(reference));

                                            if (element != null)
                                            {
                                                metadataListValues.Add(element.Code);
                                                currentList = element.ChildList;
                                            }
                                        }
                                    }
                                    listLevel++;
                                }
                            }
                            else
                            {
                                metadataListValues.Add(fv.Value);
                            }
                        }
                    }
                    foreach (var valueDay in valuesDays.Split(';'))
                    {
                        if (valueDay.Split('|').Length == 2)
                        {
                            var values = valueDay.Split('|')[0].Split('#');
                            values = values.Where(x => !string.IsNullOrEmpty(x)).ToArray();

                            if (values.All(x => metadataListValues.Contains(x)))
                            {
                                value = valueDay.Split('|')[1];
                                break;
                            }
                        }
                    }
                }
                if (int.TryParse(value, out int intValue)) result += intValue;
            }

            return result.ToString();
        }

        private string findTrdMetadataValue(EntityTypeBase entityType, string entity, IList<WorkflowActionParam> actionParams, string paramName, ITrdService trdService, out string metadataCode)
        {
            metadataCode = actionParams.First(x => x.Name == paramName).Value;
            var result = trdService.GetValueFromTrd(entityType, metadataCode, entity);
            return result;
        }

        public WorkflowResult Validate(WorkflowAction workflowAction)
        {

            WorkflowActionParam workflowResultDate = workflowAction.WorkflowParams.Where(x => x.Name.ToLower() == ActionArguments.WorkflowResultDate.ToLower()).FirstOrDefault();
            WorkflowActionParam initialDateMetadata = workflowAction.WorkflowParams.Where(x => x.Name.ToLower() == ActionArguments.InitialDateMetadata.ToLower()).FirstOrDefault();
            WorkflowActionParam timePeriod = workflowAction.WorkflowParams.Where(x => x.Name.ToLower() == ActionArguments.TimePeriod.ToLower()).FirstOrDefault();
            WorkflowActionParam ResultDateMetadata = workflowAction.WorkflowParams.Where(x => x.Name.ToLower() == ActionArguments.ResultDateMetadata.ToLower()).FirstOrDefault();

            var args = GetArgumentsInfo();
            var mandatoryArgs = args.Where(x => x.MinOccurs > 0);

            var fieldService = ServiceLocator.Current.GetInstance<ICustomFieldService>();



            foreach (var workflowParam in workflowAction.WorkflowParams)
            {
                var arg = args.FirstOrDefault(x => x.Name == workflowParam.Name);
                if (arg != null)
                {

                    if (string.IsNullOrWhiteSpace(workflowParam.Value) && arg.MinOccurs > 0)
                    {
                        if (workflowResultDate.Value == null || initialDateMetadata.Value == null)
                        {
                            return new WorkflowResult(false, "Debe asignarle un valor al parámetro \"" + workflowParam.Name + "\" de la acción \"" + ActionName + "\".");
                        }

                    }

                    if (string.IsNullOrEmpty(workflowResultDate?.Value) && string.IsNullOrEmpty(initialDateMetadata?.Value))
                    {
                        return new WorkflowResult(false, "La acción \"" + ActionName + "\" requiere parámetros obligatorios.");
                    }
                    else if (workflowParam.Name == "metadataInitialDate")
                    {
                        if (arg.FieldType.ToLower() == "metadata" && !fieldService.ExistsField(workflowParam.Value))
                        {
                            return new WorkflowResult(false, "No existe el metadato definido en el parámetro \"" + workflowParam.Name + "\" de la acción \"" + ActionName + "\".");
                        }
                        else
                        {
                            var resultField = CustomFieldService.GetField(workflowParam.Value);
                            var metadatatype = resultField.Type;

                            switch (metadatatype)
                            {
                                case "Int":
                                    if (timePeriod == null)
                                    {
                                        return new WorkflowResult(false, "Es necesario añadir el parametro timePeriod de la acción \"" + ActionName + "\".");
                                    }
                                    break;
                                case "Date":
                                    break;
                                case "AdvancedDate":
                                    break;
                                default:
                                    return new WorkflowResult(false, "Tipo de metadato incorrecto \"" + workflowParam.Name + "\" de la acción \"" + ActionName + "\".");
                                    break;
                            }


                        }
                    }
                    else if (workflowParam.Name == "workflowResultDate")
                    {
                        switch (workflowParam.Value.ToLower())
                        {
                            case "globaldate":
                                break;
                            case "localdate":
                                break;
                            default:
                                return new WorkflowResult(false, "Parametro incorrecto \"" + workflowParam.Name + "\" de la acción \"" + ActionName + "\".");
                                break;
                        }

                    }
                    else if (workflowParam.Name == "timePeriod")
                    {
                        switch (workflowParam.Value.ToLower())
                        {
                            case "days":
                                break;
                            case "months":
                                break;
                            case "years":
                                break;
                            default:
                                return new WorkflowResult(false, "Parametro incorrecto \"" + workflowParam.Name + "\" de la acción \"" + ActionName + "\".");
                                break;
                        }

                    }
                    else if (workflowParam.Name == "metadataResultDate")
                    {
                        if (workflowParam.Value == null)
                        {
                            return new WorkflowResult(false, string.Format("En la acción {0} el parámetro {1} no tiene valor", ActionName, workflowParam.Name));
                           
                        }
                        if (arg.FieldType.ToLower() == "metadata" && !fieldService.ExistsField(workflowParam.Value))
                        {
                            return new WorkflowResult(false, "No existe el metadato definido en el parámetro \"" + workflowParam.Name + "\" de la acción \"" + ActionName + "\".");
                        }
                        else
                        {
                            var resultField = CustomFieldService.GetField(workflowParam.Value);
                            var metadatatype = resultField.Type;
                            switch (metadatatype)
                            {
                                case "Date":
                                    break;
                                case "AdvancedDate":
                                    break;
                                default:
                                    return new WorkflowResult(false, "Tipo de metadato incorrecto \"" + workflowParam.Name + "\" de la acción \"" + ActionName + "\".");
                                    break;
                            }
                        }
                    }
                    else
                    {
                        if (arg.FieldType.ToLower() == "metadata" && !fieldService.ExistsField(workflowParam.Value))
                        {
                            return new WorkflowResult(false, "No existe el metadato definido en el parámetro \"" + workflowParam.Name + "\" de la acción \"" + ActionName + "\".");
                        }
                    }


                    double resultTime;
                    if (arg.Name == ActionArguments.ResultTimeConstant)
                    {

                        if (Double.TryParse(workflowParam.Value, out resultTime) && resultTime >= 0 && resultTime <= 23) continue;
                        return new WorkflowResult(false, "La hora definido en el parámetro \"" + workflowParam.Name + "\" de la acción \"" + ActionName + "\" debe estar en el entre 0 y 23 horas.");

                    }

                }

            }


            return new WorkflowResult(true);
        }

        public string GetDescription()
        {
            return "Calcula la fecha final desde una fecha inicial + plazo + numProrroga*diasPorProrroga, saltandose los días definidos como no validos en un XML situado en Config/Calendars/";
        }

        public string GetDisplayName()
        {
            return "Calcular fecha con festivos";
        }

        public IList<WorkflowArgumentInfo> GetArgumentsInfo()
        {
            var arguments = new List<WorkflowArgumentInfo>
                                {
                                    new WorkflowArgumentInfo(ActionArguments.InitialDateMetadata, "Fecha inicial", "Código del metadato con la fecha inicial desde donde se calculara la fecha final.", 0, 1, "Metadata"),
                                    new WorkflowArgumentInfo(ActionArguments.AmountOfExtensionsMetadata, "Cantidad de prórrogas", "Código del metadato que define la cantidad de prórrogas.", 0, 1, "Metadata"),
                                    new WorkflowArgumentInfo(ActionArguments.DaysOfResponseTimeTrdCode, "Días para calcular la fecha final", "Código del metadato en la TRD que contiene los días que se le sumaran a la fecha inicial.", 0, 1, FieldType.String),
                                    new WorkflowArgumentInfo(ActionArguments.DaysOfResponseTimeListMetadata, "Días para calcular la fecha final", "Código del metadato tipo lista o lista maestra con sus posibles valores mapeados con el numero de días que se le sumaran a la fecha inicial. ej: cod_metadato(valor1|num_dias1;...;valorX|num_diasX)", 0, 1, FieldType.String),
                                    new WorkflowArgumentInfo(ActionArguments.DaysByExtensionTrdCode, "Días de una prórroga", "Código del metadato en la TRD que contiene los días definidos para una prórroga", 0, 1, FieldType.String),
                                    new WorkflowArgumentInfo(ActionArguments.DaysByExtensionConstant, "Días de una prórroga", "Constante que define los días para una prórroga", 0, 1, FieldType.String),
                                    new WorkflowArgumentInfo(ActionArguments.DaysByExtensionListMetadata, "Días de una prórroga", "Código del metadato tipo lista o lista maestra con sus posibles valores mapeados con el numero de días que se le sumaran a la fecha inicial. ej: cod_metadato(valor1|num_dias1;...;valorX|num_diasX)", 0, 1, FieldType.String),
                                    new WorkflowArgumentInfo(ActionArguments.HolidaysXmlFileName, "Calendario de festivo", "Nombre del fichero xml que contiene los festivos en Config/Calendars/", 0, 1, FieldType.String),
                                    new WorkflowArgumentInfo(ActionArguments.ResultDateMetadata, "Fecha final", "Código del metadato para guardar la fecha final (resultante).", 1, 1, "Metadata"),
                                    new WorkflowArgumentInfo(ActionArguments.ResultTimeConstant, "Hora final", "Hora que se asignará a la fecha final calculada", 0, 1, FieldType.String),
                                    new WorkflowArgumentInfo(ActionArguments.WorkflowResultDate, "Campo en la base de datos", "GlobalDate -LocalDate", 1, 1, "Metadata"),
                                    new WorkflowArgumentInfo(ActionArguments.TimePeriod, "Adiccion de dias o años", "GlobalDate -LocalDate", 1, 1, "Metadata"),
                                   
                                };
            return arguments;
        }
        internal class ActionArguments
        {
            public const string InitialDateMetadata = "metadataInitialDate";
            public const string AmountOfExtensionsMetadata = "metadataExtensions";
            public const string DaysOfResponseTimeTrdCode = "metadataTrdDaysOfResponse";
            public const string DaysOfResponseTimeListMetadata = "listmetadataDaysOfResponse";
            public const string DaysByExtensionTrdCode = "metadataTrdDaysByExtension";
            public const string DaysByExtensionConstant = "constantDaysByExtension";
            public const string DaysByExtensionListMetadata = "listmetadataDaysByExtension";
            public const string HolidaysXmlFileName = "calendarFileName";
            public const string ResultDateMetadata = "metadataResultDate";
            public const string ResultTimeConstant = "constantResultTime";
            public const string WorkflowResultDate = "workflowResultDate";
            public const string TimePeriod = "timePeriod";
           
        }


    }
}
