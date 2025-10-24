namespace Adapting.Core.Web.Metadata
{
    using System;
    using System.Collections.Generic;
    using System.Text;
    using System.Web.Mvc;

    using Adapting.Core.Web.Settings;

    using Core.Attributes;
    using Common.Util;
    using Core.Contents;
    using Core.Metadata;
    using Extensions;
    using FluentNHibernate.Mapping;
    using Helpers;
    using Microsoft.Practices.ServiceLocation;

    [FieldImpl("Image", Description = "Campo de tipo imagen")]
    public class ImageField : Field
    {
        public override string Type
        {
            get { return FieldType.Image; }
        }

        public virtual int? Width
        {
            get
            {
                int value;

                if (!string.IsNullOrEmpty(this.MinValue) && int.TryParse(this.MinValue, out value))
                {
                    return value;
                }

                return null;
            }
        }

        public virtual int? Height
        {
            get
            {
                int value;

                if (!string.IsNullOrEmpty(this.MaxValue) && int.TryParse(this.MaxValue, out value))
                {
                    return value;
                }

                return null;
            }
        }

        public override IDictionary<string, string> ValidateDefinition()
        {
            var results = new Dictionary<string, string>();

            int width;
            if (!string.IsNullOrEmpty(MinValue) && (!int.TryParse(this.MinValue, out width) || width < 0))
            {
                results.Add("MinValue", "El ancho debe ser un número positivo.");
            }

            int height;
            if (!string.IsNullOrEmpty(MaxValue) && (!int.TryParse(this.MaxValue, out height) || height < 0))
            {
                results.Add("MaxValue", "El alto debe ser un número positivo mayor que 0.");
            }

            return results;
        }

        public override string ValidateValue(string attemptedValue)
        {
            if (this.Compulsory && string.IsNullOrEmpty(attemptedValue))
            {
                return "Seleccione algun archivo de imagen.";
            }

            if (string.IsNullOrEmpty(attemptedValue))
            {
                return string.Empty;
            }

            return string.Empty;
        }

        public override object Clone()
        {
            var copy = new ImageField();

            return this.CloneValues(copy);
        }

        public override MvcHtmlString DrawHtml(HtmlHelper helper, Field field, FieldValue fieldValue, StaticContent content)
        {
            var sb = new StringBuilder();

            if (fieldValue.Value.IsGuid())
            {
                var contentService = ServiceLocator.Current.GetInstance<IContentService>();
                var repositoryService = ServiceLocator.Current.GetInstance<IRepositoryService>();

                var image = contentService.GetFile(new Guid(fieldValue.Value));

                if (image != null && repositoryService.ExistFile(FileRepository.CustomFileRepository, image.Id))
                {
                    sb.Append(helper.ShowImageLinkWithDeleteLink(new Guid(fieldValue.Value), FileRepository.CustomFileRepository,
                        "Fields", "DeleteFile", fieldValue.Id.ToString(), " (" + helper.Resource("Network, Delete") + ")", image.Name, Guid.Empty, "Network", string.Format("{0} {1}", !string.IsNullOrEmpty(field.MinValue) ? string.Format("width=\"{0}\"", field.MinValue) : string.Empty, !string.IsNullOrEmpty(field.MaxValue) ? string.Format("height=\"{0}\"", field.MaxValue) : string.Empty), "class=\"fancyBoxElastic\" title=\""+image.Name+"\""));

                    sb.Append("<br />");
                }
            }

            sb.AppendFormat("<input type=\"file\" id=\"field{0}_{1}\" name=\"field{0}_{1}\" class=\"{2}\" />",
                            field.Id,
                            field.Schema.Id,
                            helper.ViewData.ModelState.ContainsKey("field" + field.Id + "_" + field.Schema.Id)
                                ?
                                    "input-validation-error"
                                : "");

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
                var contentsService = ServiceLocator.Current.GetInstance<IContentService>();

                var baseUrl = BaseUrlHelper.GetBaseUrl(helper.ViewContext.HttpContext);
                
                var image = contentsService.GetFile(new Guid(value));

                value =
                    string.Format(
                    "<a id=\"{6}\" href=\"{0}Core/Images/Show/{1}?repository={2}\" title=\"{3}\">" +
                    "<img src=\"{0}File/GetFile/{1}?repository={2}\" alt=\"{3}\" {4} {5}></a>",
                        baseUrl,
                        image.Id,
                        FileRepository.CustomFileRepository,
                        image.Name,
                        this.Width.HasValue ? string.Format("width=\"{0}\"", this.Width.Value) : string.Empty,
                        this.Height.HasValue ? string.Format("height=\"{0}\"", this.Height.Value) : string.Empty,
                        GlobalSettings.Current.FancyBoxCssId);
            }

            return MvcHtmlString.Create(value);
        }

        public override string StringValue(HtmlHelper helper, string value, StaticContent content)
        {
            Guid imageGuid;

            if (Guid.TryParse(value, out imageGuid))
            {
                var contentService = ServiceLocator.Current.GetInstance<IContentService>();
                var image = contentService.GetFile(imageGuid);

                if (image != null)
                {
                    var repositoryService = ServiceLocator.Current.GetInstance<IRepositoryService>();

                    value = repositoryService.GetRepository(Core.Contents.FileRepository.CustomFileRepository).RootPath + image.Path;
                }
                return ViewValue(helper, value, content).ToHtmlString();
            }
            return base.StringValue(helper, value, content);
        }

        public override MvcHtmlString ViewMinMaxValues(HtmlHelper helper, Field field)
        {
            var sb = new StringBuilder();

            if (Width.HasValue)
            {
                sb.AppendFormat("ancho: {0}", this.Width);
            }

            if (Height.HasValue)
            {
                sb.AppendFormat(", alto: {0}", this.Height);
            }

            return MvcHtmlString.Create(sb.ToString());
        }
    }

    public class ImageFieldMap : SubclassMap<ImageField>
    {
        public ImageFieldMap()
        {
            DiscriminatorValue("Image");
        }
    }
}