namespace Adapting.Network.Binders
{
    using System;
    using System.Threading;
    using System.Web;
    using System.Web.Mvc;
    using Core.Contents;
    using Core.Membership;
    using Core.Web.Binding;
    using Models;

    public class CommentFormViewModelBinder : IFilteredModelBinder
    {
        public IContentService ContentService { get; set; }
        public IUserService UserService { get; set; }

        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            var model = bindingContext.Model as CommentFormViewModel ?? new CommentFormViewModel();

            model.Item = new Comment();

            model.Item.UserName = HttpContext.Current.User.Identity.Name;

            model.User = UserService.GetUser(model.Item.UserName);

            model.Item.Content = helper.BindEntityByGuidOrString("Id", x => ContentService.GetContent(x), z => ContentService.GetContentByCode(z));
            model.Item.Date = DateTime.Now;
            model.Item.Language = Thread.CurrentThread.CurrentCulture.Name;
            model.Item.Text = helper.BindText("commentText");
        
			model.Item.IdAnnex = helper.BindGuid("IdAnnex");
            return model;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(CommentFormViewModel));
        }
    }
}
