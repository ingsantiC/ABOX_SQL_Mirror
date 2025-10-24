using Adapting.Core.Contents;

namespace Adapting.Core.Web.Helpers
{
    using System.Collections.Generic;
    using System.Globalization;
    using System.Linq;
    using System.Web;
    using System.Web.Mvc;
    using Common.Interfaces;
    using Common.Util;
    using Core.Metadata;
    using Metadata;
    using NHibernate.Validator.Engine;
    using Settings;

    public static class ValidationHelpers
    {
        public static void ToModelState(this InvalidValue[] values, ModelStateDictionary state)
        {
            if (values.Any())
            {
                foreach (var value in values)
                {
                    state.AddModelError(value.PropertyName, value.Message);
                }
            }
        }

        public static void ToModelState(this IList<IInvalidValueInfo> values, ModelStateDictionary state)
        {

            if (values !=null && values.Any())
            {
                foreach (var value in values)
                {
                    state.AddModelError(value.PropertyName, value.Message);
                }
            }
        }

        public static void ValidateCustomField(FieldValue fieldValue, ModelStateDictionary modelState)
        {
            ValidateCustomField(fieldValue, fieldValue.Field.Schema, fieldValue.Field, modelState);
        }

        public static void ValidateCustomField(FieldValue fieldValue, Schema schema, Field field,
            ModelStateDictionary modelState)
        {
            ValidateCustomField(fieldValue, fieldValue.Field.Schema, fieldValue.Field, modelState, null);
        }

        public static void ValidateCustomField(FieldValue fieldValue, Schema schema, Field field, ModelStateDictionary modelState, StaticContent sc)
        {
            string value = fieldValue.Value ?? string.Empty;
            var result = field.ValidateValue(value, sc);

            if (!string.IsNullOrEmpty(result))
            {
                modelState.AddModelError("field" + field.Id + "_" + schema.Id, result);
                modelState.SetModelValue("field" + field.Id + "_" + schema.Id, new ValueProviderResult(value, value, CultureInfo.CurrentCulture));
            }
        }

