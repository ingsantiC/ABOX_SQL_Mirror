using Adapting.Core.Web.Extensions;
using Microsoft.Web.Mvc;
using NHibernate.Util;

namespace Adapting.Core.Web.Metadata
{
    using System;
    using System.Collections.Generic;
    using System.Text;
    using System.Web.Mvc;
    using System.Web.Mvc.Html;
    using Core.Attributes;
    using Core.Contents;
    using Core.Metadata;
    using Core.Search;
    using FluentNHibernate.Mapping;

    [FieldImpl("Table", Description = "Campo de tipo tabla", Searchable = true)]
    public class TableField : Field
    {
        /*
         * Se utiliza el campo DefaultValue para almacenar la estructura de la tabla.
         * El format a utilizar es:
         * Nombre columna1;Tamaño columna1;Longitud máxima campo1#
         * Nombre columna2;Tamaño columna2;Longitud máxima campo2#
         */

        public override string Type
        {
            get { return "Table"; }
        }

        /// <summary>
        /// Contiene las columnas de la tabla
        /// </summary>
        private List<TextBoxColumn> Columns = new List<TextBoxColumn>();                              

        public override IDictionary<string, string> ValidateDefinition()
        {

            return new Dictionary<string, string>();
        }

        public override string ValidateValue(string attemptedValue)
        {
            if (this.Compulsory && string.IsNullOrEmpty(attemptedValue))
            {
                return "El campo es obligatorio";
            }
            return String.Empty;
        }

        public override object Clone()
        {
            var copy = new TableField();

            return this.CloneValues(copy);
        }

