namespace Adapting.Network.Web.Binders
{
    using System;
    using System.Collections.Generic;
    using System.Diagnostics.Contracts;
    using System.IO;
    using System.Linq;
    using System.Web;
    using System.Web.Mvc;
    using Core.Metadata;
    using Core.Web.Binding;

    public class CustomFieldsModelBinder : IFilteredModelBinder
    {
        public ICustomFieldService CustomFieldService { get; set; }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(IList<FieldValue>));
        }

        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var values = bindingContext.ValueProvider;
            var files = controllerContext.HttpContext.Request.Files;

            var list = new List<FieldValue>();

            var request = controllerContext.HttpContext.Request;
            var keys = request.Form.AllKeys.Union(request.QueryString.AllKeys);

            // Bind de todos los campos variables del formulario (excepto los de tipo fichero)
            foreach (var key in keys)
            {
                if (key.StartsWith("field"))
                {
                    var fieldId = key.Substring(5, key.IndexOf('_') - 5);
                    var schemaId = key.Substring(key.IndexOf('_') + 1, key.Length - key.IndexOf('_') - 1);
                    var field = CustomFieldService.GetField(int.Parse(fieldId));
                    var schema = CustomFieldService.GetSchema(int.Parse(schemaId));

                    Contract.Assert(field != null);
                    Contract.Assert(schema != null);

                    var value = values.GetValue(key);

                    var fieldValue = new FieldValue { Field = field, Value = value == null ? String.Empty : value.AttemptedValue };

                    list.Add(fieldValue);
                }
            }

            // Bind de todos los campos variables de tipo fichero (descargables, imagenes)
            foreach (var fileKey in files.AllKeys)
            {
                if (fileKey.StartsWith("field"))
                {
                    var fieldId = fileKey.Substring(5, fileKey.IndexOf('_') - 5);
                    var schemaId = fileKey.Substring(fileKey.IndexOf('_') + 1, fileKey.Length - fileKey.IndexOf('_') - 1);
                    var field = CustomFieldService.GetField(int.Parse(fieldId));
                    var schema = CustomFieldService.GetSchema(int.Parse(schemaId));

                    string value = string.Empty;

                    HttpPostedFileBase file = files["field" + fieldId + "_" + schemaId];

                    if (file != null && file.ContentLength > 0)
                    {
                        value = Path.GetFileName(file.FileName);
                    }

                    var fieldValue = new FieldValue { Field = field, Value = value ?? String.Empty };

                    list.Add(fieldValue);
                }
            }

            return list;
        }
    }
}
