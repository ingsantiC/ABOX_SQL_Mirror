using System;
using System.Collections.Generic;
using System.Web;
using System.Web.Mvc;
using Adapting.Archivo.Models;
using Adapting.Core.Web.Binding;

namespace Adapting.Archivo.Binders
{
    public class ImportCsvModelBinder : IFilteredModelBinder, IModelBinder
    {
        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);
            var model = bindingContext.Model as ImportCsvModel ?? new ImportCsvModel();
            model.IsTest = helper.BindBool("isTest");
            try
            {
                HttpPostedFileBase httpPostedFileBase = controllerContext.HttpContext.Request.Files["csvFile"];
                if (httpPostedFileBase != null)
                {
                    if (httpPostedFileBase.ContentLength > 0)
                        model.Csv = httpPostedFileBase;
                }
            }
            catch (KeyNotFoundException)
            {
                //Código para capturar excepción de tipo KeyNotFound.
            }
            model.initImport = helper.BindInt("init");
            model.batchSizeImport = helper.BindInt("batchSize");
            model.sizeodCSVImport = helper.BindInt("numLineas");

            return model;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(ImportCsvModel));
        }
    }
}