        /// <summary>
        /// Gets or sets the default value que introduce el usuario sin modificar.
        /// </summary>
        /// <value>The default value.</value>
        public override string DefaultValue
        {
            get
            {
                /*Se retorna vacio porque realmente este metadato no tiene valor por defecto, este valor se usa solo para la definición*/
                return "";
            }
            set
            {
                this.RawDefaultValue = StoreValue(value);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="helper"></param>
        /// <param name="field"></param>
        /// <param name="fieldValue">El Value utilizará el carácter ";" para separar columnas y "#" para separar filas</param>
        /// <returns></returns>
        public override MvcHtmlString DrawHtml(HtmlHelper helper, Field field, FieldValue fieldValue, StaticContent content)
        {
            var sb = new StringBuilder();

            // *** Inicio Javascript necesario para que funcione el binding
            // En el submit del formulario...
            sb.Append("<script type=\"text/javascript\">$('#form').submit(function() {");

            // Get number of columns
            sb.Append("var numCols = 0;$.each($(\"input[name^='table" + field.Id + "_" + field.Schema.Id + "Field1_']\"), function(index, item) {numCols = numCols + 1;});");

            // Get total items
            sb.Append("var totalItems = 0;$.each($(\"input[name^='table" + field.Id + "_" + field.Schema.Id + "Field']\"), function(index, item) {totalItems = totalItems + 1;});");

            // Get numRows
            sb.Append("var numRows=0;  if (numCols>0){numRows = totalItems / numCols;}");

            // Obtenemos la información de todos los textbox de la tabla
            sb.Append("var value = \"\";for (row = 1; row < numRows+1; row++) {var rowValue = \"\";var hvalue = false; $.each($(\"input[name^='table" + field.Id + "_" + field.Schema.Id + "Field\" + row + \"_']\"), function(index, item) {rowValue = rowValue + item.value + \";\";if(item.value && (item.value = $.trim(item.value))){ hvalue = true; }}); if(hvalue){value = value + rowValue + \"#\";}}");

            // Guardamos valor en el hidden
            sb.AppendFormat("$(\"#field{0}_{1}\").val(value);", field.Id, field.Schema.Id);

            sb.Append("});");

            sb.Append(string.Format("function AddLine{0}(){{" +
                        "$('#divTableField{0}_{1} > table > tbody').append($(cfield_emptyrow{0}_{1}).val().toString().replace(new RegExp('-rowcount-', 'g'),$('#cfield_rownum{0}_{1}').val()));" +
                        "$('#cfield_rownum{0}_{1}').val(parseInt($('#cfield_rownum{0}_{1}').val(), 10) + 1);" +
                      "}}",field.Id, field.Schema.Id));

           sb.Append(string.Format("function DeleteLine{0}(index){{" +
                            "if(confirm('" + helper.Resource("Messages, MessageToConfirmAction") + "')){{" +
                                "$.each($('#divTableField{0}_{1} > table > tbody > tr:nth-child(' + (index + 1) + ') :input'), function(index, item) {{item.value = \"\";}});" +
                                "$('#divTableField{0}_{1} > table > tbody > tr:nth-child(' + (index + 1) + ')').hide();" +
                            "}}" +
                        "}}", field.Id, field.Schema.Id));
            sb.Append("</script>");
            // *** Fin Javascript ***

            // *** Incio Html de la tabla ***
            sb.AppendFormat("<div id=\"divTableField{0}_{1}\"><table style=\"/ max-width: 76vh; float: left; display: block;\"><tbody style=\"overflow-x: auto; display: block;\">", field.Id, field.Schema.Id);

            sb.Append(DrawTableHeader());

            UrlHelper urlHelper = new UrlHelper(helper.ViewContext.RequestContext);

            var rowCount = 1;
            if (fieldValue != null && !string.IsNullOrEmpty(fieldValue.Value))
            {
                var rows = fieldValue.Value.TrimEnd('#').Split('#');

                // Añadimos las filas      
                foreach (var row in rows)
                {                                                            
                    if (!string.IsNullOrWhiteSpace(row.TrimEnd(';').Trim())) // Significa que hay algún dato en la fila
                    {
                        var currentRow = string.Empty;
                        if (row.EndsWith(";"))
                        {
                            currentRow = row.Substring(0, row.Length - 1);
                        }

                        var values = currentRow.Split(';');

                        sb.Append("<tr>");

                        for (int i = 0; i < Columns.Count; i++)
                        {
                            sb.Append("<td>");

                            var textBoxName = string.Format("table{0}_{1}Field{2}_{3}", field.Id, field.Schema.Id, rowCount, i+1);

                            var value = "";
                            if (i < values.Length)
                            {
                                value = values[i];
                            }

                            sb.Append(helper.TextBox(textBoxName, value,
                                                     new
                                                     {
                                                         Size = Columns[i].Size,
                                                         MaxLength = Columns[i].MaxLength
                                                     }));

                            sb.Append("</td>");
                        }

                        sb.Append("<td>");
                        sb.Append(helper.Image(urlHelper.Content("~/Content/Images/delete.png"),
                            new
                            {
                                alt = helper.Resource("Core, Delete"),
                                onclick = "javascript:DeleteLine" + field.Id + "(" + rowCount + ");"
                            }));
                        sb.Append("</td>");
                        sb.Append("</tr>");
                    }
                    
                    rowCount++;
                }
            }

            // Añado tres filas para valores nuevos
            var colCount2 = 1;
            var emptyRow = "<tr>";
            foreach (var column in Columns)
            {
                if (colCount2 <= Columns.Count)
                {
                    emptyRow += "<td>";
                    emptyRow +=
                        helper.TextBox(
                            string.Format("table{0}_{1}Field-rowcount-_{2}", field.Id, field.Schema.Id, rowCount,
                                colCount2), string.Empty,
                            new
                            {
                                Size = Columns[colCount2 - 1].Size,
                                MaxLength = Columns[colCount2 - 1].MaxLength
                            });
                    emptyRow += "</td>";

                    colCount2++;
                }
            }
            emptyRow += "<td>";
            emptyRow += helper.Image(urlHelper.Content("~/Content/Images/delete.png"),
                new
                {
                    alt = helper.Resource("Core, Delete"),
                    onclick = "javascript:DeleteLine" + field.Id + "(-rowcount-);"
                });
            emptyRow += "</td>";

            emptyRow += "</tr>";
            sb.Append(emptyRow.Replace("-rowcount-", rowCount.ToString()));
            rowCount++;

            sb.Append("</tbody>");

            /*Footer*/
            sb.Append("<tfoot><tr>");
            sb.Append("<td colspan=3 class='tcolumna1'><input type='button' name='anadir' value='añadir línea' onclick='javascript:AddLine" + field.Id + "();return true;'>");
            sb.Append("</tr></tfoot>");
            sb.Append("</table>");

            sb.Append(helper.Hidden("field" + field.Id + "_" + field.Schema.Id, fieldValue.Value ?? string.Empty));
            //Campo que contiene el numero actual de filas que contiene la tabla.
            sb.Append(helper.Hidden("cfield_rownum" + field.Id + "_" + field.Schema.Id, rowCount));
            //Campo que contiene el formato para las nuevas filas (agregar fila).
            sb.Append(helper.Hidden("cfield_emptyrow" + field.Id + "_" + field.Schema.Id, emptyRow));
            sb.Append("</div>");

            return MvcHtmlString.Create(sb.ToString());
        }


        private string DrawTableHeader()
        {
            var sb = new StringBuilder();

            if (!string.IsNullOrEmpty(RawDefaultValue) && (Columns == null || !Columns.Any()))
            {
                var columns = RawDefaultValue.TrimEnd('#').Split('#');

                foreach (var column in columns)
                {
                    var values = column.TrimEnd(';').Split(';');

                    if (values.Length == 3)
                    {
                        var columnName = values[0];
                        
                        int size;
                        int.TryParse(values[1], out size);

                        int maxLength;
                        int.TryParse(values[2], out maxLength);

                        Columns.Add(new TextBoxColumn() { ColumnName = columnName, Size = size, MaxLength = maxLength });
                    }                    
                }
            }

            if (Columns.Count > 0)
            {
                sb.Append("<tr>");
                foreach (var column in Columns)
                {
                    sb.AppendFormat("<td style=\"padding-right: 10px;\"><h6 style=\"display:-moz-box\">{0}</h6></td>", column.ColumnName);
                }
                sb.Append("</tr>");
            }

            return sb.ToString();
        }

        public override MvcHtmlString ViewValue(HtmlHelper helper, string value,StaticContent content)
        {
            if (string.IsNullOrEmpty(value))
            {
                return MvcHtmlString.Empty;
            }

            if (helper.ViewData.Model != null && helper.ViewData.Model.GetType().Name == "SearchFormViewModel")
            {
                return MvcHtmlString.Create(value);
            }

            var sb = new StringBuilder();
            // *** Incio Html de la tabla ***
            sb.Append("<div><table style=\"display: block; overflow-x: auto; float: left; max-width: 76vh;\">");
            
            sb.Append(DrawTableHeader());

            var rows = value.TrimEnd('#').Split('#');

            // Añadimos las filas      
            foreach (var row in rows)
            {
                sb.Append("<tr>");

                var values = row.TrimEnd(';').Split(';');

                for (int i = 0; i < Columns.Count; i++)
                {
                    var val = "";
                    if (i < values.Length)
                    {
                        val = values[i];
                    }

                    sb.AppendFormat("<td style =\"border-bottom: 1px solid #ddd;border-right: 1px solid #ddd;padding: 5px;\">{0}</td>", val);
                }

                sb.Append("</tr>");
            }

            sb.Append("</table></div>");

            return MvcHtmlString.Create(sb.ToString());
        }

        private string DrawStringTableHeader()
        {
            var sb = new StringBuilder();

            if (!string.IsNullOrEmpty(RawDefaultValue) && (Columns == null || !Columns.Any()))
            {
                var columns = RawDefaultValue.TrimEnd('#').Split('#');

                foreach (var column in columns)
                {
                    var values = column.TrimEnd(';').Split(';');

                    if (values.Length == 3)
                    {
                        var columnName = values[0];

                        int size;
                        int.TryParse(values[1], out size);

                        int maxLength;
                        int.TryParse(values[2], out maxLength);

                        Columns.Add(new TextBoxColumn() { ColumnName = columnName, Size = size, MaxLength = maxLength });
                    }
                }
            }

            if (Columns.Count > 0)
            {
                sb.Append("<tr>");
                foreach (var column in Columns)
                {
                    sb.AppendFormat("<td style=\"padding-right: 10px;\"><b>{0}</b></td>", column.ColumnName);
                }
                sb.Append("</tr>");
            }

            return sb.ToString();
        }
        public override string StringValue(HtmlHelper helper, string value, StaticContent content)
        {
            if (string.IsNullOrEmpty(value))
            {
                return string.Empty;
            }

            var sb = new StringBuilder();
            
            sb.Append("<div><table style=\"display: block; overflow-x: auto; float: left; \">");

            sb.Append(DrawStringTableHeader());

            var rows = value.TrimEnd('#').Split('#');

            // Añadimos las filas      
            foreach (var row in rows)
            {
                sb.Append("<tr>");

                var values = row.TrimEnd(';').Split(';');

                for (int i = 0; i < Columns.Count; i++)
                {
                    var val = "";
                    if (i < values.Length)
                    {
                        val = values[i];
                    }

                    sb.AppendFormat("<td style =\"border-bottom: 1px solid #ddd;border-right: 1px solid #ddd;padding: 5px;\">{0}</td>", val);
                }

                sb.Append("</tr>");
            }

            sb.Append("</table></div>");

            return sb.ToString();
        }

        public override MvcHtmlString ViewDefaultValue(HtmlHelper helper, Field field)
        {
            return MvcHtmlString.Create(this.FormatValue(helper, string.Empty));
        }

        public override string GetDefaultValue()
        {
            // Anulamos el valor ya que el campo lo utilizamos con otro fin: definir la estructura de la tabla
            return string.Empty;
        }
    }

    public class TableFieldMap : SubclassMap<TableField>
    {
        public TableFieldMap()
        {
            DiscriminatorValue("Table");
        }
    }

    /// <summary>
    /// Especifica las propiedades del textBox para cada una de las columnas
    /// </summary>
    internal class TextBoxColumn
    {
        /// <summary>
        /// Nombre a visualizar de la columna
        /// </summary>
        public string ColumnName { get; set; }        

        /// <summary>
        /// Tamaño del cuadro de texto
        /// </summary>
        public int Size { get; set; }

        /// <summary>
        /// Longitud máxima del valor del cuadro de texto
        /// </summary>
        public int MaxLength { get; set; }
    }
}
