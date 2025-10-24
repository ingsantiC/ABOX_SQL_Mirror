namespace Adapting.Core.Web.ActionFilters
{
    using System;
    using System.Collections.Generic;
    using System.Text;
    using System.Web.Mvc;
    using Helpers;
    using Interfaces;
    using Models;
    using Portal;

    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = false, Inherited = true)]
    public class SetSeoAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuted(ActionExecutedContext context)
        {
            base.OnActionExecuted(context);

            var model = context.Controller.ViewData.Model as BaseViewModel;

            if (model == null)
            {
                return;
            }

            // Primero se establecen datos generales de contexto

            var siteView = SiteViewHelpers.GetSiteViewFromUrl(context.HttpContext);

            if (siteView == null)
            {
                throw new NullReferenceException("No se ha encontrado el SiteView.");
            }

            if (model.PageInfo != null)
            {

                var renderModel = model as RenderViewModel;

                var keywords = new StringBuilder();

                if (renderModel != null && renderModel.RenderedItem != null)
                {
                    // En el caso que el resultado de la acción sea renderizar un contenido ponemos los datos SEO del mismo contenido
                    var seoEntity = renderModel.RenderedItem as IHasSeoEntity;

                    if (seoEntity != null)
                    {
                        if (!string.IsNullOrEmpty(seoEntity.MetaTitle.SingleString))
                        {
                            model.PageInfo.MetaTitle = string.Format("{0}", seoEntity.MetaTitle.SingleString);
                        }

                        if (!string.IsNullOrEmpty(seoEntity.MetaDescription.SingleString))
                        {
                            model.PageInfo.Description = seoEntity.MetaDescription.SingleString;
                        }

                        if (seoEntity.MetaKeyWords != null)
                        {
                            keywords.Append(GetKeywords(seoEntity.MetaKeyWords));
                        }

                        model.PageInfo.Keywords = keywords.ToString();

                        if (string.IsNullOrEmpty(model.PageInfo.MetaTitle))
                        {
                            if (siteView.MetaTitle != null)
                            {
                                model.PageInfo.MetaTitle = string.Format("{0} - {1}", model.PageInfo.Title, siteView.MetaTitle.SingleString);

                            }
                        }

                        if (string.IsNullOrEmpty(model.PageInfo.Description))
                        {
                            model.PageInfo.Description = siteView.MetaDescription.SingleString;
                        }

                        if (string.IsNullOrEmpty(model.PageInfo.Keywords))
                        {
                            keywords.Append(GetKeywords(seoEntity.MetaKeyWords));

                            model.PageInfo.Keywords = keywords.ToString();
                        }

                        return;
                    }


                }

                // Si es una Página Normal ponermos los datos SEO por defecto del sitio web.

                if (!string.IsNullOrEmpty(siteView.MetaTitle.SingleString))
                {
                    model.PageInfo.MetaTitle = string.Format("{0} - {1}", model.PageInfo.Title, siteView.MetaTitle.SingleString);
                }

                if (!string.IsNullOrEmpty(siteView.MetaDescription.SingleString))
                {
                    model.PageInfo.Description = siteView.MetaDescription.SingleString;
                }


                keywords.Append(GetKeywords(siteView.MetaKeyWords));

                model.PageInfo.Keywords = keywords.ToString();

            }

        }

        private string GetKeywords(IEnumerable<MetaTagListElement> metaKeyWords)
        {
            if (metaKeyWords == null)
            {
                return string.Empty;
            }

            var keywords = new StringBuilder();

            foreach (var keyWord in metaKeyWords)
            {
                if (!string.IsNullOrEmpty(keyWord.Value.SingleString))
                {
                    keywords.AppendFormat("{0},", keyWord.Value.SingleString);
                }
            }

            return keywords.ToString().TrimEnd(',');
        }
    }
}
