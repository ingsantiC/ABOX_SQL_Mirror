namespace Adapting.Network.Binders
{
    using System.Web.Mvc;
    using Core.Membership;
    using Core.Web.Binding;
    using Core.Web.Settings;
    using Models.Portal;
    using System;

    public class StatsResetViewModelBinder : IFilteredModelBinder
    {
        public IUserService UserService { get; set; }

        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            var model = bindingContext.Model as StatsResetViewModel ?? new StatsResetViewModel();

            model.LimitDate = DateTime.Now.AddMonths(-GlobalSettings.Current.NumMonthAllowResetStats);

            model.StartDate = helper.BindNullableDateTime("startDate");

            model.EndDate = helper.BindNullableDateTime("endDate") ?? model.LimitDate;

            model.User = helper.BindEntityByGuid("id", x => UserService.GetUser(x));
            
            return model;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(StatsResetViewModel));
        }
    }
}
