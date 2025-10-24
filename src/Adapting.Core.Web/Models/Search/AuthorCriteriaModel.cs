namespace Adapting.Core.Web.Models.Search
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.Composition;
    using System.Text;
    using System.Web.Mvc;
    using Attributes;
    using Binding;
    using Common.Lucene;
    using Extensions;
    using Lucene.Net.Search;
    using Membership;
    using Microsoft.Practices.ServiceLocation;

    [CriteriaModel(typeof(AuthorCriteriaModel), typeof(AuthorCriteriaModel), Description = "Criterio de búsqueda por autor")]
    public class AuthorCriteriaModel : BaseCriteriaModel, ICriteriaModel
    {
        private string moduleName;
        private string name;
        private IDictionary<OperatorSearchType, string> operators;
        private string operatorName;
        
        public IList<User> SelectedUsers { get; set; }
        public IUserService UserService { get; set; }


        [ImportingConstructor]
        public AuthorCriteriaModel()
        {
            
        }

        public AuthorCriteriaModel(string name)
        {
            this.name = "Author";
            this.UserService = ServiceLocator.Current.GetInstance<IUserService>();
        }

        public string ModuleName
        {
            get
            {
                if (this.moduleName == "Network")
                {
                    return "Core";
                }

                return moduleName;
            }
            set { this.moduleName = value; }
        }

        public string Name
        {
            get { return this.name; }
        }

        public string Label
        {
            get { return string.Format("{0}, {1}", ModuleName, name); }
        }


        public Query Query
        {
            get
            {
                if (this.SelectedUsers != null && this.SelectedUsers.Count > 0)
                {
                    var query = new BooleanQuery(true);
                    TermQuery tq;

                    foreach (var user in this.SelectedUsers)
                    {
                        tq = SearchUtils.CreateTermQuery(Name, user.UserName);
                        
                        switch (SelectedOperator)
                        {
                            case OperatorSearchType.Equal:
                                query.Add(tq, BooleanClause.Occur.MUST);
                                break;
                            case OperatorSearchType.Someone:
                                query.Add(tq, BooleanClause.Occur.SHOULD);
                                break;
                            case OperatorSearchType.Current:
                                query.Add(tq, BooleanClause.Occur.MUST);
                                break;
                        }
                    }

                    return query;
                }
                return null;
            }
        }

        public string ViewName
        {
            get { return "AuthorCriteria"; }
        }

        public string GetQueryString(HtmlHelper helper)
        {
            var sb = new StringBuilder();

            sb.AppendFormat("<strong>{0}</strong> ", helper.Resource(this.Label));

            var operatorSearch = string.Empty;

            switch (this.SelectedOperator)
            {
                case OperatorSearchType.Equal:
                    operatorSearch = helper.Resource("Core, Equal");
                    break;
                case OperatorSearchType.Someone:
                    operatorSearch = helper.Resource("Core, Someone");
                    break;
                case OperatorSearchType.Current:
                    operatorSearch = helper.Resource("Core, CurrentUser");
                    break;
            }

            sb.AppendFormat("<strong>{0}</strong>: ( ", operatorSearch);

            var sbValues = new StringBuilder();

            int count = 1;

            foreach (var user in this.SelectedUsers)
            {
                if (count != 1)
                {
                    sbValues.AppendFormat("<strong> {0} </strong> ", helper.Resource(string.Format("Core, {0}", operatorName)));
                }

                sbValues.Append(user.FullName);

                count++;
            }

            sb.AppendFormat(" {0} )", sbValues);

            return sb.ToString();
        }


        public override void BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);
            operatorName = helper.BindText("operator");
            this.SelectedUsers = helper.BindGuidList("hUsers", x => UserService.GetUser(x));
            this.SelectedOperator = string.IsNullOrEmpty(helper.BindText("operator_" + this.Name)) ? OperatorSearchType.None : (OperatorSearchType)Enum.Parse(typeof(OperatorSearchType), helper.BindText("operator_" + this.Name));
            if(this.SelectedOperator == OperatorSearchType.Current)
            {
                this.SelectedUsers.Add(UserService.GetUser(System.Web.HttpContext.Current.User.Identity.Name));
            }
        }

        public override void LoadModel(Controller controller)
        {
            operators = new Dictionary<OperatorSearchType, string>
                            {
                                {OperatorSearchType.Equal, controller.Resource("Core, Equal")},
                                {OperatorSearchType.Someone, controller.Resource("Core, Someone")},
                                {OperatorSearchType.Current, controller.Resource("Core, CurrentUSer")}
                            };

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
