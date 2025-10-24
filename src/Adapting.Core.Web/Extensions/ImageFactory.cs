namespace Adapting.Core.Web.Extensions
{
    using System;
    using System.Web;
    using System.Web.Mvc;

    public class ImageFactory
    {
        private HttpContextBase context;

        private int maxWidth = 0;
        private int maxHeight = 0;
        private Guid defaultId = Guid.Empty;
        private string title = string.Empty;

        private Guid imageId;
        private string repositoryName;

        internal ImageFactory(HttpContextBase context, Guid? imageId, string repositoryName)
        {
            this.context = context;
            this.imageId = imageId ?? Guid.Empty;
            this.repositoryName = repositoryName;
        }

        public ImageFactory Titled(string title)
        {
            if (!string.IsNullOrEmpty(title))
            {
                this.title = title;
            }

            return this;
        }

        public ImageFactory Default(Guid defaultId)
        {
            this.defaultId = defaultId;

            return this;
        }

        public ImageFactory MaxDimensions(int pixels)
        {
            this.maxWidth = pixels;
            this.maxHeight = pixels;

            return this;
        }

        public MvcHtmlString Render()
        {
            const string urlTemplate = "~/Core/File/GetImage/{0}?repository={1}&maxWidth={2}&maxHeight={3}&defaultId={4}";

            var builder = new TagBuilder("img");

            var link = string.Format(urlTemplate, new[]
                                                      {
                                                          this.imageId.ToString(), this.repositoryName,
                                                          this.maxWidth.ToString(), this.maxHeight.ToString(),
                                                          this.defaultId.ToString()
                                                      });

            var imageUrl = UrlHelper.GenerateContentUrl(link, context);

            builder.MergeAttribute("src", imageUrl);

            if (!string.IsNullOrEmpty(this.title))
            {
                builder.MergeAttribute("alt", title);
                builder.MergeAttribute("title", title);
            }

            builder.MergeAttribute("id", this.imageId.ToString());
            builder.MergeAttribute("class", imageId.ToString());

            return MvcHtmlString.Create(builder.ToString());
        }
    }
}
