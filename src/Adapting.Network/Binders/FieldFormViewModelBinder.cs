namespace Adapting.Network.Binders
{
    using System;
    using System.Web;
    using System.Web.Mvc;
    using Core.Membership;
    using Core.Metadata;
    using Core.Web.Binding;
    using Core.Web.Settings;
    using Models.Contents;
    using Core.Web.Metadata;


    [Obsolete("Esta clase aún no se utiliza, se hizo para pasar FieldsController al nuevo controlador")]
    public class FieldFormViewModelBinder : IFilteredModelBinder
    {
        public IUserService UserService { get; set; }

        public ICustomFieldService CustomFieldService { get; set; }

        public FieldProvider FieldProvider { get; set; }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(FieldFormViewModel));
        }

        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            var model = bindingContext.Model as FieldFormViewModel ?? new FieldFormViewModel();

            model.Cultures = GlobalSettings.Current.AvailableCultures;

            var fieldType = helper.BindText("fieldType");

            model.Item = (Field) Activator.CreateInstance(FieldProvider.GetFieldType(fieldType));            
            
            model.Id = helper.BindInt("id");

            model.Item.Code = helper.BindText("code");

            var ticks = helper.BindText("lastUpdate");

            if (!string.IsNullOrEmpty(ticks))
            {
                model.LastUpdate = new DateTime(long.Parse(ticks));
            }

            model.Item.Compulsory = helper.BindCheckbox("compulsory");

            model.Item.DefaultValue = helper.BindText(fieldType + "defaultValue");

            model.Item.MaxValue = helper.BindText(fieldType + "maxValue");

            model.Item.MinValue = helper.BindText(fieldType + "minValue");

            model.Item.Name = helper.BindCultureString("name");

            model.Item.Description = helper.BindCultureString("description");

            model.Item.Schema = CustomFieldService.GetSchema(helper.BindInt("schemaId"));

            model.Item.LevelConfidentiality = helper.BindText("LevelConfidentiality");

            if (model.IsNew() && model.Item.Schema != null)
            {
                model.Item.Position = CustomFieldService.GetLastField(model.Item).Position + 1;
            }

            // Bind de roles con permiso de lectura
            model.Item.ViewRoles.Clear();
            string roleIds = helper.BindText("hViewRoles");
            if (!string.IsNullOrEmpty(roleIds))
            {
                foreach (var id in roleIds.Split(','))
                {
                    if (id != string.Empty)
                    {
                        model.Item.ViewRoles.Add(UserService.GetRole(Guid.Parse(id)));
                    }
                }
            }


            // Bind de roles con permiso de edición
            model.Item.EditRoles.Clear();
            roleIds = helper.BindText("hEditRoles");
            if (!string.IsNullOrEmpty(roleIds))
            {
                foreach (var id in roleIds.Split(','))
                {
                    if (id != string.Empty)
                    {
                        model.Item.EditRoles.Add(UserService.GetRole(Guid.Parse(id)));
                    }
                }
            }

            /**************** TODO :: revisar este código que viene del controlador antiguo ******/
            if (fieldType == FieldType.Image || fieldType == FieldType.File || fieldType == FieldType.Video || fieldType == FieldType.Flash)
            {
                HttpPostedFileBase file = controllerContext.HttpContext.Request.Files[fieldType + "DefaultValue"];
            }


            if (fieldType == FieldType.MasterList)
            {
                var field = (MasterListField)model.Item;

                var masterListId = helper.BindGuid("masterList");
                
                field.MasterList = CustomFieldService.GetMasterList(masterListId);

                model.Item.ShowChildLists = helper.BindCheckbox("showChildLists");                    
            }

            // Si es de tipo lista obtenemos los valores y el orden de los elementos
            if (fieldType == FieldType.List)
            {
                var field = (ListField)model.Item;

                CustomFieldService.DeleteAllListElements(model.Item);

                field.ListElements.Clear();

                string[] listOrder;

                if (!string.IsNullOrEmpty(helper.BindText("listOrder")))
                {
                    listOrder = helper.BindText("listOrder").Split(',');

                    int pos = 0;

                    foreach (var p in listOrder)
                    {
                        pos++;

                        var id = p.Substring(9); // El 9 es por el numero de caracteres de liElement.
                        var listElement = new ListElement() { Position = pos };
                        listElement.Value = helper.BindCultureString("listElement" + id);

                        field.ListElements.Add(listElement);
                    }

                }
            }
            
        /********************** Fin código controlador antiguo **********************/

            model.ActionToRedirect = helper.BindText("actionToRedirect");

            return model;

        }
    }
}
