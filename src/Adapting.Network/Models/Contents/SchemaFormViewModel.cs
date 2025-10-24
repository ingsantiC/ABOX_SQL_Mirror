namespace Adapting.Network.Models.Contents
{
    using System.Collections.Generic;
    using System.Web.Mvc;
    using Core.Metadata;
    using Core.Web.Extensions;
    using Core.Web.Models;
    using Microsoft.Practices.ServiceLocation;
    using System.Web.Routing;

    public class SchemaFormViewModel: FormViewModel<Schema,int>
    {
        private ICustomFieldService customFieldService;

        public string EntityName { get; set; }
        public string[] Cultures { get; set; }
        public bool IsCodeEditable { get; set; }

        


        public override bool IsNew()
        {
            return this.Id == 0;
        }

        public override void UpdateItem(Schema item)
        {
            item.Code = Item.Code;
            item.Description = Item.Description;
            item.Hidden = Item.Hidden;
            item.ShowInForm = Item.ShowInForm;

            item.Name = Item.Name;
            item.IsProtected = Item.IsProtected;
            item.Entity = string.IsNullOrEmpty(Item.Entity) ? string.Empty : Item.Entity.ToLower();
            item.NumbersColumns = Item.NumbersColumns;
        }

        public override void Validate(Controller controller)
        {
            base.Validate(controller);

            customFieldService = ServiceLocator.Current.GetInstance<ICustomFieldService>();

            if (IsNew())
            {
                if (Item != null && customFieldService.GetSchema(Item.Code) != null)
                {
                    controller.ModelState.AddModelError("code", controller.S("InvalidCode", "Core"));
                }
            }
            else
            {
                var fields = customFieldService.FindSchemaByCodeExceptActual(Item.Code, Id);

                if (fields.Count > 0)
                {
                    controller.ModelState.AddModelError("code", controller.S("InvalidCode", "Core"));

                }
            }
            int intValue;
            if (!int.TryParse(Item.NumbersColumns, out intValue))
            {

                controller.ModelState.AddModelError("NumbersColumns", controller.S("ErrorNumberColumns", "Core"));
            }


        }
        public override RouteValueDictionary GetFormRouteValues()
        {
            return new RouteValueDictionary { { "Id", this.Item.Id }, { "SelectedTab", this.SelectedTab }, {"entity",this.EntityName} };
        }

        public override RouteValueDictionary GetListRouteValues()
        {
            return new RouteValueDictionary { { "entity", this.EntityName } };
           
            

        }
    }
}
