namespace Adapting.Core.Web.Models.Search
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.Composition;
    using System.Web.Mvc;
    using Attributes;
    using Binding;
    using Common.Lucene;
    using Extensions;
    using Lucene.Net.Search;
    using Membership;
    using Microsoft.Practices.ServiceLocation;

    [CriteriaModel(typeof(Organization), typeof(OrganizationsCriteriaModel), Description = "Criterio de tipo texto")]
    public class OrganizationsCriteriaModel : BaseCriteriaModel, ICriteriaModel
    {
        private IDictionary<OperatorSearchType, string> operators;
        public IList<Organization> Organizations { get; set; }
        public Organization SelectedOrganization { get; set; }
        public IUserService UserService { get; set; }

        public string Name
        {
            get { return "Organizations"; }
        }

        public string Label
        {
            get { return "Core, Organization"; }
        }

        public Query Query
        {
            get
            {
                if (this.SelectedOrganization != null)
                {
                    return SearchUtils.CreateTermQuery(this.Name, this.SelectedOrganization.Id.ToString());
                }

                return null;
            }
        }

        public string ViewName
        {
            get { return "OrganizationsCriteria"; }
        }

        [ImportingConstructor]
        public OrganizationsCriteriaModel()
        {

        }

        public OrganizationsCriteriaModel(string name)
        {
            
            this.UserService = ServiceLocator.Current.GetInstance<IUserService>();
        }

        public string GetQueryString(HtmlHelper helper)
        {
            switch (this.SelectedOperator)
            {
                case OperatorSearchType.Equal:
                    return string.Format("<strong>{0}</strong> <strong>{1}</strong>: {2}", helper.Resource(this.Label), helper.Resource("Core, Equal").ToLower(), this.SelectedOrganization.Name);

                case OperatorSearchType.NotEqual:
                    return string.Format("<strong>{0}</strong> <strong>{1}</strong>: {2}", helper.Resource(this.Label), helper.Resource("Core, Different").ToLower(), this.SelectedOrganization.Name);

            }
            return string.Format("<strong>{0}</strong> : {1}", helper.Resource(this.Label), this.SelectedOrganization.Name);
        }

        public override void LoadModel(Controller controller)
        {
            this.Organizations = UserService.FindAllRootOrganizations();
            operators = new Dictionary<OperatorSearchType, string>
                            {
                                {OperatorSearchType.Equal, controller.Resource("Core, Equal")},
                                {OperatorSearchType.NotEqual, controller.Resource("Core, Different")}
                            };
        }
        public override void BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            this.SelectedOrganization = helper.BindEntityByGuid(string.Format(stringValue, this.Name), x => this.UserService.GetOrganization(x));
            this.SelectedOperator = string.IsNullOrEmpty(helper.BindText("operator_" + this.Name)) ? OperatorSearchType.None : (OperatorSearchType)Enum.Parse(typeof(OperatorSearchType), helper.BindText("operator_" + this.Name));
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
