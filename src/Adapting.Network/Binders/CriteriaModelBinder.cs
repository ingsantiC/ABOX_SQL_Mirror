namespace Adapting.Network.Binders
{
    using System;
    using System.Threading;
    using System.Web.Mvc;
    using Common.Providers;
    using Core.Web.Binding;
    using Models;

    public class CriteriaModelBinder : IFilteredModelBinder
    {
        /// <summary>
        ///             Binds the model to a value.
        /// </summary>
        /// <param name="controllerContext">The controller context.</param>
        /// <param name="bindingContext">The binding context.</param>
        /// <returns>
        /// The bounded value.
        /// </returns>
        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);
            var model = bindingContext.Model as CriteriaModel ?? new CriteriaModel();

            model.EntityName = helper.BindText("entity");
            model.PropertyName = helper.BindText("propertyName");

            var cultureIndex = model.PropertyName.IndexOf(string.Format("_{0}", Thread.CurrentThread.CurrentCulture.Name.ToLower()));

            if (cultureIndex!=-1)
            {
                model.PropertyName = model.PropertyName.Substring(0, cultureIndex);
                 
            }   

            model.SelectedValue = helper.BindText("selectedValue");
            model.SelectedOperator = helper.BindText("selectedOperator");
            model.ModuleName = helper.BindText("moduleName");
            model.drwMetadata = helper.BindText("drwMetadata");
            model.drwSpecificMetadata = helper.BindText("drwSpecificMetadata");
            model.drwTypesSpecificMetadata = helper.BindText("drwTypesSpecificMetadata");

            if (model.EntityName != null)
            {
                model.Entity = EntityRegistry.GetType(model.EntityName);

                if (model.Entity != null)
                {
                    if (model.PropertyName.Contains(Thread.CurrentThread.CurrentCulture.Name))
                    {
                        //Esto se hace para eliminar el nombre del idioma en los criterios de tipo CultureString
                        model.PropertyName = model.PropertyName.Substring(0, model.PropertyName.IndexOf('_'));
                    }

                    var propery = model.Entity.GetProperty(model.PropertyName);

                    if (propery!=null)
                    {
                        model.Property = propery.PropertyType;
                    }
                }
            }
            return model;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof (CriteriaModel));
        }
    }
}
