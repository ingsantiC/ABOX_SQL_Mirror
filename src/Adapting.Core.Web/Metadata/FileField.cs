namespace Adapting.Core.Web.Metadata
{
    using System;
    using System.Collections.Generic;
    using System.Text;
    using System.Web.Mvc;
    using System.Web.Mvc.Html;
    using Core.Attributes;
    using Common.Util;
    using Core.Contents;
    using Core.Metadata;
    using Extensions;
    using FluentNHibernate.Mapping;
    using Helpers;
    using Microsoft.Practices.ServiceLocation;
    

    [FieldImpl("File", Description = "Campo de tipo fichero")]
    public class FileField : Field
    {
        public override string Type
        {
            get { return FieldType.File; }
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
            var copy = new FileField();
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
                    sb.Append(helper.FileImageActionLink(file, "GetFile", "File", new { area="Network", id = file.Id, repository = FileRepository.CustomFileRepository }) + " ");

                    // Nombre del fichero
                    sb.Append(helper.ActionLink(file.Name, "GetFile", "File", new { area = "Network", id = file.Id, repository = FileRepository.CustomFileRepository }, null));

                    sb.Append("</span>");

                    // Link para eliminar el fichero
                    sb.Append(ImageHelper.ImageDeleteLink(helper, file.Id, FileRepository.CustomFileRepository, "Fields", "DeleteFile", fieldValue.Id.ToString(), " (" + helper.Resource("Network, Delete") + ")", "Network"));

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

        public override MvcHtmlString ViewValue(HtmlHelper helper, string value, StaticContent content)
        {
            if (string.IsNullOrEmpty(value))
            {
                return MvcHtmlString.Empty;
            }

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
                                                                       area = "Network",
                                                                       id = file.Id,
                                                                       repository = FileRepository.CustomFileRepository
                                                                   }).ToString();

                    value += " ";

                    value += helper.ActionLink(file.Name, "GetFile", "File", new { area="Network", id = file.Id, repository = FileRepository.CustomFileRepository }, null) + "<br />";
                }
            }

            return MvcHtmlString.Create(value);
        }
    }

    public class FileFieldMap : SubclassMap<FileField>
    {
        public FileFieldMap()
        {
            DiscriminatorValue("File");
        }
    }
}