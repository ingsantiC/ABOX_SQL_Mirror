namespace Adapting.Network.Controllers
{
    using System.Collections.Generic;
    using System.Web.Mvc;
    using Common.Attributes;
    using Common.Exceptions;
    using Common.Interfaces;
    using Core.Web.ActionFilters;
    using Core.Web.Extensions;
    using Core.Web.Models;
    using Models;
    using IUserService=Core.Membership.IUserService;
    using Core.Membership;

    [Localization]
    [IsProtected]
    [ValidateInput(false)]
    public class AdvancedDialogsController : Controller
    {
        public IUserService UserService { get; set; }
        
        public IAuthorizationService AuthorizationService { get; set; }

        public ActionResult ShowAuthorizedUsersPopup(AuthorizedUserPopupViewModel model,ListInfo listInfo)
        {
            if (model.Content == null)
            {
                throw new ResourceNotFoundException();
            }

            var all = new List<User>();

            var allUsers = UserService.FindAllUsers();

            foreach (var user in allUsers)
            {
                var permissions = AuthorizationService.GetAllStaticPermissions(model.Content, user);

                if (permissions.Count > 0 && permissions[0].View)
                {
                    all.Add(user);
                }
            }

            model.All = all;

            model.Selected = new List<User>();
            model.ListInfo = listInfo;
            model.ListInfo.SetDefaults("FullName", false);


            model.Filter = BindFilter();

            if (model.Filter != null)
            {
                model.Filter.Validate();

                if (ModelState.IsValid)
                {
                    if (model.Filter.IsActive)
                    {
                        model.All = model.Filter.Apply(model.All);
                    }
                }
                else
                {
                    TempData["error"] = this.Resource("Messages, FilterError");
                }
            }

            foreach (var userId in model.SelectedIds.Split(','))
            {
                foreach (var user in model.All)
                {
                    if (userId == user.Id.ToString())
                    {
                        model.Selected.Add(user);
                        break;
                    }
                }
            }

            return View("AuthorizedUsersPopup", model);
        }

        private IViewFilter<User> BindFilter()
        {
            var filter = new AuthorizedUserPopupFilter();
            UpdateModel(filter);
            return filter;
        }
    }
}
