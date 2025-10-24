namespace Adapting.Core.Web.Models.Search
{
    using System.Collections.Generic;
    using System.ComponentModel.Composition;
    using System.Linq;
    using System.Web.Mvc;
    using Attributes;
    using Binding;
    using Common.Lucene;
    using Extensions;
    using Lucene.Net.Search;
    using Membership;
    using Microsoft.Practices.ServiceLocation;

    [CriteriaModel(typeof(Role), typeof(RolesCriteriaModel), Description = "Criterio de búsqueda por rol")]
    public class RolesCriteriaModel : BaseCriteriaModel, ICriteriaModel
    {
        [ImportingConstructor]
        public RolesCriteriaModel()
        {

        }

        public RolesCriteriaModel(string name)
        {
            this.UserService = ServiceLocator.Current.GetInstance<IUserService>();
        }

        public IUserService UserService { get; set; }

        private IDictionary<OperatorSearchType, string> operators;

        public string Name
        {
            get { return "Roles"; }
        }

        public string Label
        {
            get { return "Core, Roles"; }
        }

        public string ViewName
        {
            get { return "RolesCriteria"; }
        }

        public IList<Role> Roles { get; set; }
        public Role SelectedRole { get; set; }
        public string GetQueryString(HtmlHelper helper)
        {
            return string.Format("<strong>{0}</strong> : {1}", helper.Resource(this.Label), this.SelectedRole.Name);
        }

        public override void LoadModel(Controller controller)
        {
            this.Roles = UserService.FindAllRoles(false).ToList();
            operators = new Dictionary<OperatorSearchType, string>
                            {
                                {OperatorSearchType.Equal, controller.Resource("Core, Equal")},
                                {OperatorSearchType.NotEqual, controller.Resource("Core, Different")}
                            };
        }

        public override void BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);
            this.SelectedRole = helper.BindEntityByGuid(string.Format("value_{0}", Name), x => UserService.GetRole(x));
        }

        public Query Query
        {
            get
            {
                if (this.SelectedRole != null)
                {
                    return SearchUtils.CreateTermQuery(this.Name, this.SelectedRole.Id.ToString());
                }

                return null;
            }
        }

        public string ModuleName
        {
            get; set;
        }

        public override IDictionary<OperatorSearchType, string> Operators
        {
            get
            {
                return this.operators;
            }
        }
    }
}
