namespace Adapting.Core.Web.Metadata
{
    using System;
    using System.Collections.Generic;
    using System.Text;
    using System.Web.Mvc;
    using System.Web.Mvc.Html;    
    using Common.Util;
    using Core.Contents;
    using Core.Metadata;
    using Extensions;
    using FluentNHibernate.Mapping;
    using Microsoft.Practices.ServiceLocation;    

    // Descomentar esta línea para tener disponible el tipo flash
    //[FieldImpl(FieldType.Flash, Description = "Campo de tipo flash")]
    public class FlashField : Field
    {
        public override string Type
        {
            get { return FieldType.Flash; }
        }

        public override IDictionary<string, string> ValidateDefinition()
        {
            return new Dictionary<string, string>();
        }

        public override string ValidateValue(string attemptedValue)
        {
            if (this.Compulsory && string.IsNullOrEmpty(attemptedValue))
            {
                return "Seleccione algun archivo.";
            }

            if (string.IsNullOrEmpty(attemptedValue))
            {
                return string.Empty;
            }

            return string.Empty;
        }

        public override object Clone()
        {
            var copy = new FlashField();
            return this.CloneValues(copy);
        }

        public override MvcHtmlString DrawHtml(HtmlHelper helper, Field field, FieldValue fieldValue, StaticContent content)
        {
            var sb = new StringBuilder();

            // value contiene el guid del FileContent asociado
            if (fieldValue.Value.IsGuid())
            {
                var contentService = ServiceLocator.Current.GetInstance<IContentService>();
                var repositoryService = ServiceLocator.Current.GetInstance<IRepositoryService>();

                var file = contentService.GetFile(new Guid(fieldValue.Value));

                if (file != null && repositoryService.ExistFile(FileRepository.CustomFileRepository, file.Id))
                {
                    sb.AppendFormat("<span id=\"{0}\">", file.Id);

                    // Icono del fichero
                    sb.Append(helper.FileImageActionLink(file, "GetFile", "File", new { id = file.Id, repository = FileRepository.CustomFileRepository }) + " ");

                    // Nombre del fichero
                    sb.Append(helper.ActionLink(file.Name, "GetFile", "File", new { id = file.Id, repository = FileRepository.CustomFileRepository }, null));

                    sb.Append("</span>");

                    // Link para eliminar el fichero
                    sb.AppendFormat("<a href=\"/{0}/{1}/{2}\" onclick=\"$.post(this.href); $('#{3}').remove(); $('#deleteLink{3}').remove(); return false;\" id=\"deleteLink{3}\">{4}</a>",
                        "Fields", "DeleteFile", fieldValue.Id, file.Id, " (Borrar fichero)");

                    sb.Append("<br />");
                }
            }

            sb.AppendFormat("<input type=\"file\" id=\"field{0}_{1}\" name=\"field{0}_{1}\" class=\"{2}\" />",
                            field.Id,
                            field.Schema.Id,
                            helper.ViewData.ModelState.ContainsKey("field" + field.Id + "_" + field.Schema.Id)
                                ?
                                    "input-validation-error"
                                : string.Empty);

            return MvcHtmlString.Create(sb.ToString());
        }

        public override string FormatValue(HtmlHelper helper, string value)
        {
            if (helper != null && value.IsGuid())
            {
                var contentService = ServiceLocator.Current.GetInstance<IContentService>();
                var repositoryService = ServiceLocator.Current.GetInstance<IRepositoryService>();

                var file = contentService.GetFile(new Guid(value));

                if (file != null && repositoryService.ExistFile(FileRepository.CustomFileRepository, file.Id))
                {
                    value = helper.FileImageActionLink(file, "GetFile", "File",
                                                                   new
                                                                       {
                                                                           id = file.Id,
                                                                           repository = FileRepository.CustomFileRepository
                                                                       }).ToString();

                    value += " ";

                    value += helper.ActionLink(file.Name, "GetFile", "File", new {id = file.Id, repository = FileRepository.CustomFileRepository}, null) + "<br />";
                }
            }

            return value;
        }
    }

    public class FlashFieldMap : SubclassMap<FlashField>
    {
        public FlashFieldMap()
        {
            DiscriminatorValue("Flash");
        }
    }
}