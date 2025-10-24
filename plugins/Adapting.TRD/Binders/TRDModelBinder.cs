namespace Adapting.TRD.Binders
{
    using System;
    using System.Collections.Generic;
    using System.Web.Mvc;
    using Core.Web.Binding;
    using Models;
    using System.Web;

    public class TRDModelBinder : IFilteredModelBinder
    {
        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var model = bindingContext.Model as TRDModel ?? new TRDModel();

            // Recoge el banner
            try
            {
                HttpPostedFileBase file = controllerContext.HttpContext.Request.Files["xmlfile"];

                if (file != null && file.ContentLength > 0)
                {
                    model.XmlFile = file;
                }
            }
            catch (KeyNotFoundException)
            {
                // No hacemos nada, no esta la foto
            }

            // Recogemos la edición online del xml
            var xmlContent = bindingContext.ValueProvider.GetValue("xmlContent");

            if (xmlContent != null)
            {
                model.ContentXMLToEdit = bindingContext.ValueProvider.GetValue("xmlContent").AttemptedValue;
            }

            return model;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof (TRDModel));
        }
    }
}
