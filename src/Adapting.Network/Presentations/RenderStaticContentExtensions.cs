namespace Adapting.Network.Presentations
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Text;
    using System.Threading;
    using System.Web.Mvc;
    using System.Web.Mvc.Html;
    using Common.Messaging;
    using Core.Contents;
    using Core.Web.Extensions;
    using Core.Web.Extensions.Helpers.Parsers;
    using Core.Web.Messaging;
    using Core.Web.Presentation;

    public static class RenderStaticContentExtensions<T> where T : StaticContent
    {
        private static string CommentsPresentation(StaticContent content, Controller controller)
        {
            var divBuilder = new TagBuilder("div");
            divBuilder.AddCssClass("post-comment");

            divBuilder.AddCssClass("renderComments");

            var ulBuilder = new TagBuilder("ul");
            ulBuilder.AddCssClass("presentationComments");

            foreach (var comment in content.Comments)
            {
                var spanAuthor = new TagBuilder("span");
                spanAuthor.AddCssClass("presentationAuthorComments");
                spanAuthor.InnerHtml = comment.UserName;

                var spanText = new TagBuilder("span");
                spanText.AddCssClass("presentationTextComments");
                spanText.InnerHtml = comment.Text;

                var spanDate = new TagBuilder("span");
                spanDate.AddCssClass("presentationDateComments");
                spanDate.InnerHtml = new DateTimeParser().Parse(comment.Date, DateTime.Now);

                var liBuilder = new TagBuilder("li") { InnerHtml = string.Format("{0} {1} {2}", spanAuthor, spanText, spanDate) };
                liBuilder.AddCssClass("presentationComment");


                ulBuilder.InnerHtml += liBuilder.ToString(TagRenderMode.Normal);
            }

            var html = string.Format("<h2>{0}</h2>{1}", controller.Resource("News, Comments"),
                                    ulBuilder.ToString(TagRenderMode.Normal));

            divBuilder.InnerHtml = html;

            return divBuilder.ToString(TagRenderMode.Normal);
        }
        
        public static MvcHtmlString RenderItemAnnexes(HtmlHelper helper, IHasAnnexes item, string repositoryName)
        {
            var ul = new TagBuilder("ul");
            var lisString = new StringBuilder();

            if (item.Annexes == null)
            {
                return new MvcHtmlString(string.Empty);
            }

            if (item.Annexes.Count == 0)
            {
                return new MvcHtmlString(string.Empty);
            }

            foreach (var file in item.Annexes)
            {

                var image = helper.FileImageActionLink(file, "GetFile", "File",
                                           new
                                           {
                                               area = "Network",
                                               id = file.Id,
                                               repository = repositoryName
                                           });

                var imageSpan = new TagBuilder("span");
                imageSpan.AddCssClass("renderItemAnnexImage");
                imageSpan.InnerHtml = image.ToHtmlString();

                var titleSpan = new TagBuilder("span");
                titleSpan.AddCssClass("renderItemAnnexTitle");
                titleSpan.SetInnerText(file.Name);


                var descriptionSpan = new TagBuilder("p");
                descriptionSpan.AddCssClass("renderItemAnnexDescription");
                descriptionSpan.SetInnerText(file.Description);

                var liHtml = string.Format("{0}{1}<br/>{2}", imageSpan.ToString(TagRenderMode.Normal),
                                           titleSpan.ToString(TagRenderMode.Normal),
                                           descriptionSpan.ToString(TagRenderMode.Normal));

                var li = new TagBuilder("li") { InnerHtml = liHtml };

                lisString.Append(li.ToString(TagRenderMode.Normal));
            }

            ul.InnerHtml = lisString.ToString();

            var div = new TagBuilder("div");

            div.GenerateId("renderItemAnnexes");

            var html = string.Format("<h2>{0}</h2>{1}", helper.Resource("Core, Annexes"),
                                     ul.ToString(TagRenderMode.Normal));

            div.InnerHtml = html;

            return new MvcHtmlString(div.ToString(TagRenderMode.Normal));
        }

        public static MvcHtmlString RenderItemRelations(HtmlHelper helper, IList<T> relatedContents, string controller)
        {
            if (relatedContents == null)
            {
                return new MvcHtmlString(string.Empty);
            }

            if (relatedContents.Count == 0)
            {
                return new MvcHtmlString(string.Empty);
            }

            var ul = new TagBuilder("ul");
            var lisString = new StringBuilder();

            ul.InnerHtml = lisString.ToString();

            foreach (var content in relatedContents)
            {
                var link = helper.ActionLink(content.Name, "Render", controller, new { Id = content.Code }, new { });

                var li = new TagBuilder("li") { InnerHtml = link.ToHtmlString() };

                lisString.Append(li.ToString(TagRenderMode.Normal));
            }

            ul.InnerHtml = lisString.ToString();

            var div = new TagBuilder("div");

            div.GenerateId("renderItemRelations");

            var html = string.Format("<h2>{0}</h2>{1}", helper.Resource("Core, Relations"),
                                    ul.ToString(TagRenderMode.Normal));

            div.InnerHtml = html;


            return new MvcHtmlString(div.ToString(TagRenderMode.Normal));
        }

        public static void RenderKeywords(Controller controller, List<TemplateFieldValue> values, StaticContent content, string templatePath, string repository)
        {
            TextWriter writer = new StringWriter();

            var helper =
                new HtmlHelper(
                    new ViewContext(controller.ControllerContext,
                                    new WebFormView(controller.ControllerContext, "View"),
                                    new ViewDataDictionary(), new TempDataDictionary(), writer), new ViewPage());
            
            
            values.Add(new DateTemplateFieldValue("datecreated", content.DateCreated.ToLocalTime()));

            values.Add(new DateTemplateFieldValue("datemodified", content.DateModified.ToLocalTime()));
            
            values.Add(new TemplateFieldValue(TemplateFieldType.Text, "code", content.Code));


            if (PresentationExtensions.IsContentPresententationKeywordInTemplate(string.Format("#{0}", ContentPresentationKeyword.Schema), templatePath))
            {
                foreach (var schema in content.Schemas)
                {
                    if (PresentationExtensions.IsContentPresententationKeywordInTemplate(string.Format("#{0}${1}#", ContentPresentationKeyword.Schema, schema.Code), templatePath))
                    {
                        var schemaValue = PresentationExtensions.SchemaPresentation(helper, content, schema);
                        values.Add(new TemplateFieldValue(TemplateFieldType.Text, string.Format("#{0}${1}#", ContentPresentationKeyword.Schema, schema.Code), schemaValue));
                    }
                }
            }

            if (PresentationExtensions.IsContentPresententationKeywordInTemplate(string.Format("#{0}", ContentPresentationKeyword.Field_Name), templatePath))
            {
                foreach (var fieldValue in content.FieldValues)
                {
                    if (PresentationExtensions.IsContentPresententationKeywordInTemplate(string.Format("#{0}${1}#", ContentPresentationKeyword.Field_Name, fieldValue.Field.Code), templatePath))
                    {
                        var value = PresentationExtensions.FieldNamePresentation(helper, content, fieldValue.Field);
                        values.Add(new TemplateFieldValue(TemplateFieldType.Text, string.Format("#{0}${1}#", ContentPresentationKeyword.Field_Name, fieldValue.Field.Code), value));
                    }
                }
            }

            if (PresentationExtensions.IsContentPresententationKeywordInTemplate(string.Format("#{0}", ContentPresentationKeyword.Field_Value), templatePath))
            {
                foreach (var fieldValue in content.FieldValues)
                {
                    if (PresentationExtensions.IsContentPresententationKeywordInTemplate(string.Format("#{0}${1}#", ContentPresentationKeyword.Field_Value, fieldValue.Field.Code), templatePath))
                    {
                        var value = PresentationExtensions.FieldValuePresentation(helper, content, fieldValue.Field);
                        values.Add(new TemplateFieldValue(TemplateFieldType.Text, string.Format("#{0}${1}#", ContentPresentationKeyword.Field_Value, fieldValue.Field.Code), value));
                    }
                }
            }

            if (PresentationExtensions.IsContentPresententationKeywordInTemplate(string.Format("#{0}", ContentPresentationKeyword.Field), templatePath))
            {
                foreach (var fieldValue in content.FieldValues)
                {
                    if (PresentationExtensions.IsContentPresententationKeywordInTemplate(string.Format("#{0}${1}#", ContentPresentationKeyword.Field, fieldValue.Field.Code), templatePath))
                    {
                        var value = PresentationExtensions.FieldPresentation(helper, content, fieldValue.Field); 
                        values.Add(new TemplateFieldValue(TemplateFieldType.Text, string.Format("#{0}${1}#", ContentPresentationKeyword.Field, fieldValue.Field.Code), value));
                    }
                }
            }

            if (PresentationExtensions.IsContentPresententationKeywordInTemplate(string.Format("#{0}#", ContentPresentationKeyword.Metadata), templatePath))
            {
                var value = PresentationExtensions.MetadataPresentation(helper, controller, content);
                values.Add(new TemplateFieldValue(TemplateFieldType.Text, string.Format("#{0}#", ContentPresentationKeyword.Metadata), value));
            }

            if (PresentationExtensions.IsContentPresententationKeywordInTemplate(string.Format("#{0}#", ContentPresentationKeyword.Comments), templatePath))
            {
                var value = CommentsPresentation(content, controller);
                values.Add(new TemplateFieldValue(TemplateFieldType.Text,
                                                  string.Format("#{0}#", ContentPresentationKeyword.Comments), value));
            }

            if (typeof(IHasAnnexes).IsAssignableFrom(content.GetType()))
            {
                var element = content as IHasAnnexes;
                if (PresentationExtensions.IsContentPresententationKeywordInTemplate(string.Format("#{0}#", ContentPresentationKeyword.Annexes), templatePath))
                {
                    var value = RenderItemAnnexes(helper, element, repository);

                    values.Add(new TemplateFieldValue(TemplateFieldType.Text,
                                                      string.Format("#{0}#", ContentPresentationKeyword.Annexes),
                                                      value.ToHtmlString()));
                }
            }

            if (controller.HttpContext.Request.Url!=null)
            {
                values.Add(new TemplateFieldValue(TemplateFieldType.Text, "currentUrl", controller.HttpContext.Request.Url.AbsoluteUri));
            }
        }
    }
}
