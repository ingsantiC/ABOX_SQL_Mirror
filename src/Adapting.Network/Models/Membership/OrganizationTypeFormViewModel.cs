namespace Adapting.Network.Models.Membership
{
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.Linq;
    using Core.Membership;
    using Core.Metadata;
    using Core.Web.Extensions;
    using Core.Web.Models;
    using Microsoft.Practices.ServiceLocation;
    using Web.Models.Contents;

    public class OrganizationTypeFormViewModel : FormViewModel<OrganizationType,Guid>
    {
        public override bool IsNew()
        {
            return this.Id == Guid.Empty;
        }

        public override void UpdateItem(OrganizationType item)
        {
            item.Code = this.Item.Code;
            item.Name = this.Item.Name;
            item.Description = this.Item.Description;
            
        }

        public IList<OrganizationType> Items { get; set; }

        public OrganizationType RootOrganizationType { get; set; }

        public SchemaViewModel SchemaViewModel { get; set; }

        public bool CanAddSchemas { get; set; }

        public OrganizationType SelectedOrganizationType { get; set; }

        public IList<EntityTypeBase> RootParents { get; set; }

        public string[] Cultures { get; set; }

        public override void Validate(System.Web.Mvc.Controller controller)
        {
            base.Validate(controller);
            var userService = ServiceLocator.Current.GetInstance<IUserService>();

            if (userService.FindOrganizationTypesByCodeExpectActual(Item.Code, this.Id).Count > 0)
            {
                controller.ModelState.AddModelError("code", controller.S("CodeEntity", "Messages", controller.S("OrganizationType", "Core").ToLower()));
            }
        }
    }
}
