namespace Adapting.Mailing.Binders
{
    using System;
    using System.Collections.Generic;
    using System.Web.Mvc;
    using Core.Contents;
    using Core.Web.Binding;
    using Domain;
    using Models;
    using Services;

    public class MailingContentsListViewModelBinder : IFilteredModelBinder
    {
        public IContentService ContentService { get; set; }
        public IMailingService MailingService { get; set; }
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

            var model = bindingContext.Model as MailingContentsListViewModel ?? new MailingContentsListViewModel();

            model.Contents = helper.BindGuidList("ids_check", x => ContentService.GetContent(x));

            model.Id = helper.BindGuid("Id");

            model.Item = helper.BindEntityByGuid("Id", x => MailingService.GetMailing(x));

            var contentRelations = new List<MailingContentRelation>();

            var highlightsContents = helper.BindGuidList(string.Format("areasContents_{0}", MailingArea.Highlights),
                                                     x => ContentService.GetContent(x));

            contentRelations.AddRange(CreateOrderedRelations(highlightsContents, MailingArea.Highlights));


            var contents1Contents = helper.BindGuidList(string.Format("areasContents_{0}", MailingArea.Contents1),
                                         x => ContentService.GetContent(x));


            contentRelations.AddRange(CreateOrderedRelations(contents1Contents, MailingArea.Contents1));

            var contents2Contents = helper.BindGuidList(string.Format("areasContents_{0}", MailingArea.Contents2),
                                         x => ContentService.GetContent(x));

            contentRelations.AddRange(CreateOrderedRelations(contents2Contents, MailingArea.Contents2));

            var noneAreaContents = helper.BindGuidList(string.Format("areasContents_{0}", MailingArea.None),
                             x => ContentService.GetContent(x));

            contentRelations.AddRange(CreateOrderedRelations(noneAreaContents, MailingArea.None));

            model.ContentRelations = contentRelations;

            model.Preview = helper.BindBool("Preview");

            MailingFormStep formStep;
            if (Enum.TryParse(helper.BindText("FormStep"), out formStep))
            {
                model.FormStep = formStep;
            }

            return model;

        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(MailingContentsListViewModel));
        }

        private static IEnumerable<MailingContentRelation> CreateOrderedRelations(IEnumerable<StaticContent> contents, MailingArea area)
        {
            var list = new List<MailingContentRelation>();

            var count = 1;
            foreach (var content in contents)
            {
                var mailingContentRelation = new MailingContentRelation() { Area = area, Target = content, Position = count };

                list.Add(mailingContentRelation);

                count++;
            }

            return list;
        }
    }
}
