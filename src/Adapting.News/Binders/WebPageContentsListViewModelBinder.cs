namespace Adapting.News.Binders
{
    using System;
    using System.Collections.Generic;
    using System.Web.Mvc;
    using Core.Contents;
    using Core.Web.Binding;
    using Domain;
    using Models;
    using Services;

    public class WebPageContentsListViewModelBinder : IFilteredModelBinder
    {
        public IContentService ContentService { get; set; }
        public IWebManagerService WebManagerService { get; set; }

        /// <summary>
        /// Enlaza el modelo a un valor utilizando el contexto del controlador y el contexto de enlace especificados.
        /// </summary>
        /// <returns>
        /// Valor enlazado.
        /// </returns>
        /// <param name="controllerContext">Contexto del controlador.</param><param name="bindingContext">Contexto de enlace.</param>
        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            var model = bindingContext.Model as WebPageContentsListViewModel ?? new WebPageContentsListViewModel();

            model.Id = helper.BindGuid("Id");

            model.Item = helper.BindEntityByGuid("Id", x => WebManagerService.GetWebPage(x));

            var contentRelations = new List<WebPageContentRelation>();

            var highlightsContents = helper.BindGuidList(string.Format("areasContents_{0}", WebPageArea.Highlights),
                                                     x => ContentService.GetContent(x));

            contentRelations.AddRange(CreateOrderedRelations(highlightsContents, WebPageArea.Highlights));


            var contents1Contents = helper.BindGuidList(string.Format("areasContents_{0}", WebPageArea.Contents1),
                                         x => ContentService.GetContent(x));


            contentRelations.AddRange(CreateOrderedRelations(contents1Contents, WebPageArea.Contents1));

            var contents2Contents = helper.BindGuidList(string.Format("areasContents_{0}", WebPageArea.Contents2),
                                         x => ContentService.GetContent(x));

            contentRelations.AddRange(CreateOrderedRelations(contents2Contents, WebPageArea.Contents2));

            var noneAreaContents = helper.BindGuidList(string.Format("areasContents_{0}", WebPageArea.None),
                             x => ContentService.GetContent(x));

            contentRelations.AddRange(CreateOrderedRelations(noneAreaContents, WebPageArea.None));

            model.ContentRelations = contentRelations;

            model.Preview = helper.BindBool("Preview");

            return model;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(WebPageContentsListViewModel));
        }

        private static IEnumerable<WebPageContentRelation> CreateOrderedRelations(IEnumerable<StaticContent> contents, WebPageArea area)
        {
            var list = new List<WebPageContentRelation>();

            var count = 1;
            foreach (var content in contents)
            {
                var webpageContentRelation = new WebPageContentRelation() { Area = area, Target = content, Position = count };

                list.Add(webpageContentRelation);

                count++;
            }

            return list;
        }
    }
}
