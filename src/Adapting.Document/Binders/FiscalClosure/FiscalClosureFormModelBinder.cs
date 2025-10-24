namespace Adapting.Document.Binders.FiscalClosure
{
    using System;
    using System.Linq;
    using System.Web.Mvc;
    using Core.Application;
    using Core.Web.Binding;
    using Models.FiscalClosure;
    using Services;

    public class FiscalClosureFormModelBinder: IFilteredModelBinder
    {
        public IDocumentService DocumentService { get; set; }

        public IConfigurationService ConfigurationService { get; set; }

        /// <summary>
        /// Binds the model to a value by using the specified controller context and binding context.
        /// </summary>
        /// <returns>
        /// The bound value.
        /// </returns>
        /// <param name="controllerContext">The controller context.</param>
        /// <param name="bindingContext">The binding context.</param>
        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);
            var model = bindingContext.Model as FiscalClosureModel ?? new FiscalClosureModel();

            model.SelectedFolders = helper.BindGuidAndStringList("folders", x => DocumentService.GetFolder(x), x => DocumentService.GetFolder(x));
                        
            if (model.SelectedFolders == null || model.SelectedFolders.Count == 0)
            {
                // Puede que venga de la acción múltiple del explorador
                model.SelectedFolders = helper.BindGuidAndStringList("ids_check", x => DocumentService.GetFolder(x), x => DocumentService.GetFolder(x));
            }

            model.SelectedFolders = model.SelectedFolders.Where(x => x != null).ToList();

            model.Name = helper.BindText("name");

            model.PrivateKey = helper.BindText("privateKey");
            
            model.PathCertificate = helper.BindText("certificate");

            model.HasCaseFolders = this.ConfigurationService.GetBoolValue("Document", "CaseFolders");

            return model;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(FiscalClosureModel));
        }
    }
}
