namespace Adapting.Network.Binders
{
    using System;
    using System.Web.Mvc;
    using Core.Metadata;
    using Core.Web.Binding;
    using Core.Web.Models;
    using Models;
    using Models.Contents;

    public class FieldListModelBinder : IFilteredModelBinder
    {
        public ICustomFieldService CustomFieldService { get; set; }
        /// <summary>
        /// Enlaza el modelo a un valor utilizando el contexto del controlador y el contexto de enlace especificados.
        /// </summary>
        /// <returns>
        /// Valor enlazado.
        /// </returns>
        /// <param name="controllerContext">Contexto del controlador.</param><param name="bindingContext">Contexto de enlace.</param>
        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            var model = bindingContext.Model as FieldListModel ?? new FieldListModel();

            model.EntityName = helper.BindText("entity");
            model.Schema = helper.BindEntityById("schemaId", x => CustomFieldService.GetSchema(x));

            model.Items = helper.BindIdList("ids_check", x => CustomFieldService.GetField(x));

            return model;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof (FieldListModel));
        }
    }
}
