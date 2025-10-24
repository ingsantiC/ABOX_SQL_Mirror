namespace Adapting.Network.Binders
{
    using System;
    using System.Collections.Generic;
    using System.Web;
    using System.Web.Mvc;
    using Core.Web.Binding;
    using Models.Membership;

    public class UserImportViewModelBinder : IFilteredModelBinder
    {
        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            var model = bindingContext.Model as UserImportViewModel ?? new UserImportViewModel();

            model.Overwrite = helper.BindBool("overwrite");

            try
            {
                HttpPostedFileBase file = controllerContext.HttpContext.Request.Files["xmlFile"];

                if (file != null && file.ContentLength > 0)
                {
                    model.Xml = file;
                }
            }
            catch (KeyNotFoundException)
            {
                //Código para capturar excepción de tipo KeyNotFoundException
            }

            return model;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(UserImportViewModel));
        }
    }
}
