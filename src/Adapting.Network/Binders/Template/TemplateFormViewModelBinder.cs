namespace Adapting.Network.Binders.Template
{
    using System;
    using System.Collections.Generic;
    using System.Web;
    using System.Web.Mvc;
    using Core.Contents;
    using Core.Web.Binding;
    using Core.Web.Extensions;
    using Core.Web.Settings;
    using Models.Template;
    using Core.Template;

    public class TemplateFormViewModelBinder : IFilteredModelBinder 
    {
        public ITemplateService TemplateService { get; set; }

        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            var model = bindingContext.Model as TemplateFormViewModel ?? new TemplateFormViewModel();

            model.Id = helper.BindGuid("id");

            model.Item = new Template
                             {
                                 Name = helper.BindText("Name"),
                                 TemplateType = helper.BindEnum<TemplateType>("type"),
                                 Entity = helper.BindEnum<TemplateEntity>("entity"),
                                 IsDefault = helper.BindBool("isDefault"),
                                 TemplateFiles = new List<File>(),
         
                             };


            var templateContent = bindingContext.ValueProvider.GetValue("templateContent");

            if (templateContent != null)
            {
                model.TemplateContent = bindingContext.ValueProvider.GetValue("templateContent").AttemptedValue;
                model.ActiveLanguage = helper.BindText("activeLanguage");
            }


            model.PostedFiles= new List<HttpPostedFileBase>();
            //Recoge el archivo
            try
            {
                foreach (var culture in GlobalSettings.Current.AvailableCultures)
                {
                    var file = controllerContext.HttpContext.Request.Files[string.Format("templateFile_{0}",culture)];

                    if (file != null && file.ContentLength > 0)
                    {
                        model.Item.TemplateFiles.Add(file.ToFile("form",culture));
                        model.PostedFiles.Add(file);
                    }
                }
            }
            catch (KeyNotFoundException)
            {
                // No hacemos nada, no esta el fichero
            }

            model.Item.Code = model.IsNew() ? TemplateService.GenerateTemplateCode() : helper.BindText("code");
            model.OldCode = helper.BindText("oldCode");
            model.ActionToRedirect = helper.BindText("actionToRedirect");

            return model;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(TemplateFormViewModel));
        }
    }
}
