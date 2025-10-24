using System.Web;
using Adapting.Common.XmlRpc;
using Adapting.Common.XmlRpc.Tools;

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
    using Microsoft.Practices.ServiceLocation;

    [FieldImpl("Video", Description = "Campo de tipo video")]
    public class VideoField : Field
    {
        public override string Type
        {
            get { return FieldType.Video; }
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

            int width = 0;
            if (!int.TryParse(this.MinValue, out width) || width < 0)
            {
                results.Add("MinValue", "El ancho debe ser un número positivo.");
            }

            int height = 0;
            if (!int.TryParse(this.MaxValue, out height) || height < 0)
            {
                results.Add("MaxValue", "El alto debe ser un número positivo.");
            }             

            return results;
        }

        public override string ValidateValue(string attemptedValue)
        {
            if (this.Compulsory && string.IsNullOrEmpty(attemptedValue))
            {
                return "Seleccione algun archivo de video.";
            }
            

            if (!string.IsNullOrEmpty(attemptedValue))
            {
                if (!attemptedValue.EndsWith(".wmv"))
                {
                    return "Formato de video no válido. Formato de video esperado: .wmv";
                }
            }

            return string.Empty;
        }

        public override object Clone()
        {
            var copy = new VideoField();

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
                    var userToken = CreateUserToken();

                    sb.AppendFormat("<span id=\"{0}\">", file.Id);

                    var videoPath = string.Format("/Core/File/StreamVideo/{0}?repository={1}&userToken={2}", file.Id, FileRepository.CustomFileRepository,userToken);

                    sb.AppendFormat("<embed autostart=\"false\" src=\"{0}\" width=\"{1}\" height=\"{2}\" >", videoPath, this.Width, this.Height);

                    sb.Append("</span>");

                    // Link para eliminar el fichero
                    sb.AppendFormat("<a href=\"/{0}/{1}/{2}\" onclick=\"$.post(this.href); $('#{3}').remove(); $('#deleteLink{3}').remove(); return false;\" id=\"deleteLink{3}\">{4}</a>",
                        "Fields", "DeleteFile", fieldValue.Id, file.Id, " (Borrar video)");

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

        private static string CreateUserToken()
        {
            var user = HttpContext.Current.User;

            var userToken = CommonApi.CreateToken();

            AutoLoginClientCache.Instance.AddSession(userToken, (user != null) ? user.Identity.Name : string.Empty);

            return userToken;
        }

        public override MvcHtmlString ViewValue(HtmlHelper helper, string value,StaticContent content)
        {
            if (string.IsNullOrEmpty(value))
            {
                return MvcHtmlString.Empty;
            }

            var sb = new StringBuilder();

            if (helper != null && value.IsGuid())
            {
                var contentService = ServiceLocator.Current.GetInstance<IContentService>();
                var repositoryService = ServiceLocator.Current.GetInstance<IRepositoryService>();

                var file = contentService.GetFile(new Guid(value));

                if (file != null && repositoryService.ExistFile(FileRepository.CustomFileRepository, file.Id))
                {
                    var userToken=CreateUserToken();

                    sb.AppendFormat("<span id=\"{0}\">", file.Id);

                    var videoPath = string.Format("/Core/File/StreamVideo/{0}?repository={1}&usertoken={2}", file.Id, FileRepository.CustomFileRepository,userToken);

                    sb.AppendFormat("<embed autostart=\"false\" src=\"{0}\" width=\"{1}\" height=\"{2}\" >", videoPath, this.Width, this.Height);

                    sb.Append("</span>");
                    
                    sb.Append("<br />");
                }
            }

            return MvcHtmlString.Create(sb.ToString());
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

    public class VideoFieldMap : SubclassMap<VideoField>
    {
        public VideoFieldMap()
        {
            DiscriminatorValue("Video");
        }
    }
}