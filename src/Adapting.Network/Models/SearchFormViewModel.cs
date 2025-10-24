using Lucene.Net.Index;

namespace Adapting.Network.Models
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Web.Mvc;
    using Common.Lucene;
    using Core.Membership;
    using Core.Web.Models;
    using Core.Web.Search;
    using Web.Models;
    using Common.Interfaces;
    using Core.Search;
    using Core.Web.Extensions;
    using Core.Web.Helpers;
    using Core.Web.Models.Search;
    using Lucene.Net.Search;


    public class SearchFormViewModel : BaseViewModel, IViewModel
    {

        public IDictionary<string, string> KnownEntities { get; set; }
        public SavedSearch SavedSearch { get; set; }
        
        /// <summary>
        /// Indica si el usuario actual tiene permiso para editar la búsqueda guardada
        /// </summary>
        public bool CanEditSavedSearch { get; set; }

        public bool CanCreateSavedSearch { get; set; }

        public bool hideEditSearch { get; set; }

        public IDictionary<string, string> entities { get; set; }
        public IDictionary<string, string> Operators { get; set; }
        public IDictionary<string, string> Criterions { get; set; }
        public Type Entity { get; set; }
        public IModule Module { get; set; }
        public string RawEntity { get; set; }
        public Query Query
        {
            get
            {
                IsQueryBuilded = true;
                return GetQuery();
            }
        }

        public bool IsQueryBuilded { get; set; }

        public string QueryString
        {
            get
            {
                return "";
            }
        }

        public bool CountLuceneOrAbox { get; set; }
        private Query GetQuery()
        {
            var contextOperator = this.Operator == "Or" ? BooleanClause.Occur.SHOULD : BooleanClause.Occur.MUST;
            BooleanQuery booleanQuery = null;
            BooleanQuery.SetMaxClauseCount(int.MaxValue);
            List<Query> SpMetadata = new List<Query>();
            foreach (var criteria in this.Criterias)
            {
                if (criteria is SpecificMetadataCriteriaModel)
                {
                    if (booleanQuery == null)
                    {
                        booleanQuery = new BooleanQuery(true);
                    }
                    ((SpecificMetadataCriteriaModel)criteria).initializeResultQuery(booleanQuery);
                    #pragma warning disable S1481 // Unused local variables should be removed
                    Query criteriaQuery = criteria.Query;
                    #pragma warning restore S1481 // Unused local variables should be removed
                }
                else
                {
                    var criteriaQuery = criteria.Query;

                    if (criteriaQuery != null)
                    {
                        if (booleanQuery == null)
                        {
                            booleanQuery = new BooleanQuery(true);
                        }

                        if (criteria.SelectedOperator == OperatorSearchType.NotEqual ||
                            criteria.SelectedOperator == OperatorSearchType.NotContains)
                        {
                            booleanQuery.Add(criteriaQuery, BooleanClause.Occur.MUST_NOT);
                        }
                        else
                        {
                            booleanQuery.Add(criteriaQuery, contextOperator);
                        }
                    }
                }
            }

            return booleanQuery != null && string.IsNullOrEmpty(booleanQuery.ToString()) ? null : booleanQuery;
        }

        public IList<ICriteriaModel> Criterias { get; set; }
        public ICriteriaModel SpecificMetadataCriteria
        {
            get { return this.Criterias.Where(x => x.Name == "SpecificMetadata").FirstOrDefault(); }
        }

        public ICriteriaModel FileCriteria
        {
            get
            {
                return this.Criterias.Where(x => x.GetType() == typeof(FileCriteriaModel)).FirstOrDefault();
            }
        }
        public SearchResultsModel ResultModel { get; set; }
        public string Operator { get; set; }
        public string ModuleName { get; set; }
        public string EntityName { get; set; }
        public bool UpdateForm { get; set; }

        public string SelectedCriterions { get; set; }
        public string SelectedOperations { get; set; }
        public string SelectedValues { get; set; }
        public string drwMetadata { get; set; }
        public string drwSpecificMetadata { get; set; }
        public string drwTypesSpecificMetadata { get; set; }

        public void Validate(Controller controller)
        {
            if (this.UpdateForm)
            {
                controller.ModelState.AddModelError("Update", controller.Resource("Core, Updating"));
            }
            if (this.Entity == null)
            {
                controller.ModelState.AddModelError("Entity", controller.Resource("Core, NoEntity"));
            }
            if (this.Criterias != null && this.Criterias.Count > 0)
            {
                foreach (var criteria in this.Criterias)
                {
                    criteria.ValidateModel(controller);
                }

            }
            else
            {
                controller.ModelState.AddModelError("Criterias", controller.Resource("Core, NoCriteras"));
            }
        }

        public string GetQueryString(HtmlHelper helper)
        {
            var sb = new StringBuilder();
            foreach (var criteria in Criterias)
            {
                if (criteria.Query != null)
                {
                    if (sb.Length == 0)
                    {
                        sb.AppendFormat("{0}", criteria.GetQueryString(helper));
                    }
                    else
                    {
                        sb.AppendFormat(", <strong>{0}</strong> {1}", this.Operator, criteria.GetQueryString(helper));
                    }


                }

            }

            return sb.ToString();
        }

        public void Load(Controller controller)
        {
            this.Operators = new Dictionary<string, string> { { "And", controller.Resource("Core, All") }, { "Or", controller.Resource("Core, Anyof") } };

            this.entities = SearchHelper.GetModuleEntities(this.Module, controller);

            if (this.Criterias != null)
            {
                foreach (var criteria in this.Criterias)
                {
                    criteria.LoadModel(controller);
                }
            }
        }

        #region IViewModel
        public ListInfo ListInfo { get; set; }

        public string FormAction
        {
            get { throw new System.NotImplementedException(); }
            set { throw new System.NotImplementedException(); }
        }

        public string[] Cultures
        {
            get { throw new System.NotImplementedException(); }
            set { throw new System.NotImplementedException(); }
        }

        public NHibernate.Validator.Engine.InvalidValue[] Validate()
        {
            throw new System.NotImplementedException();
        }

        #endregion
    }
}