        public static void ValidateCustomField(FieldValue fieldValue, ModelStateDictionary modelState, HttpPostedFileBase file)
        {
            if (fieldValue.Field == null) return;

            var field = fieldValue.Field;
            var schema = field.Schema;

            string value = fieldValue.Value ?? string.Empty;
            var result = field.ValidateValue(value);

            if (!string.IsNullOrEmpty(result))
            {
                modelState.AddModelError("field" + field.Id + "_" + schema.Id, result);
                modelState.SetModelValue("field" + field.Id + "_" + schema.Id, new ValueProviderResult(value, value, CultureInfo.CurrentCulture));
            }

            if (file == null) return;

            var contentLength = file.ContentLength;

            // SE BUSCA EL MIMETYPE DESDE LOS BYTES CON LA DLL URLMON.DLL DE IE
            // POR EL MOMENTO SOLO RECONOCE 26 TIPOS DIFERENTES DE MIMETYPES DOCUMENTADOS AQUI:
            // http://msdn.microsoft.com/en-us/library/ms775147%28VS.85%29.aspx#Known_MimeTypes
            string mimetype = MimeHelper.getMimeFromFile(file.InputStream);

            if (string.IsNullOrEmpty(mimetype))
            {
                // SE BUSCA EL MIMETYPE DESDE EL .NET FRAMEWORK DESAFORTUNADAMENTE ES PRIVADA ANTES DE LA VERSION 4.5 POR ESO SE DEBE INVOCAR DESDE EL ENSAMBLADOR
                // CUANDO SE ACTUALICE A LA VERSION 4.5 SERA PUBLICA Y SE USA DIRECTAMENTE MimeMapping
                mimetype = MimeMappingStealer.GetMimeMapping(file.FileName);
                if (string.IsNullOrEmpty(mimetype))
                {
                    // SE BUSCA EL MIMETYPE CON LA EXTENSION DEL ARCHIVO DESDE UNA MATRIZ ESTATICA QUE RELACIONA CADA EXTENSIÓN CON SU MIMETYPE
                    mimetype = MimeHelper.MimeType(file.FileName);
                }
            }

            if (!string.IsNullOrEmpty(mimetype))
            {
                if (field.Type == FieldType.File)
                {
                    if (contentLength > GlobalSettings.Current.MaxFileSize)
                    {
                        modelState.AddModelError("field" + field.Id + "_" + schema.Id, "El tamaño del fichero es superior al permitido");
                    }
                    else
                    {
                        // Validamos extensión del archivo
                        if (!Common.Validation.ValidationHelpers.IsSupportedExtension(file.FileName, GlobalSettings.Current.SupportedExtensions))
                        {
                            modelState.AddModelError("field" + field.Id + "_" + schema.Id, "Tipo de archivo no válido");
                        }

                        string[] notSupportedMimeTypes = GlobalSettings.Current.NotSupportedMimeTypes;

                        if (!Common.Validation.ValidationHelpers.IsSupportedMimeType(mimetype, notSupportedMimeTypes))
                        {
                            modelState.AddModelError("field" + field.Id + "_" + schema.Id, "Tipo de archivo no válido");
                        }
                    }

                }
                else if (field.Type == FieldType.Image)
                {

                    if (contentLength > GlobalSettings.Current.MaxFileSize)
                    {
                        modelState.AddModelError("field" + field.Id + "_" + schema.Id, "El tamaño del fichero es superior al permitido");
                    }
                    else
                    {
                        // Validamos extensión del archivo
                        if (!Common.Validation.ValidationHelpers.IsSupportedExtension(file.FileName, GlobalSettings.Current.SupportedImageExtensions))
                        {
                            modelState.AddModelError("field" + field.Id + "_" + schema.Id, "Tipo de archivo no válido");
                        }

                        string[] notSupportedMimeTypes = GlobalSettings.Current.NotSupportedMimeTypes;

                        if (!Common.Validation.ValidationHelpers.IsSupportedMimeType(mimetype, notSupportedMimeTypes))
                        {
                            modelState.AddModelError("field" + field.Id + "_" + schema.Id, "Tipo de archivo no válido");
                        }
                    }
                }
                else if (field.Type == FieldType.Video)
                {
                    if (contentLength > GlobalSettings.Current.MaxFileSize)
                    {
                        modelState.AddModelError("field" + field.Id + "_" + schema.Id, "El tamaño del fichero es superior al permitido");
                    }
                    else
                    {
                        // Validamos extensión del archivo
                        if (!Common.Validation.ValidationHelpers.IsSupportedExtension(file.FileName, GlobalSettings.Current.SupportedMediaExtensions))
                        {
                            modelState.AddModelError("field" + field.Id + "_" + schema.Id, "Tipo de archivo no válido");
                        }

                        string[] notSupportedMimeTypes = GlobalSettings.Current.NotSupportedMimeTypes;

                        if (!Common.Validation.ValidationHelpers.IsSupportedMimeType(mimetype, notSupportedMimeTypes))
                        {
                            modelState.AddModelError("field" + field.Id + "_" + schema.Id, "Tipo de archivo no válido");
                        }
                    }

                }
                else if (field.Type == FieldType.Flash)
                {

                    if (contentLength > GlobalSettings.Current.MaxFileSize)
                    {
                        modelState.AddModelError("field" + field.Id + "_" + schema.Id, "El tamaño del fichero es superior al permitido");
                    }
                    else
                    {
                        // Validamos extensión del archivo
                        if (!Common.Validation.ValidationHelpers.IsSupportedExtension(file.FileName, GlobalSettings.Current.SupportedMediaExtensions))
                        {
                            modelState.AddModelError("field" + field.Id + "_" + schema.Id, "Tipo de archivo no válido");
                        }

                        string[] notSupportedMimeTypes = GlobalSettings.Current.NotSupportedMimeTypes;

                        if (!Common.Validation.ValidationHelpers.IsSupportedMimeType(mimetype, notSupportedMimeTypes))
                        {
                            modelState.AddModelError("field" + field.Id + "_" + schema.Id, "Tipo de archivo no válido");
                        }
                    }
                }
                else
                {
                    //Para ningun caso
                }
            }

            // Validamos nombre del fichero
            if (!file.FileName.IsValidFileName())
            {
                modelState.AddModelError("field" + field.Id + "_" + schema.Id, "Nombre de archivo no válido");
            }
        }
    }
}