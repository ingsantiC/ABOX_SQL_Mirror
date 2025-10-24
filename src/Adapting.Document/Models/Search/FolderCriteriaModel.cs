namespace Adapting.Document.Models.Search
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.Composition;
    using System.Text;
    using System.Web.Mvc;
    using Common.Lucene;
    using Core.Web.Attributes;
    using Core.Web.Binding;
    using Core.Web.Extensions;
    using Core.Web.Models;
    using Core.Web.Models.Search;
    using Domain;
    using Lucene.Net.Index;
    using Lucene.Net.QueryParsers;
    using Lucene.Net.Search;
    using Microsoft.Practices.ServiceLocation;
    using Services;

    [CriteriaModel(typeof(Folder), typeof(FolderCriteriaModel), Description = "Criterio de búsqueda por carpeta")]
    public class FolderCriteriaModel : BaseCriteriaModel, ICriteriaModel
    {
        private IDictionary<OperatorSearchType, string> operators;
        private string moduleName;
        private string name;
        private IDocumentService documentService;
        public Folder SelectedFolder { get; set; }

        [ImportingConstructor]
        public FolderCriteriaModel()
        {
            this.name = "Folder";
        }

        public FolderCriteriaModel(string name)
        {
            this.name = name;
            this.documentService = ServiceLocator.Current.GetInstance<IDocumentService>();
        }

        public override IDictionary<OperatorSearchType, string> Operators
        {
            get
            {
                return this.operators;
            }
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
                if (this.SelectedFolder != null)
                {
                    switch (this.SelectedOperator)
                    {
                        case OperatorSearchType.Contains:
                        case OperatorSearchType.NotContains:
                            var booleanQuery = new BooleanQuery(true);
                            var tq = new TermQuery(new Term(name, this.SelectedFolder.Id.ToString()));
                            var tqParents = new TermQuery(new Term("Parents", this.SelectedFolder.Id.ToString()));
                            booleanQuery.Add(tq,BooleanClause.Occur.SHOULD);
                            booleanQuery.Add(tqParents, BooleanClause.Occur.SHOULD);
                            return booleanQuery;
                        case OperatorSearchType.Equal:
                        case OperatorSearchType.NotEqual:
                            return new TermQuery(new Term(name, this.SelectedFolder.Id.ToString()));
                    }
                   

                }
                return null;
            }
        }

        public string ViewName
        {
            get { return "FolderCriteria"; }
        }

        public string GetQueryString(HtmlHelper helper)
        {
            if (this.SelectedFolder == null)
            {
                return string.Empty;
            }

            var sb = new StringBuilder();

            sb.AppendFormat("<strong>{0}</strong> ", helper.Resource(this.Label));

            string operatorSearch = string.Empty;

            switch (this.SelectedOperator)
            {
                case OperatorSearchType.Equal:
                    operatorSearch = helper.Resource("Core, Equal");
                    break;
                case OperatorSearchType.NotEqual:
                    operatorSearch = helper.Resource("Core, Different");
                    break;
                case OperatorSearchType.Contains:
                    operatorSearch = helper.Resource("Core, ContainsValue");
                    break;
                case OperatorSearchType.NotContains:
                    operatorSearch = helper.Resource("Core, NotContainsValue");
                    break;
            }

            sb.AppendFormat("<strong>{0}</strong>: ", operatorSearch);


            sb.Append(this.SelectedFolder.Title.SingleString);


            return sb.ToString();
        }

        public override void BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            this.SelectedFolder = helper.BindEntityByGuid("hFolderId", x => documentService.GetFolder(x));
            this.SelectedOperator = string.IsNullOrEmpty(helper.BindText("operator_" + this.Name)) ? OperatorSearchType.None : (OperatorSearchType)Enum.Parse(typeof(OperatorSearchType), helper.BindText("operator_" + this.Name));
        }

        public override void LoadModel(Controller controller)
        {
            this.operators = new Dictionary<OperatorSearchType, string>
                            {
                                {OperatorSearchType.Equal, controller.Resource("Core, Equal")},
                                {OperatorSearchType.NotEqual, controller.Resource("Core, Different")},
                                {OperatorSearchType.Contains, controller.Resource("Core, ContainsValue")},
                                {OperatorSearchType.NotContains, controller.Resource("Core, NotContainsValue")}
                            };
        }
    }
}
