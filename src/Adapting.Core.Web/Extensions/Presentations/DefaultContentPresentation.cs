namespace Adapting.Core.Web.Extensions.Presentations
{
    using System;
    using System.Collections.Generic;
    using System.Security.Principal;
    using System.Web.Mvc;
    using Common.Culture;
    using Core.Contents;
    using Interfaces;
    using Models;
    using Portal;
    using Presentation;
    using Template;

    public class DefaultContentPresentation : IContentPresentation
     
    {

        public MvcHtmlString GetListPresentation(Controller controller, object model)
        {
            
            var wrapperBuilder = new TagBuilder("div");

            return MvcHtmlString.Create(wrapperBuilder.ToString(TagRenderMode.Normal));
        }
        

        public MvcHtmlString GetPresentation(Controller controller, StaticContent content, string appUrl, Template template, IPrincipal user)
        {
            if (content == null)
            {
                throw new ArgumentNullException(nameof(content), @"Es obligatorio pasar el contenido para poder generar el HTML");
            }

            return CreateContentHtml("summary", content);

        }

        public MvcHtmlString GetPresentation(Controller controller, StaticContent content, string appUrl, Template template)
        {
            throw new NotImplementedException();
        }

        public MvcHtmlString GetPresentation(Controller controller, string id, string appUrl, Template template)
        {
            throw new NotImplementedException();
        }

        public MvcHtmlString FilterPresentation<T, TListModel>(HtmlHelper helper, TListModel model) where T : StaticContent where TListModel : RenderListViewModel<T>
        {
            throw new NotImplementedException();
        }
        

        public MvcHtmlString ListPresentation(ICollection<object> items, Controller controller, string baseUrl, IPrincipal user)
        {
            throw new NotImplementedException();
        }


        public bool IsMatch(StaticContent content)
        {
            return false;
        }

        public bool IsMatch(string nameEntity)
        {
            return false;
        }

        public IList<FriendlyRoute> CreateFriendlyRoute<T>(T entity, IDictionary<string, string> routes, bool list, string routevalues) where T : StaticContent
        {
            return new List<FriendlyRoute>();
        }

        public CultureString GetFriendyRoutesAsCultureString<T>(T entity) where T : StaticContent, IHasFriendlyUrl
        {
            return null;
        }

        private static MvcHtmlString CreateContentHtml(string className, StaticContent content)
        {
            var wrapperBuilder = new TagBuilder("div");

            wrapperBuilder.AddCssClass(string.Format("{0}PresentationWrapper",className));

            var hearderBuilder = new TagBuilder("div");
            hearderBuilder.AddCssClass(string.Format("{0}PresentationHeader",className));
            hearderBuilder.SetInnerText(content.Code);

            var contentBuilder = new TagBuilder("div");
            contentBuilder.AddCssClass(string.Format("{0}PresentationContent",className));
            contentBuilder.SetInnerText(content.Name);

            wrapperBuilder.InnerHtml = string.Format("{0}{1}", hearderBuilder.ToString(TagRenderMode.Normal),
                                                     contentBuilder.ToString(TagRenderMode.Normal));

            return MvcHtmlString.Create(wrapperBuilder.ToString(TagRenderMode.Normal));
        }
    }
}
