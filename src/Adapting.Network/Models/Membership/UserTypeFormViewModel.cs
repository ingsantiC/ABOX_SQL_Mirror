namespace Adapting.Network.Models.Membership
{
    using System;
    using System.Collections.Generic;
    using System.Web;
    using Core.Membership;
    using Core.Metadata;
    using Core.Web.Models;
    using System.Linq;
    using Core.Web.Extensions;
    using Microsoft.Practices.ServiceLocation;
    using Web.Models.Contents;

    public class UserTypeFormViewModel : FormViewModel<UserType, Guid>
    {
        public HttpPostedFileBase Image { get; set; }
        public string[] Cultures { get; set; }

        public SchemaViewModel SchemaViewModel { get; set; }
        
        public IList<Schema> Schemas { get; set; }

        public string SchemasIds { get; set; }

        /// <summary>
        /// Hay que realizar acciones si se ha cambiado el modo de un tipo
        /// </summary>
        public bool IsPassivePreviousMode { get; set; }

        public override bool IsNew()
        {
            return this.Id == Guid.Empty;
        }

        public override void UpdateItem(UserType item)
        {
            item.Code = Item.Code;
            item.Description = Item.Description;
            item.Name = Item.Name;            
            item.Workflow = Item.Workflow;
            item.IsPassive = Item.IsPassive;
            item.IsProtected = Item.IsProtected;
            if (Item.Image != Guid.Empty)
            {
                item.Image = Item.Image;
            }
        }

        public override void Validate(System.Web.Mvc.Controller controller)
        {
            base.Validate(controller);

            var userService = ServiceLocator.Current.GetInstance<IUserService>();

            if (userService.FindAllUserTypes().Count(x => x.Code == this.Item.Code && x.Id!=this.Id) > 0)
            {
                controller.ModelState.AddModelError("code", controller.S("CodeEntity", "Messages", controller.S("UserType", "Core").ToLower()));
            }

            // Si el tipo es Activo, validamos usuarios máximos permitidos por licencia
            if (!IsNew() && !Item.IsPassive)
            {
                // Comprobamos si antes era pasivo, si ya era un tipo activo no hace falta comprobar nada
                var userType = userService.GetUserType(this.Id);

                if (userType != null && userType.IsPassive != Item.IsPassive)
                {
                    var numMaxAcitveUsers = userService.GetMaxActiveUsersByLicense();

                    // -1 indica que no  hay límite
                    if (numMaxAcitveUsers != -1)
                    {
                        var numCurrentActiveUsers = userService.GetUsers().Count(x => !x.UserType.IsPassive);

                        if ((userType.Users.Count + numCurrentActiveUsers) > numMaxAcitveUsers)
                        {
                            controller.ModelState.AddModelError("mode", controller.S("LicenseMaxActiveUsersMessage", "Configuration"));
                        }
                    }
                }
            }
        }
    }
}
