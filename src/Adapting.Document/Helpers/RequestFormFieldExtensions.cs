using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace Adapting.Document.Helpers
{
    public static class RequestFormFieldExtensions
    {
        public static IList<string> TypesOfField()
        {
            return new[] { "DropDownList", "Text", "TextArea", "Radio", "Date", "RelationList", "DateSync", "Hide"/*"Email", "Number"*/ };
        }

        /// <summary>
        /// {0} = ID Field
        /// </summary>
        public static string ProviderFieldConstant = "rqvalue{0}";

        private const string valueTemplate = "<div id='{0}' style=\"display: flex;\"><input type=\"hidden\" name=\"Value_ID_\" value=\"\"><div id=\"Design{0}\" style=\"float: left;\"><div id='Result{0}'></div><div id='Edit{0}'><textarea rows=\"5\" cols=\"100\" id='textarea_ID_'></textarea></div></div><div id=\"Config{0}\"></div></div>";

        public static string GetHtmlToRender(string value)
        {
            if (!string.IsNullOrWhiteSpace(value))
                return value.Replace("\"", "\\\"").Replace("</script>", "<\\/script>").Replace("\n", "\\n");
            return value;
        }

        public static string GetHtmlToRenderWithoutbl(string value)
        {
            if (!string.IsNullOrWhiteSpace(value))
            {
                value = Regex.Replace(value, @"\s+", " ");
                return value.Replace("\"", "\\\"").Replace("</script>", "<\\/script>").Replace("\n", "\\n");
            }
            return value;
        }

        public static string GetHtmlResult(string type, string id, string value, out bool hasDataBox)
        {
            if (TypesOfField().Any(x => string.Equals(x, type, StringComparison.InvariantCultureIgnoreCase)))
            {
                if(string.Equals(type,"DropDownList", StringComparison.InvariantCultureIgnoreCase))
                {
                    var rf = new RequestFormFieldDropDownList(id, value);
                    hasDataBox = rf.HasDataBox();
                    return rf.GetHtmlResult(false);
                }
                if (string.Equals(type, "Text", StringComparison.InvariantCultureIgnoreCase))
                {
                    var rf = new RequestFormFieldText(id, value);
                    hasDataBox = rf.HasDataBox();
                    return rf.GetHtmlResult(false);
                }
                if (string.Equals(type, "Date", StringComparison.InvariantCultureIgnoreCase))
                {
                    var rf = new RequestFormFieldDate(id, value);
                    hasDataBox = rf.HasDataBox();
                    return rf.GetHtmlResult(false);
                }
                if (string.Equals(type, "Radio", StringComparison.InvariantCultureIgnoreCase))
                {
                    var rf = new RequestFormFieldRadio(id, value);
                    hasDataBox = rf.HasDataBox();
                    return rf.GetHtmlResult(false);
                }
                if (string.Equals(type, "TextArea", StringComparison.InvariantCultureIgnoreCase))
                {
                    var rf = new RequestFormFieldTextArea(id, value);
                    hasDataBox = rf.HasDataBox();
                    return rf.GetHtmlResult(false);
                }
                if (string.Equals(type, "RelationList", StringComparison.InvariantCultureIgnoreCase))
                {
                    var rf = new RequestFormFieldDropDownListCascading(id, value);
                    hasDataBox = rf.HasDataBox();
                    return rf.GetHtmlResult(false);
                }
                if (string.Equals(type, "DateSync", StringComparison.InvariantCultureIgnoreCase))
                {
                    var rf = new RequestFormFieldDateSync(id, value);
                    hasDataBox = rf.HasDataBox();
                    return rf.GetHtmlResult(false);
                }
                if (string.Equals(type, "Hide", StringComparison.InvariantCultureIgnoreCase))
                {
                    var rf = new RequestFormFieldHidden(id, value);
                    hasDataBox = rf.HasDataBox();
                    return rf.GetHtmlResult(false);
                }
            }
            hasDataBox = false;
            return string.Empty;
        }

        public class RequestFormFieldType
        {

            public virtual bool HasDataBox()
            {
                return false;
            }

            /// <summary>
            /// {0} = HtmlIdValueInput(ProviderFieldConstant)
            /// {1} = Script Events
            /// {2} = Own scripts
            /// </summary>

            /// <summary>
            /// {0} = HtmlIdValueInput(ProviderFieldConstant)
            /// {1} = Script Events
            /// </summary>
            private const string DepedencesScriptTemplate =
                "$(\"#{0}\").off().on(\"change\", function () {{" +
                "switch($(this).val()) {{" +
                "{1}" +
                //TEST"default : alert(\"Evento del value: {0} - \" + $(this).val()); break;" +
                "}}" +
                "}});";

            /// <summary>
            /// {0} = DependencesScriptTemplate
            /// {1} = Own scripts
            /// </summary>
            private const string HeadScriptTemplate =
                "<script type=\"text/javascript\">" +
                "{0}" +
                "{1}" +
                "</script>";


            private const string DependenceRowTemplate = "case \"{0}\": {1} break;";


            public Dictionary<string, string> FieldsToHideBySelection = new Dictionary<string, string>();
            public List<string> UniverseOfDependencies = new List<string>();

            public string Html;
            public string Script;

            public string FieldId;
            public string HtmlId;


            public string GetHtmlResult(bool isDesign)
            {
                var result = "";
                result += GetScriptDependencies(isDesign);
                result += Html;
                return result;
            }

            public string GetScriptDependencies(bool isDesign)
            {
                InicializeDependencies();
                StringBuilder sb = new StringBuilder();
                StringBuilder sbHideAll = new StringBuilder();
                var hideAllIsFill = false;
                foreach (var key in FieldsToHideBySelection.Keys)
                {
                    StringBuilder sbRow = new StringBuilder();
                    if(!isDesign)
                    { 
                        foreach (var fieldid in UniverseOfDependencies)
                        {
                            if (!hideAllIsFill)
                            {
                                sbHideAll.Append(GetHideFunction(fieldid, true));
                            }
                            sbRow.Append(GetHideFunction(fieldid, FieldsToHideBySelection[key].Split(',').Contains(fieldid)));
                        }
                        hideAllIsFill = true;
                    }
                    else
                    {
                        sbRow.Append("alert(\"Campos a ocultar: " + FieldsToHideBySelection[key] + "\");");
                    }
                    sb.Append(string.Format(DependenceRowTemplate, key, sbRow));
                }

                sb.Append(string.Format("default : {0} break;", sbHideAll));
                
                var dependence = !string.IsNullOrWhiteSpace(sb.ToString()) ? string.Format(DepedencesScriptTemplate,
                    string.Format(ProviderFieldConstant, FieldId), sb) : "";

                return string.Format(HeadScriptTemplate, dependence, Script);
            }

            private string GetHideFunction(string id, bool hide)
            {
                if (hide)
                {
                    return "HideField(\"" + string.Format(ProviderFieldConstant, id) + "\",\"" + id + "\");";
                }
                return "ShowField(\"" + string.Format(ProviderFieldConstant, id) + "\",\"" + id + "\");";
            }

            public void InicializeDependencies()
            {
                if (FieldsToHideBySelection.Any())
                {
                    foreach (var fieldArray in FieldsToHideBySelection.Values)
                    {
                        if (!string.IsNullOrWhiteSpace(fieldArray))
                        {
                            var fields = fieldArray.Split(',');
                            foreach (var fieldId in fields)
                            {
                                if (!UniverseOfDependencies.Contains(fieldId))
                                {
                                    UniverseOfDependencies.Add(fieldId);
                                }
                            }
                        }
                    }
                }
            }
        }

        public class RequestFormFieldText : RequestFormFieldType
        {

            public override bool HasDataBox()
            {
                return false;
            }

            public RequestFormFieldText(string id, string value)
            {
                FieldId = id;
                HtmlId = "text{0}";
                Script = "$(\"#" + string.Format(HtmlId, FieldId) + "\").on(\"blur\", function () {" +
                         "$(\"#" + string.Format(ProviderFieldConstant, FieldId) + "\").val($(this).val()).change();" +
                    //"alert(\"Testeando-ando: " + string.Format(ProviderFieldConstant, FieldId) + " - \" + $(this).val());" +
                         "});";

                Initialize(value);
            }

            /// <summary>
            /// {0} = ID
            /// </summary>
            private string Template =
                "<input id=\"text{0}\" name=\"text{0}\" maxlength=\"255\" size=\"60\" value=\"\" type=\"text\" >";

            /// <summary>
            /// Obtiene el html para este campo
            /// </summary>
            /// <param name="value">ValorAMostrar(ValorAGuadar)[RestriccionesSeparadasPorComas]</param>
            /// <returns></returns>
            public void Initialize(string value)
            {
                Html = string.Format(Template, FieldId);
            }

        }

        public class RequestFormFieldDate : RequestFormFieldType
        {

            public override bool HasDataBox()
            {
                return false;
            }

            public RequestFormFieldDate(string id, string value)
            {
                FieldId = id;
                HtmlId = "date{0}";
                Script = "$(\"#" + string.Format(HtmlId, FieldId) + "\").on(\"change\", function () {" +
                         "$(\"#" + string.Format(ProviderFieldConstant, FieldId) + "\").val($(this).val()).change();" +
                    //"alert(\"Testeando-ando: " + string.Format(ProviderFieldConstant, FieldId) + " - \" + $(this).val());" +
                         "});";

                Initialize(value);
            }

            /// <summary>
            /// {0} = ID
            /// </summary>
            private string Template =
                "<input id=\"date{0}\" name=\"text{0}\" maxlength=\"255\" size=\"60\" value=\"\" type=\"date\" >";

            /// <summary>
            /// Obtiene el html para este campo
            /// </summary>
            /// <param name="value">ValorAMostrar(ValorAGuadar)[RestriccionesSeparadasPorComas]</param>
            /// <returns></returns>
            public void Initialize(string value)
            {
                Html = string.Format(Template, FieldId);
            }

        }

        public class RequestFormFieldTextArea : RequestFormFieldType
        {

            public override bool HasDataBox()
            {
                return false;
            }

            public RequestFormFieldTextArea(string id, string value)
            {
                FieldId = id;
                HtmlId = "textarea{0}";
                Script = "$(\"#" + string.Format(HtmlId, FieldId) + "\").on(\"blur\", function () {" +
                         "$(\"#" + string.Format(ProviderFieldConstant, FieldId) + "\").val($(this).val()).change();" +
                    //"alert(\"Testeando-ando: " + string.Format(ProviderFieldConstant, FieldId) + " - \" + $(this).val());" +
                         "});";

                Initialize(value);
            }

            /// <summary>
            /// {0} = ID
            /// </summary>
            private string Template =
                "<textarea id=\"textarea{0}\" name=\"textarea{0}\" rows=\"6\" cols=\"100\"></textarea>";

            /// <summary>
            /// Obtiene el html para este campo
            /// </summary>
            /// <param name="value">ValorAMostrar(ValorAGuadar)[RestriccionesSeparadasPorComas]</param>
            /// <returns></returns>
            public void Initialize(string value)
            {
                Html = string.Format(Template, FieldId);
            }

        }

        public class RequestFormFieldDropDownList : RequestFormFieldType
        {

            public override bool HasDataBox()
            {
                return true;
            }

            public RequestFormFieldDropDownList(string id, string value)
            {
                FieldId = id;
                HtmlId = "dropdown{0}";
                Script = "$(\"select#" + string.Format(HtmlId, FieldId) + "\").on(\"change\", function () {" +
                         "$(\"#" + string.Format(ProviderFieldConstant, FieldId) + "\").val($(this).val()).change();" +
                         //"alert(\"Testeando-ando: " + string.Format(ProviderFieldConstant, FieldId) + " - \" + $(this).val());" +
                         "});";

                Initialize(value);
            }

            /// <summary>
            /// {0} = ID
            /// {1} = ComboBox Options
            /// </summary>
            private string Template =
                "<select id=\"dropdown{0}\" name=\"dropdown{0} \"><option value=\"\">Seleccione...</option>" +
                    "{1}" +
                "</select>";

            /// <summary>
            /// {0} = Row Code
            /// {1} = Row Value To Display
            /// </summary>
            private const string RowTemplate = "<option value=\"{0}\">{1}</option>\n";

            /// <summary>
            /// Obtiene el html para este campo
            /// </summary>
            /// <param name="value">ValorAMostrar(ValorAGuadar)[RestriccionesSeparadasPorComas]</param>
            /// <returns></returns>
            public void Initialize(string value)
            {
                var delimiterValueToSave = new[] {'(', ')'};
                var delimiterRestrictions = new[] {'[', ']'};

                if (!string.IsNullOrWhiteSpace(value))
                {
                    StringBuilder rows = new StringBuilder();
                    
                    var filas = value.Split('\n');
                    foreach (var fila in filas)
                    {
                        var valueToShow = fila.Split(new[] { delimiterValueToSave[0], delimiterRestrictions[0] })[0];
                        var valueToSave = valueToShow;
                        var restrictions = "";

                        if (fila.Contains(delimiterValueToSave[0]))
                        {
                            valueToSave = fila.Split(delimiterValueToSave[0], delimiterValueToSave[1])[1];
                        }

                        if (fila.Contains(delimiterRestrictions[0]))
                        {
                            restrictions = fila.Split(delimiterRestrictions[0], delimiterRestrictions[1])[1];
                        }

                        if (!string.IsNullOrWhiteSpace(valueToShow))
                        {
                            rows.Append(string.Format(RowTemplate, valueToSave, valueToShow));

                                FieldsToHideBySelection.Add(valueToSave,restrictions);

                        }
                    }
                    Html = string.Format(Template, FieldId, rows);
                }
            }

        }

        public class RequestFormFieldRadio : RequestFormFieldType
        {

            public override bool HasDataBox()
            {
                return true;
            }

            public RequestFormFieldRadio(string id, string value)
            {
                FieldId = id;
                HtmlId = "radio{0}";
                Script = "$(\"input:radio[name=" + string.Format(HtmlId, FieldId) + "]\").on(\"change\", function () {" +
                         "$(\"#" + string.Format(ProviderFieldConstant, FieldId) + "\").val($(this).val()).change();" +
                    //"alert(\"Testeando-ando: " + string.Format(ProviderFieldConstant, FieldId) + " - \" + $(this).val());" +
                         "});";

                Initialize(value);
            }

            /// <summary>
            /// {0} = Radio Options
            /// </summary>
            private string Template =
                "<table><tr>" +
                    "{0}" +
                "</tr></table>";

            /// <summary>
            /// {0} = ID
            /// {1} = Row Code
            /// {2} = Row Value To Display
            /// </summary>
            private const string RowTemplate = "<td><input type=\"radio\" name=\"{0}\" value=\"{1}\"/><label>{2}</label></td>\n";

            /// <summary>
            /// Obtiene el html para este campo
            /// </summary>
            /// <param name="value">ValorAMostrar(ValorAGuadar)[RestriccionesSeparadasPorComas]</param>
            /// <returns></returns>
            public void Initialize(string value)
            {
                var delimiterValueToSave = new[] { '(', ')' };
                var delimiterRestrictions = new[] { '[', ']' };

                if (!string.IsNullOrWhiteSpace(value))
                {
                    StringBuilder rows = new StringBuilder();

                    var filas = value.Split('\n');
                    foreach (var fila in filas)
                    {
                        var valueToShow = fila.Split(new[] { delimiterValueToSave[0], delimiterRestrictions[0] })[0];
                        var valueToSave = valueToShow;
                        var restrictions = "";

                        if (fila.Contains(delimiterValueToSave[0]))
                        {
                            valueToSave = fila.Split(delimiterValueToSave[0], delimiterValueToSave[1])[1];
                        }

                        if (fila.Contains(delimiterRestrictions[0]))
                        {
                            restrictions = fila.Split(delimiterRestrictions[0], delimiterRestrictions[1])[1];
                        }

                        if (!string.IsNullOrWhiteSpace(valueToShow))
                        {
                            rows.Append(string.Format(RowTemplate, string.Format(HtmlId, FieldId), valueToSave, valueToShow));

                            FieldsToHideBySelection.Add(valueToSave, restrictions);
                        }
                    }
                    Html = string.Format(Template, rows);
                }
            }

        }

        public class RequestFormFieldDropDownListCascading : RequestFormFieldType
        {

            public override bool HasDataBox()
            {
                return true;
            }

            public RequestFormFieldDropDownListCascading(string id, string value)
            {
                FieldId = id;
                HtmlId = "dropdowncascading{0}";
                Initialize(value);
            }

            /// <summary>
            /// {0} = Id
            /// {1} = FieldId
            /// {2} = FieldName1
            /// {3} = FieldName2
            /// </summary>
            private string HtmlTemplate = "<div class=\"cascading\">" +
                                            "<div>" +
							                    "<span class=\"txtcascading\">{2}</span>" +
                                                "<input id=\"control{0}\" type=\"text\" />" +
                                            "</div>" +
                                            "<div>" +
							                    "<span class=\"txtcascading\">{3}</span>" +
                                                "<input id=\"{1}\" type=\"text\" />" +
                                            "</div> " +
                                        "</div>";


            /// <summary>
            /// {0} = Id
            /// {1} = FieldId
            /// {2} = ProviderId
            /// {3} = ParentsRows
            /// {4} = ChildRows
            /// </summary>
            private const string ScriptTemplate = "$(\"#control{0}\").ejDropDownList({{" +
                                                  "height: 25," +
                                                  "showRoundedCorner: true," +
                                                  "dataSource: [{3}]," +
                                                  "fields: {{ text: \"text\", value: \"parentId\"}}," +
                                                  "cascadeTo: \"{1}\"" +
                                                  "}});" +
                                                  "$(\"#{1}\").ejDropDownList({{" +
                                                  "height: 25," +
                                                  "showRoundedCorner: true," +
                                                  "dataSource: [{4}]," +
                                                  "enabled: false," +
                                                  "select: function(args) {{" +
                                                    //"alert(args.value);" +
                                                    "$(\"#{2}\").val(args.value).change();" +
                                                  "}}" +
                                                  "}});";
           
            /// <summary>
            /// {0} = Row Code
            /// {1} = ParentCode
            /// {2} = Row Value To Display
            /// </summary>
            private const string RowScriptTemplate = "{{value: \"{0}\", parentId: \"{1}\", text: \"{2}\"}}";

            /// <summary>
            /// Obtiene el html para este campo
            /// </summary>
            /// <param name="value">ValorAMostrar(ValorAGuadar)[RestriccionesSeparadasPorComas]</param>
            /// <returns></returns>
            public void Initialize(string value)
            {
                var namefield1 = "";
                var namefield2 = "";

                var delimiterValueToSave = new[] { '(', ')' };
                var delimiterRestrictions = new[] { '[', ']' };
                var delimiterParents = new[] { '{', '}' };

                if (!string.IsNullOrWhiteSpace(value))
                {
                    StringBuilder rowParents = new StringBuilder();
                    StringBuilder rowChilds = new StringBuilder();
                    var delimiterP = "";
                    var delimiterR = "";

                    var filas = value.Split('\n');
                    foreach (var fila in filas)
                    {
                        //Se obtienen los nombres a mostrar de los dropdownlist
                        if (fila.StartsWith("n="))
                        {
                            if (string.IsNullOrWhiteSpace(namefield1))
                            {
                                namefield1 = fila.Replace("n=", "");
                            }
                            else
                            {
                                if (string.IsNullOrWhiteSpace(namefield2))
                                {
                                    namefield2 =  fila.Replace("n=", "");
                                }
                            }
                            continue;
                        }

                        var valueToShow = fila.Split(new[] { delimiterValueToSave[0], delimiterRestrictions[0], delimiterParents[0] })[0];
                        var valueToSave = valueToShow;
                        var restrictions = "";
                        var parentcode = "";

                        if (fila.Contains(delimiterValueToSave[0]))
                        {
                            valueToSave = fila.Split(delimiterValueToSave[0], delimiterValueToSave[1])[1];
                        }

                        if (fila.Contains(delimiterRestrictions[0]))
                        {
                            restrictions = fila.Split(delimiterRestrictions[0], delimiterRestrictions[1])[1];
                        }

                        if (fila.Contains(delimiterParents[0]))
                        {
                            parentcode = fila.Split(delimiterParents[0], delimiterParents[1])[1];
                        }

                        if (!string.IsNullOrWhiteSpace(valueToShow))
                        {
                            //Es Padre
                            if (string.IsNullOrWhiteSpace(parentcode))
                            {
                                rowParents.Append(delimiterP);
                                rowParents.Append(string.Format(RowScriptTemplate, valueToSave, valueToSave, valueToShow));
                                delimiterP = ",";
                            }
                            else
                            {
                                rowChilds.Append(delimiterR);
                                rowChilds.Append(string.Format(RowScriptTemplate, valueToSave, parentcode, valueToShow));
                                FieldsToHideBySelection.Add(valueToSave, restrictions);
                                delimiterR = ",";
                            }
                        }
                    }

                    Script = string.Format(ScriptTemplate, FieldId, string.Format(HtmlId, FieldId), string.Format(ProviderFieldConstant, FieldId), rowParents, rowChilds) + Script;
                    Html = string.Format(HtmlTemplate, FieldId, string.Format(HtmlId, FieldId), namefield1, namefield2);
                }
            }

        }

        public class RequestFormFieldDateSync : RequestFormFieldType
        {

            public override bool HasDataBox()
            {
                return false;
            }

            public RequestFormFieldDateSync(string id, string value)
            {
                FieldId = id;
                HtmlId = "datesync{0}";
                Script = "$(\"#" + string.Format(HtmlId, FieldId) +
                         "\").ejDatePicker({width:\"250\", locale: \"es-ES\", value: new Date(), watermarkText: \"Seleccione una fecha\", buttonText: \"Hoy\", change: function(args){" +
                         "$(\"#" + string.Format(ProviderFieldConstant, FieldId) + "\").val(args.value).change();" +
                    //"alert(\"Testeando-ando: " + string.Format(ProviderFieldConstant, FieldId) + " - \" + args.value);" +
                         "}});";

                Initialize(value);
            }

            /// <summary>
            /// {0} = ID
            /// </summary>
            private string Template =
                "<input id=\"datesync{0}\" name=\"date{0}\" size=\"60\" type=\"text\" >";

            /// <summary>
            /// Obtiene el html para este campo
            /// </summary>
            /// <param name="value">ValorAMostrar(ValorAGuadar)[RestriccionesSeparadasPorComas]</param>
            /// <returns></returns>
            public void Initialize(string value)
            {
                Html = string.Format(Template, FieldId);
            }

        }

        public class RequestFormFieldHidden : RequestFormFieldType
        {

            public override bool HasDataBox()
            {
                return true;
            }

            public RequestFormFieldHidden(string id, string value)
            {
                FieldId = id;
                Html = "";
                Script = "$(\"#" + string.Format(ProviderFieldConstant, FieldId) + "\").val(\"" + value + "\").change();";
            }

        }
    }
}
