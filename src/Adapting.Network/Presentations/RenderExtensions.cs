namespace Adapting.Network.Presentations
{
    using System.Collections.Generic;
    using System.IO;
    using System.Web.Mvc;
    using Common.Messaging;
    using Core.Banners;
    using Core.Web.Presentation;
    using Core.Web.Settings;
    using Microsoft.Practices.ServiceLocation;
    using Services;


    public class RenderExtensions
    {
        public static void RenderCommonKeywords(Controller controller, List<TemplateFieldValue> values, string templatePath)
        {
            TextWriter writer = new StringWriter();
            var helper = new HtmlHelper(new ViewContext(controller.ControllerContext,new WebFormView(controller.ControllerContext, "View"),new ViewDataDictionary(), new TempDataDictionary(), writer), new ViewPage());
            
            //Renderizado de los banners
            if (PresentationExtensions.IsContentPresententationKeywordInTemplate(string.Format("#{0}", PresentationKeyword.Banner), templatePath))
            {
                var bannerService = ServiceLocator.Current.GetInstance<IBannerService>();

                var banners = bannerService.FindAllBanners();

                foreach (var banner in banners)
                {
                    if (
                        PresentationExtensions.IsContentPresententationKeywordInTemplate(
                            string.Format("#{0}${1}#", PresentationKeyword.Banner, banner.Code), templatePath))
                    {
                        var bannerValue = PresentationExtensions.BannerPresentation(helper, banner);
                        values.Add(new TemplateFieldValue(TemplateFieldType.Text,
                                                          string.Format("#{0}${1}#", PresentationKeyword.Banner,
                                                                        banner.Code), bannerValue));
                    }
                }
            }

            //Renderizado de los formularios
            if (PresentationExtensions.IsContentPresententationKeywordInTemplate(string.Format("#{0}", PresentationKeyword.Form), templatePath))
            {
                var formService = ServiceLocator.Current.GetInstance<IFormService>();

                var forms = formService.FindAllForm();

                foreach (var form in forms)
                {
                    if (PresentationExtensions.IsContentPresententationKeywordInTemplate(string.Format("#{0}${1}#", PresentationKeyword.Form, form.Code), templatePath))
                    {
                        var bannerValue = PresentationExtensions.FormPresentation(helper, form);
                        values.Add(new TemplateFieldValue(TemplateFieldType.Text,
                                                          string.Format("#{0}${1}#", PresentationKeyword.Form,
                                                                        form.Code), bannerValue));
                    }
                }
            }


            //Renderizado del Twitter
            if (!string.IsNullOrEmpty(GlobalSettings.Current.TwitterUser))
            {
                if (PresentationExtensions.IsContentPresententationKeywordInTemplate(string.Format("#{0}#", PresentationKeyword.Twitter), templatePath))
                {
                    values.Add(new TemplateFieldValue(TemplateFieldType.Text, PresentationKeyword.Twitter.ToString(),
                                                      GlobalSettings.Current.TwitterUser));
                }
            }
        }
    }
}
