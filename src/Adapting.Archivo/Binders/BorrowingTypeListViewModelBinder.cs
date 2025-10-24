using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web.Mvc;
using Adapting.Archivo.Models;
using Adapting.Archivo.Services;
using Adapting.Core.Web.Binding;
using Adapting.Document.Services;

namespace Adapting.Archivo.Binders
{
    public class BorrowingTypeListViewModelBinder: IFilteredModelBinder
    {
        public IArchivoService ArchivoService { get; set; }
        public IDocumentService DocumentService { get; set; }

        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            var model = bindingContext.Model as BorrowingTypeListViewModel ?? new BorrowingTypeListViewModel();

            model.Items = helper.BindGuidList("Ids_Check", x => ArchivoService.GetBorrowingType(x));

            return model;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(BorrowingTypeListViewModel));
        }
    }
}
