namespace Adapting.Network.Helpers
{
    using System.Collections.Generic;
    using System.IO;
    using System.Web.Mvc;
    using Common.Messaging;
    using Core.Contents;
    using Core.Web.Models;
    using Core.Web.Presentation;
    using Presentations;
    using Web.Helpers;

    public class RenderListContentExtensions<T, TListModel>
        where T : StaticContent, new()
        where TListModel : RenderListViewModel<T>, new()
    {
        public static void RenderCommonKeywords(Controller controller, List<TemplateFieldValue> values, string templatePath, string nameItems, TListModel model, IContentPresentation contentPresentation)
        {
            TextWriter writer = new StringWriter();
            var helper =
                new HtmlHelper(
                    new ViewContext(controller.ControllerContext,
                                    new WebFormView(controller.ControllerContext, "View"),
                                    new ViewDataDictionary(), new TempDataDictionary(), writer), new ViewPage());


            if (PresentationExtensions.IsContentPresententationKeywordInTemplate(string.Format("#{0}#", ListPresentationKeyword.Filter), templatePath))
            {
                var value = contentPresentation.FilterPresentation<T,TListModel>(helper, model);
                values.Add(new TemplateFieldValue(TemplateFieldType.Text,
                                                  string.Format("#{0}#", ListPresentationKeyword.Filter), value.ToString()));
            }

            if (PresentationExtensions.IsContentPresententationKeywordInTemplate(string.Format("#{0}#", ListPresentationKeyword.List), templatePath))
            {
                var value = contentPresentation.ListPresentation(model.QueryItems.List<object>(), controller, model.BaseUrl, model.User);
                values.Add(new TemplateFieldValue(TemplateFieldType.Text,
                                                  string.Format("#{0}#", ListPresentationKeyword.List), value.ToString()));
            }

            if (PresentationExtensions.IsContentPresententationKeywordInTemplate(string.Format("#{0}#", ListPresentationKeyword.Pagination), templatePath))
            {
                var value = helper.ExtendedPager(model.PagedItems, nameItems, false,
                                                 model.Filter.IsActive);

                values.Add(new TemplateFieldValue(TemplateFieldType.Text, string.Format("#{0}#", ListPresentationKeyword.Pagination), value.ToString()));
            }

        }
    }
}
