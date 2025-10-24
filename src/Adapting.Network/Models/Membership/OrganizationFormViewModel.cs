namespace Adapting.Network.Models.Membership
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web.Mvc;
    using System.Web.Routing;
    using Core.Membership;
    using Core.Metadata;
    using Core.Web.Extensions;
    using Core.Web.Models;
    using Core.Web.Settings;
    using Microsoft.Practices.ServiceLocation;

    public class OrganizationFormViewModel : FormViewModel<Organization, Guid>
    {
        public IList<OrganizationType> OrganizationTypes { get; set; }
        public IList<OrganizationGroup> OrganizationGroups { get; set; }
        public IList<Organization> RootOrganizations { get; set; }
        public Organization RootOrganization { get; set; }
        public Organization SelectedItem { get; set; }
        public bool IsCodeEditable { get; set; }

        /// <summary>
        /// Código generado por el generador de código, se utiliza para comprobar si el usuario lo ha editado
        /// </summary>
        public string GeneratedCode { get; set; }

        /// <summary>
        /// indica cuando el usuario logueado es pasivo
        /// </summary>
        public bool HiddenSave { get; set; }

        public override bool IsNew()
        {
            return this.Id == Guid.Empty && (this.Code == Guid.Empty.ToString() || string.IsNullOrEmpty(this.Code));
        }

        public override void UpdateItem(Organization item)
        {
            item.Description = Item.Description;
            item.Code = Item.Code;
            item.Name = Item.Name;
            item.OrganizationGroups = Item.OrganizationGroups;
            item.OrganizationType = Item.OrganizationType;
            item.Parent = Item.Parent;
            item.Users = Item.Users;
            item.Enabled = Item.Enabled;

            // Evito que se modifiquen los roles ocultos (por ejemplo el utilizado para asignación de permisos)
            var hiddenRoles = item.Roles.Where(x => x.Hidden);
            item.Roles = Item.Roles;
            foreach (var hiddenRole in hiddenRoles)
            {
                item.Roles.Add(hiddenRole);
            }

            // Metadatos (añadimos los de tipo fichero que no se han actualizado, ya que solo vendrán con valor cuando se sustituye el fichero)
            foreach (var fieldValue in item.Content.FieldValues)
            {
                if ((fieldValue.Field.Type == FieldType.File || fieldValue.Field.Type == FieldType.Flash || fieldValue.Field.Type == FieldType.Image || fieldValue.Field.Type == FieldType.Video) && !Item.Content.FieldValues.Contains(fieldValue))
                {
                    Item.Content.FieldValues.Add(fieldValue);
                }
            }

            // Actualizamos campos variables
            foreach (var fieldValue in Item.Content.FieldValues)
            {
                item.Content.SetFieldValue(fieldValue.Field, fieldValue.Value);
            }

        }

        public override void Validate(Controller controller)
        {
            var userService = ServiceLocator.Current.GetInstance<IUserService>();

            base.Validate(controller);

            if (GlobalSettings.Current.HasOrganizationsHierarchy && Item.Parent == null && Item.Code != Organization.RootCode)
            {
                controller.ModelState.AddModelError("parentId", controller.S("OrganizationParent"));
            }

        }

        public override RouteValueDictionary GetFormRouteValues()
        {
            return new RouteValueDictionary { { "Id", this.Item.Code }, { "SelectedTab", SelectedTab } };
        }

        public static string ViewOrganization(Guid idOrg)
        {
            var _userService = ServiceLocator.Current.GetInstance<IUserService>();
            var organization = _userService.GetOrganization(idOrg);
            if (organization != null)
            {
                return organization.Name;
            }

            return string.Empty;

        }
    }
}
