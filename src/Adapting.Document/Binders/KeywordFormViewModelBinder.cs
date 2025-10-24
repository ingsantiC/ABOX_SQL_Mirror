using Adapting.Common.Util;
using Adapting.Core.Web.Settings;

namespace Adapting.Document.Binders
{
    using System;
    using System.Text.RegularExpressions;
    using System.Web.Mvc;
    using Core.Web.Binding;
    using Domain;
    using Models;
    using Services;

    public class KeywordFormViewModelBinder : IFilteredModelBinder
    {
        public IDocumentService DocumentService { get; set; }

        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            var model = bindingContext.Model as KeywordFormViewModel ?? new KeywordFormViewModel();

            model.Item = new Keyword();

            model.Cultures = GlobalSettings.Current.AvailableCultures;
            
            model.Id = helper.BindGuid("id");
            
            model.Item.Word = helper.BindCultureString("name");
            
            model.Item.Definition = helper.BindCultureString("definition");

            model.Item.Name = model.Item.Word.SingleString;

            model.Item.EntityTypeFilter = helper.BindText("entityTypeFilter");

            var code = helper.BindText("code");
            if (!string.IsNullOrWhiteSpace(code))
            {
                model.Item.Code = code;
            }
            else
            {
                code = Regex.Replace(model.Item.Word.SingleString, @"\s+", "").RemoveAccents();
                model.Item.Code = code;
            }

            model.ActionToRedirect = helper.BindText("actionToRedirect");

            return model;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(KeywordFormViewModel));
        }
    }
}
