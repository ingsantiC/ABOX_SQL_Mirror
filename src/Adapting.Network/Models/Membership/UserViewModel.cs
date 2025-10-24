namespace Adapting.Network.Web.Models.Membership
{
    using System;
    using System.Collections.Generic;
    using System.Web;
    using System.Web.Mvc;
    using Adapting.Core.Membership;
    using Adapting.Core.Web.Controllers;
    using Adapting.Core.Web.Extensions;
    using Adapting.Core.Web.Helpers;
    using Adapting.Core.Web.Models;
    using Helpers;
    using Microsoft.Practices.ServiceLocation;

    [Obsolete("Usar el form o el list")]
    public class UserViewModel : ViewModel<User, Guid>
    {
        private const int MaxPhotoSize = 102400;
        private const string ValidFormats = "jpg, png, gif";

        public UserViewModel()
        {
            HasUserTypes = true;
            HasUserGroups = true;
            HasOrganizations = true;
        }

        public IList<Role> Roles { get; set; }

        public IList<Organization> Organizations { get; set; }

        public IList<UserGroup> UserGroups { get; set; }

        public IList<UserType> UserTypes { get; set; }

        public bool HasUserTypes { get; set; }

        public bool HasUserGroups { get; set; }

        public bool HasOrganizations { get; set; }

        public string RolesNames { get; set; }

        public string RolesIds { get; set; }

        public string OrganizationsNames { get; set; }

        public string OrganizationsIds { get; set; }

        /// <summary>
        /// Obtiene o establece el filtro de búsqueda para el listado de usuarios
        /// </summary>
        public UserFilter Filter { get; set; }

        /// <summary>
        /// Obtiene o establece la imagen del usuario
        /// </summary>
        public HttpPostedFileBase Photo { get; set; }

        public override void Validate(Controller controller)
        {
            base.Validate(controller);

            // Validamos que no exista ya el nombre de usuario

            var userService = ServiceLocator.Current.GetInstance<IUserService>();

            bool validUsername = false;
            var users = userService.FindUsersByUserName(this.Item.UserName);

            if (this.Item.Id != Guid.Empty)
            {
                if (users.Count == 1 && (this.Item.Id == users[0].Id))
                {
                    validUsername = true;
                }
            }
            else
            {
                if (users.Count == 0)
                {
                    validUsername = true;
                }
            }

            if (!validUsername)
            {
                controller.ModelState.AddModelError("username", controller.Resource("Messages, NoValidUser"));
            }

            if (this.Photo != null)
            {
                if (this.Photo.ContentLength > MaxPhotoSize)
                {
                    controller.ModelState.AddModelError("photo", string.Format(controller.Resource("Messages, SizeMax"), MaxPhotoSize/1024, "Kb"));
                }

                if (this.Photo.ContentType != "image/gif" && this.Photo.ContentType != "image/jpg" &&
                    this.Photo.ContentType != "image/jpeg")
                {
                    controller.ModelState.AddModelError("photo", string.Format(controller.Resource("Messages, ValidFormat"), ValidFormats));
                }
            }

            if (this.Item.LogOnExpirationDate != null && this.Item.LogOnExpirationDate < DateTime.Now)
            {
                controller.ModelState.AddModelError("logOnExpirationDate", controller.Resource("Messages, DateAlert"));
            }

            if (this.Item.UserType == null)
            {
                controller.ModelState.AddModelError("userType", controller.Resource("Messages, UserTypeAlert"));
            }
            else
            {
                CustomFieldHelper.ValidateCustomFields(this.Item.Content, ((CommonController) controller).Form, controller.ModelState, controller.HttpContext.User);
            }
        }
    }
}
