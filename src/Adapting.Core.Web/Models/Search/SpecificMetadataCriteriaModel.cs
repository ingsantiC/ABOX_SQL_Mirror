namespace Adapting.Core.Web.Models.Search
{
    using Common;
    using Common.Util;
    using Membership;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.Composition;
    using System.Globalization;
    using System.Linq;
    using System.Text;
    using System.Web.Mvc;


    using Attributes;
    using Binding;
    using Common.Lucene;
    using Core.Metadata;
    using Core.Search;
    using Extensions;

    using Lucene.Net.Index;
    using Lucene.Net.Search;
    using Microsoft.Practices.ServiceLocation;
    using System.Web.Mvc.Html;

    [CriteriaModel(typeof(SpecificMetadataCriteriaModel), typeof(SpecificMetadataCriteriaModel), Description = "Criterio de búsqueda por metadatos.")]
    public class SpecificMetadataCriteriaModel : BaseCriteriaModel, ICriteriaModel
    {
        private string entity;
        public IList<MetadataCriteriaPair> MetadataCriterias;
        public int MetadataCount { get; set; }
        public IList<EntityTypeBase> AllTypes { get; set; }
        public ICustomFieldService CustomFieldService { get; set; }
        private BooleanClause.Occur contextOperator;
        private string operatorName;
        public bool IsComposite { get; set; }
        public IEnumerable<Schema> Schemas { get; set; }
        private BooleanQuery resultQuery;

        public string Name
        {
            get { return "SpecificMetadata"; }
        }

        public string Label
        {
            get { return "Core, SearchableMetadata"; }
        }

        public void initializeResultQuery(BooleanQuery booleanQuery)
        {
            resultQuery = booleanQuery;
        }

        public Query Query
        {
            get
            {

                if (MetadataCriterias != null && MetadataCriterias.Count > 0)
                {
                    foreach (var pair in MetadataCriterias)
                    {
                        if (pair.SelectedField != null)
                        {
                            var criteriaName = string.Format("{0}.{1}", pair.SelectedField.Schema.Code, pair.SelectedField.Code);

                            Query fieldQuery;

                            if (pair.SelectedField.Type == FieldType.Date)
                            {
                                var validateInitDate = ValidateSelectedOperatorDate(pair.Value, pair);
                                var validateEndtDate = ValidateSelectedOperatorDate(pair.ValueTo, pair);

                                if (validateInitDate || validateEndtDate)
                                {
                                    DateTime initDate, endDate = new DateTime();

                                    DateTime? initDateValue = null;
                                    DateTime? endDateValue = null;

                                    DateTime dateTo = DateTime.MaxValue;
                                    DateTime date = DateTime.MinValue;

                                    if (DateTime.TryParse(pair.Value, out initDate))
                                    {
                                        initDateValue = initDate;
                                    }

                                    if (DateTime.TryParse(pair.ValueTo, out endDate))
                                    {
                                        endDateValue = endDate;
                                    }

                                    if (pair.SelectedOperator == OperatorSearchType.Between)
                                    {
                                        if (string.IsNullOrEmpty(pair.Value))
                                        {
                                            initDateValue = date;
                                        }

                                        if (string.IsNullOrEmpty(pair.ValueTo))
                                        {
                                            endDateValue = dateTo;
                                        }
                                    }

                                    DateTime? initTimeValue = null;
                                    DateTime? endTimeValue = null;

                                    initTimeValue = pair.InitTime;
                                    endTimeValue = pair.EndTime;


                                    fieldQuery = SearchUtils.GetDateTimeQuery(initDateValue, endDateValue, pair.SelectedOperator, criteriaName, pair.SelectedRelativeOperator, pair.Days, pair.SelectedRelativeBetweenOperator, pair.SelectedRelativeBetweenToOperator, initTimeValue, endTimeValue);

                                    resultQuery = resultQuery ?? new BooleanQuery();

                                    resultQuery.Add(fieldQuery, this.contextOperator);
                                }
                            }
                            else if (pair.SelectedField.Type == FieldType.AdvancedDate)
                            {
                                var validateInitDate = ValidateSelectedOperatorDate(pair.Value, pair);
                                var validateEndtDate = ValidateSelectedOperatorDate(pair.ValueTo, pair);

                                if (validateInitDate || validateEndtDate)
                                {
                                    DateTime initDate2, endDate2 = new DateTime();

                                    DateTime? initDateValue2 = null;
                                    DateTime? endDateValue2 = null;

                                    DateTime dateTo = DateTime.MaxValue;
                                    DateTime date = DateTime.MinValue;

                                    if (DateTime.TryParse(pair.Value, out initDate2))
                                    {
                                        initDateValue2 = initDate2;
                                    }

                                    if (DateTime.TryParse(pair.ValueTo, out endDate2))
                                    {
                                        endDateValue2 = endDate2;
                                    }

                                    if (pair.SelectedOperator == OperatorSearchType.Between)
                                    {
                                        if (string.IsNullOrEmpty(pair.Value))
                                        {
                                            initDateValue2 = date;
                                        }

                                        if (string.IsNullOrEmpty(pair.ValueTo))
                                        {
                                            endDateValue2 = dateTo;
                                        }
                                    }

                                    DateTime? initTimeValue2 = null;
                                    DateTime? endTimeValue2 = null;

                                    initTimeValue2 = pair.InitTime;
                                    endTimeValue2 = pair.EndTime;

                                    fieldQuery = SearchUtils.GetDateTimeQuery(initDateValue2, endDateValue2, pair.SelectedOperator, criteriaName, pair.SelectedRelativeOperator, pair.Days, pair.SelectedRelativeBetweenOperator, pair.SelectedRelativeBetweenToOperator, initTimeValue2, endTimeValue2);

                                    resultQuery = resultQuery ?? new BooleanQuery();

                                    resultQuery.Add(fieldQuery, this.contextOperator);
                                }
                            }
                            else if (pair.SelectedField.Type == FieldType.Currency || pair.SelectedField.Type == FieldType.Decimal)
                            {
                                if (!ValidateSelectedOperatorContains(pair.Value, pair.SelectedOperator))
                                {
                                    decimal mind;
                                    decimal? mindValue = null;
                                    decimal? maxdValue = null;


                                    if (decimal.TryParse(pair.Value, out mind))
                                    {
                                        mindValue = mind;
                                    }

                                    if (!string.IsNullOrEmpty(pair.ValueTo))
                                    {
                                        decimal maxd;
                                        if (decimal.TryParse(pair.ValueTo, out maxd))
                                        {
                                            maxdValue = maxd;
                                        }
                                    }

                                    fieldQuery = SearchUtils.GetDecimalQuery(mindValue, maxdValue, pair.SelectedOperator, criteriaName);

                                    resultQuery = resultQuery ?? new BooleanQuery();

                                    resultQuery.Add(fieldQuery, this.contextOperator);
                                }
                            }
                            else if (pair.SelectedField.Type == FieldType.Int)
                            {
                                if (!ValidateSelectedOperatorContains(pair.Value, pair.SelectedOperator))
                                {
                                    /* TODO :: Tiquet #2731, no busaca en metadatos numéricos*/
                                    int min;

                                    int? minValue = null;
                                    int? maxValue = null;

                                    if (int.TryParse(pair.Value, out min))
                                    {
                                        minValue = min;
                                    }

                                    if (!string.IsNullOrEmpty(pair.ValueTo))
                                    {
                                        int max;
                                        if (int.TryParse(pair.ValueTo, out max))
                                        {
                                            maxValue = max;
                                        }
                                    }


                                    fieldQuery = SearchUtils.GetIntQuery(minValue, maxValue, pair.SelectedOperator, criteriaName, pair.SelectedField.Type);

                                    resultQuery = resultQuery ?? new BooleanQuery();

                                    resultQuery.Add(fieldQuery, this.contextOperator);
                                }
                            }
                            else if (pair.SelectedField.Type == FieldType.Boolean)
                            {
                                resultQuery = GetBooleanQuery(pair, criteriaName, resultQuery, contextOperator);
                            }
                            else if (pair.SelectedField.Type == FieldType.List || pair.SelectedField.Type == FieldType.MasterList)
                            {

                                resultQuery = GetListQuery(pair, criteriaName, resultQuery, contextOperator);
                            }
                            else if (pair.SelectedField.Type == FieldType.OrganizationDataBaseLink || pair.SelectedField.Type == FieldType.CustomOrganizationDataBaseLink)
                            {
                                resultQuery = GetOrganizationDataBaseLinkQuery(pair, criteriaName, resultQuery, contextOperator);
                            }
                            else if (pair.SelectedField.Type == FieldType.ContactDataBaseLink)
                            {
                                resultQuery = GetContactDataBaseLinkQuery(pair, criteriaName, resultQuery, contextOperator);
                            }
                            else if (pair.SelectedField.Type == FieldType.RoleLink)
                            {
                                resultQuery = GetRoleLinkQuery(pair, criteriaName, resultQuery, contextOperator);
                            }
                            else if (pair.SelectedField.Type == FieldType.Memo || pair.SelectedField.Type == FieldType.String )
                            {
                                resultQuery = GetStringQuery(pair, criteriaName, resultQuery, contextOperator);
                            }
                            else if (pair.SelectedField.Type == FieldType.LibMath)
                            {
                                resultQuery = GetLibMathQuery(pair, criteriaName, resultQuery, contextOperator);

                            }
                            else
                            {
                                resultQuery = GetDefaultQuery(pair, criteriaName, resultQuery, contextOperator);
                            }
                        }
                    }

                    return resultQuery;
                }

                return null;
            }
        }

        private BooleanQuery GetBooleanQuery(MetadataCriteriaPair pair, string criteriaName, BooleanQuery resultQueryIn, BooleanClause.Occur contextOperatorIn)
        {

            BooleanQuery result = resultQueryIn ?? new BooleanQuery();
            switch (pair.SelectedOperator)
            {
                case OperatorSearchType.Equal:

                    var valueEqual = string.IsNullOrEmpty(pair.Value) ? FieldType.BooleanEmptyIndex : pair.Value;

                    var fieldQuery =
                        new TermQuery(
                            new Term(
                                criteriaName,
                                string.Format(CultureInfo.CurrentCulture, pair.Value.Contains(' ') ? "*{0}*" : "{0}", valueEqual)));

                    result.Add(fieldQuery, contextOperatorIn);
                    return result;

                case OperatorSearchType.NotEqual:

                    var subResultQuery = new BooleanQuery();

                    if (pair.Value == "true" || string.IsNullOrEmpty(pair.Value))
                    {
                        Query emptyQuery = new TermQuery(new Term(criteriaName, string.Format(CultureInfo.CurrentCulture, "false")));
                        subResultQuery.Add(emptyQuery, BooleanClause.Occur.SHOULD);
                    }

                    if (pair.Value == "false" || string.IsNullOrEmpty(pair.Value))
                    {
                        Query emptyQuery = new TermQuery(new Term(criteriaName, string.Format(CultureInfo.CurrentCulture, "true")));
                        subResultQuery.Add(emptyQuery, BooleanClause.Occur.SHOULD);
                    }

                    if (pair.Value == "true" || pair.Value == "false")
                    {
                        Query emptyQuery = new TermQuery(new Term(criteriaName, string.Format(CultureInfo.CurrentCulture, FieldType.BooleanEmptyIndex)));
                        subResultQuery.Add(emptyQuery, BooleanClause.Occur.SHOULD);
                    }

                    result.Add(subResultQuery, BooleanClause.Occur.MUST);
                    return result;
                    
                default:
                    return resultQueryIn;
            }
        }

        private BooleanQuery GetListQuery(MetadataCriteriaPair pair, string criteriaName, BooleanQuery resultQueryIn, BooleanClause.Occur contextOperatorIn)
        {
            BooleanQuery result = resultQueryIn ?? new BooleanQuery();
            Query fieldQuery;

            switch (pair.SelectedOperator)
            {
                case OperatorSearchType.Equal:
                case OperatorSearchType.NotEqual:

                    fieldQuery =
                        new TermQuery(
                            new Term(
                                criteriaName,
                                string.Format(CultureInfo.CurrentCulture,
                                    pair.Value.Contains(' ') ? "*{0}*" : "{0}",
                                    pair.Value)));


                    result.Add(fieldQuery,
                        pair.SelectedOperator == OperatorSearchType.Equal
                            ? contextOperatorIn
                            : BooleanClause.Occur.MUST_NOT);
                    return result;

                case OperatorSearchType.Contains:

                    if (!ValidateSelectedOperatorContains(pair.Value, pair.SelectedOperator))
                    {
                        foreach (var item in pair.Value.Split(' '))
                        {
                            fieldQuery = SearchUtils.CreateContainsTermQuery(criteriaName, item);

                            result.Add(fieldQuery, contextOperatorIn);
                        }
                        return result;
                    }

                    return resultQueryIn;
                default:
                    return resultQueryIn;
            }
        }

        private BooleanQuery GetStringQuery(MetadataCriteriaPair pair, string criteriaName, BooleanQuery resultQueryIn, BooleanClause.Occur contextOperatorIn)
        {
            var result = resultQueryIn ?? new BooleanQuery();
            Query fieldQuery;

            switch (pair.SelectedOperator)
            {
                case OperatorSearchType.Contains:

                    if (!ValidateSelectedOperatorContains(pair.Value, pair.SelectedOperator))
                    {
                        var queryIn = new BooleanQuery();
                        foreach (var str in new QueryStringParser().Parse(pair.Value))
                        {
                            fieldQuery = SearchUtils.CreateContainsTermQueryAlternative(criteriaName, str);
                            queryIn.Add(fieldQuery, BooleanClause.Occur.SHOULD);
                        }
                        result.Add(queryIn, contextOperatorIn);
                        return result;
                    }
                    return resultQueryIn;

                case OperatorSearchType.Equal:

                    fieldQuery =
                        new TermQuery(
                            new Term(
                                criteriaName,
                                string.Format(CultureInfo.CurrentCulture, pair.Value.Contains(' ') ? "*{0}*" : "{0}", pair.Value.ToLower())));
                    result.Add(fieldQuery, contextOperatorIn);
                    return result;

                case OperatorSearchType.NotEqual:

                    fieldQuery =
                        new TermQuery(
                            new Term(
                                criteriaName,
                                string.Format(CultureInfo.CurrentCulture, pair.Value.Contains(' ') ? "*{0}*" : "{0}", pair.Value.ToLower())));
                    result.Add(fieldQuery, BooleanClause.Occur.MUST_NOT);
                    return result;

                default:
                    return resultQueryIn;
            }
        }


        private BooleanQuery GetLibMathQuery(MetadataCriteriaPair pair, string criteriaName, BooleanQuery resultQueryIn, BooleanClause.Occur contextOperatorIn)
        {
            var result = resultQueryIn ?? new BooleanQuery();
            Query fieldQuery;

            switch (pair.SelectedOperator)
            {
                case OperatorSearchType.Contains:

                    if (!ValidateSelectedOperatorContains(pair.Value, pair.SelectedOperator))
                    {
                        var queryIn = new BooleanQuery();
                        
                            fieldQuery = SearchUtils.CreateContainsTermQueryAlternative(criteriaName, pair.Value);
                            queryIn.Add(fieldQuery, BooleanClause.Occur.SHOULD);
                        
                        result.Add(queryIn, contextOperatorIn);
                        return result;
                    }
                    return resultQueryIn;

                case OperatorSearchType.Equal:

                    fieldQuery =
                        new TermQuery(
                            new Term(
                                criteriaName,
                                string.Format(CultureInfo.CurrentCulture, pair.Value.Contains(' ') ? "*{0}*" : "{0}", pair.Value.ToLower())));
                    result.Add(fieldQuery, contextOperatorIn);
                    return result;

                case OperatorSearchType.NotEqual:

                    fieldQuery =
                        new TermQuery(
                            new Term(
                                criteriaName,
                                string.Format(CultureInfo.CurrentCulture, pair.Value.Contains(' ') ? "*{0}*" : "{0}", pair.Value.ToLower())));
                    result.Add(fieldQuery, BooleanClause.Occur.MUST_NOT);
                    return result;

                default:
                    return resultQueryIn;
            }
        }

        private BooleanQuery GetDefaultQuery(MetadataCriteriaPair pair, string criteriaName, BooleanQuery resultQueryIn, BooleanClause.Occur contextOperatorIn)
        {
            var result = resultQueryIn ?? new BooleanQuery();
            Query fieldQuery;

            switch (pair.SelectedOperator)
            {
                case OperatorSearchType.Equal:

                    fieldQuery = SearchUtils.CreatePhraseQuery(criteriaName, pair.Value);
                    result.Add(fieldQuery, contextOperatorIn);
                    return result;

                case OperatorSearchType.Contains:

                    if (!ValidateSelectedOperatorContains(pair.Value, pair.SelectedOperator))
                    {
                        var stringList = new QueryStringParser().Parse(pair.Value);
                        var queryin = new BooleanQuery();
                        foreach (var item in stringList)
                        {
                            fieldQuery = SearchUtils.CreateContainsTermQuery(criteriaName, item);
                            queryin.Add(fieldQuery, BooleanClause.Occur.SHOULD);
                        }
                        result.Add(queryin, contextOperatorIn);
                        return result;
                    }
                    return resultQueryIn;

                case OperatorSearchType.NotEqual:

                    fieldQuery =
                        new TermQuery(
                            new Term(
                                criteriaName,
                                string.Format(CultureInfo.CurrentCulture, pair.Value.Contains(' ') ? "*{0}*" : "{0}", pair.Value)));

                    result.Add(fieldQuery, BooleanClause.Occur.MUST_NOT);
                    return result;

                default:
                    return resultQueryIn;
            }
        }

        private BooleanQuery GetOrganizationDataBaseLinkQuery(MetadataCriteriaPair pair, string criteriaName, BooleanQuery resultQueryIn, BooleanClause.Occur contextOperatorIn)
        {
            var result = resultQueryIn ?? new BooleanQuery();

            var userService = ServiceLocator.Current.GetInstance<IUserService>();

            var term = new BooleanQuery();

            Organization organization = null;

            var orgList = pair.Value.Split(',');
            if (orgList.Length == 1)
            {
                var cleanDirtString = pair.Value.TrimStart("o_".ToCharArray());

                organization = Guid.TryParse(cleanDirtString, out var guid) ? userService.GetOrganization(guid) : userService.GetOrganization(cleanDirtString);

                if (organization != null)
                {
                    var q1 = new TermQuery(
                                    new Term(
                                        criteriaName, organization.Id.ToString()));

                    var q2 = new TermQuery(
                                    new Term(
                                        criteriaName, organization.Code));

                    term.Add(q1, BooleanClause.Occur.SHOULD);
                    term.Add(q2, BooleanClause.Occur.SHOULD);
                }
                else
                {
                    var q1 = new TermQuery(
                                    new Term(
                                        criteriaName, string.Empty));

                    term.Add(q1, BooleanClause.Occur.SHOULD);
                }
            }

            Query fieldQuery;

            switch (pair.SelectedOperator)
            {
                case OperatorSearchType.Equal:
                case OperatorSearchType.Contains:
                    if (organization != null)
                    {
                        result.Add(term, contextOperatorIn);
                        return result;
                    }
                    return resultQueryIn;
                case OperatorSearchType.Someone:

                    var OrganizationDataBaseLinkContains = new BooleanQuery();
                    var stringList = pair.Value.Split(',');
                    foreach (var item in stringList)
                    {
                        var cleanDirtString = item.TrimStart("o_".ToCharArray());

                        fieldQuery = SearchUtils.CreateContainsTermQuery(criteriaName, cleanDirtString);
                        OrganizationDataBaseLinkContains.Add(fieldQuery, BooleanClause.Occur.SHOULD);

                        var org = Guid.TryParse(cleanDirtString, out Guid guidId) ? userService.GetOrganization(guidId) : userService.GetOrganization(cleanDirtString);
                        if (org != null)
                        {
                            var fieldQueryCode = SearchUtils.CreateContainsTermQuery(criteriaName, org.Code);
                            OrganizationDataBaseLinkContains.Add(fieldQueryCode, BooleanClause.Occur.SHOULD);
                        }
                    }
                    result.Add(OrganizationDataBaseLinkContains, BooleanClause.Occur.MUST);
                    return result;

                case OperatorSearchType.NotEqual:
                   
                    result.Add(term, BooleanClause.Occur.MUST_NOT);
                    return result;

                default:
                    return resultQueryIn;
            }
        }

        private BooleanQuery GetContactDataBaseLinkQuery(MetadataCriteriaPair pair, string criteriaName, BooleanQuery resultQueryIn, BooleanClause.Occur contextOperatorIn)
        {
            var result = resultQueryIn ?? new BooleanQuery();

            var userService = ServiceLocator.Current.GetInstance<IUserService>();

            var term = new BooleanQuery();

            BaseContact contact = null;

            var orgList = pair.Value.Split(',');
            if (orgList.Length == 1)
            {
                var cleanDirtString = pair.Value.TrimStart("o_".ToCharArray());

                contact = Guid.TryParse(cleanDirtString, out var guid) ? CustomFieldService.GetContactByType(guid, pair.SelectedField.MinValue) : null;

                if (contact != null)
                {
                    var q1 = new TermQuery(
                                    new Term(
                                        criteriaName, contact.Id.ToString()));

                    var q2 = new TermQuery(
                                    new Term(
                                        criteriaName, contact.Code));

                    term.Add(q1, BooleanClause.Occur.SHOULD);
                    term.Add(q2, BooleanClause.Occur.SHOULD);
                }
                else
                {
                    var q1 = new TermQuery(
                                    new Term(
                                        criteriaName, string.Empty));

                    term.Add(q1, BooleanClause.Occur.SHOULD);
                }
            }

            Query fieldQuery;

            switch (pair.SelectedOperator)
            {
                case OperatorSearchType.Equal:
                case OperatorSearchType.Contains:
                    if (contact != null)
                    {
                        result.Add(term, contextOperatorIn);
                        return result;
                    }
                    return resultQueryIn;
                case OperatorSearchType.Someone:

                    var ContactDataBaseLinkContains = new BooleanQuery();
                    var stringList = pair.Value.Split(',');
                    foreach (var item in stringList)
                    {
                        var cleanDirtString = item.TrimStart("o_".ToCharArray());

                        fieldQuery = SearchUtils.CreateContainsTermQuery(criteriaName, cleanDirtString);
                        ContactDataBaseLinkContains.Add(fieldQuery, BooleanClause.Occur.SHOULD);

                        var cont = Guid.TryParse(cleanDirtString, out var guidId) ? CustomFieldService.GetContactByType(guidId, pair.SelectedField.MinValue) : null;
                        if (cont != null)
                        {
                            var fieldQueryCode = SearchUtils.CreateContainsTermQuery(criteriaName, cont.Code);
                            ContactDataBaseLinkContains.Add(fieldQueryCode, BooleanClause.Occur.SHOULD);
                        }
                    }
                    result.Add(ContactDataBaseLinkContains, BooleanClause.Occur.MUST);
                    return result;

                case OperatorSearchType.NotEqual:

                    result.Add(term, BooleanClause.Occur.MUST_NOT);
                    return result;

                default:
                    return resultQueryIn;
            }
        }

        private BooleanQuery GetRoleLinkQuery(MetadataCriteriaPair pair, string criteriaName, BooleanQuery resultQueryIn, BooleanClause.Occur contextOperatorIn)
        {
            var result = resultQueryIn ?? new BooleanQuery();
            Query fieldQuery;

            switch (pair.SelectedOperator)
            {
                case OperatorSearchType.Equal:

                    fieldQuery = SearchUtils.CreatePhraseQuery(criteriaName, pair.Value);
                    result.Add(fieldQuery, contextOperatorIn);
                    return result;

                case OperatorSearchType.Someone:

                    var roleLinkSomeone = new BooleanQuery();
                    var stringListSomeone = pair.Value.Split(',');
                    foreach (var item in stringListSomeone)
                    {
                        fieldQuery = SearchUtils.CreateContainsTermQuery(criteriaName, item);
                        roleLinkSomeone.Add(fieldQuery, BooleanClause.Occur.SHOULD);
                    }
                    result.Add(roleLinkSomeone, BooleanClause.Occur.MUST);
                    return result;

                case OperatorSearchType.Contains:
                    if (!ValidateSelectedOperatorContains(pair.Value, pair.SelectedOperator))
                    {
                        var roleLinkContains = new BooleanQuery();
                        var stringList = pair.Value.Split(',');
                        foreach (var item in stringList)
                        {
                            fieldQuery = SearchUtils.CreateContainsTermQuery(criteriaName, item);
                            roleLinkContains.Add(fieldQuery, BooleanClause.Occur.MUST);
                        }
                        result.Add(roleLinkContains, BooleanClause.Occur.MUST);
                        return result;
                    }

                    return resultQueryIn;

                case OperatorSearchType.NotEqual:

                    fieldQuery =
                        new TermQuery(
                            new Term(
                                criteriaName,
                                string.Format(CultureInfo.CurrentCulture, pair.Value.Contains(' ') ? "*{0}*" : "{0}", pair.Value)));
                    result.Add(fieldQuery, BooleanClause.Occur.MUST_NOT);
                    return result;

                case OperatorSearchType.Current:

                    var rlUserService = ServiceLocator.Current.GetInstance<IUserService>();
                    var user = rlUserService.GetUser(System.Web.HttpContext.Current.User.Identity.Name);
                    StringBuilder sb = new StringBuilder();
                    sb.Append("u_" + user.Id);
                    var tstringList = new QueryStringParser().Parse(sb.ToString());
                    foreach (var str in tstringList)
                    {
                        var tq = SearchUtils.CreateContainsTermQuery(criteriaName, str);
                        result.Add(tq, BooleanClause.Occur.SHOULD);
                    }
                    return result;

                default:
                    return resultQueryIn;
            }
        }

        private bool ValidateSelectedOperatorContains(string value, OperatorSearchType selectedOperator)
        {
            return selectedOperator == OperatorSearchType.Contains && string.IsNullOrEmpty(value);
        }
        private bool ValidateSelectedOperatorDate(string value, MetadataCriteriaPair pair)
        {
            switch(pair.SelectedOperator)
            {
                case OperatorSearchType.Equal:
                case OperatorSearchType.NotEqual:
                case OperatorSearchType.Greater:
                case OperatorSearchType.GreaterOrEqual:
                case OperatorSearchType.Less:
                case OperatorSearchType.LessOrEqual:
                case OperatorSearchType.Between:
                    return !string.IsNullOrEmpty(value);
                case OperatorSearchType.Relative:
                    return pair.SelectedRelativeOperator != OperatorRelativeSearchType.None;
                default:
                    return false;
            }
        }
        public string ViewName
        {
            get { return "SpecificMetadataCriteria"; }
        }

        [ImportingConstructor]
        public SpecificMetadataCriteriaModel()
        {

        }

        public SpecificMetadataCriteriaModel(string name)
        {
            CustomFieldService = ServiceLocator.Current.GetInstance<ICustomFieldService>();
        }

        public override void BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);
            operatorName = helper.BindText("operator");
            contextOperator = operatorName == "Or" ? BooleanClause.Occur.SHOULD : BooleanClause.Occur.MUST;
            entity = helper.BindText("entity");
            MetadataCount = helper.BindInt("metadataCount");
            var intMetadataToDelete = helper.BindInt("selectedMetadataToDelete");
            int? metadataToDelete = intMetadataToDelete == 0 ? null : (int?)intMetadataToDelete;

            if (MetadataCriterias == null)
            {
                MetadataCriterias = new List<MetadataCriteriaPair>();
            }

            var keyCount = 0;

            for (int i = 0; i < MetadataCount; i++)
            {
                if (!metadataToDelete.HasValue || (i != metadataToDelete.Value))
                {
                    var metadataPair = new MetadataCriteriaPair
                                           {
                                               Order = keyCount,
                                               SelectedSchema = 
                                                   helper.BindEntityById(string.Format("drw_{1}_{0}", Name, i), x => CustomFieldService.GetSchema(x)),
                                               SelectedField =
                                                   helper.BindEntityById(string.Format("dvValue_{1}_{0}", Name, i), x => CustomFieldService.GetField(x)),
                                               SelectedOperator =
                                                   string.IsNullOrEmpty(helper.BindText(string.Format("operator_{1}_{0}", Name, i)))
                                                       ? OperatorSearchType.None
                                                       : (OperatorSearchType) Enum.Parse(typeof(OperatorSearchType), 
                                                                                         helper.BindText(string.Format("operator_{1}_{0}",
                                                                                         Name, i)))
                                           };


                    if (metadataPair.SelectedField != null)
                    {
                        var days = 0;
                        if (metadataPair.SelectedField.Type == FieldType.Boolean)
                        {
                            metadataPair.Value = helper.BindText(string.Format("value_{1}_{0}", Name, i));
                        }
                        else if (metadataPair.SelectedField.Type == FieldType.Date)
                        {
                            if (metadataPair.SelectedOperator == OperatorSearchType.Between)
                            {
                                metadataPair.ValueTo = helper.BindText(string.Format("value_{1}_{0}_to", Name, i));
                            }

                            metadataPair.InitDate = helper.BindNullableDateTime(string.Format(stringValue, Name));
                            metadataPair.EndDate = helper.BindNullableDateTime(string.Format(stringValueTo, Name));
                            metadataPair.SelectedRelativeOperator = string.IsNullOrEmpty(helper.BindText("operator_relative_" + i + "_" + this.Name)) ? OperatorRelativeSearchType.None : (OperatorRelativeSearchType)Enum.Parse(typeof(OperatorRelativeSearchType), helper.BindText("operator_relative_" + i + "_" + this.Name));
                            days = 0;
                            if (!string.IsNullOrEmpty(helper.BindText("value_days_" + i + "_" + this.Name)) && int.TryParse(helper.BindText("value_days_" + i + "_" + this.Name), out days))
                            {
                                days = int.Parse(helper.BindText("value_days_" + i + "_" + this.Name));
                            }
                            metadataPair.SelectedRelativeBetweenOperator = string.IsNullOrEmpty(helper.BindText("operator_between_relative_" + this.Name)) ? OperatorRelativeSearchType.None : (OperatorRelativeSearchType)Enum.Parse(typeof(OperatorRelativeSearchType), helper.BindText("operator_between_relative_" + this.Name));
                            metadataPair.SelectedRelativeBetweenToOperator = string.IsNullOrEmpty(helper.BindText("operator_between_to_relative_" + this.Name)) ? OperatorRelativeSearchType.None : (OperatorRelativeSearchType)Enum.Parse(typeof(OperatorRelativeSearchType), helper.BindText("operator_between_to_relative_" + this.Name));
                            metadataPair.InitTime = helper.BindNullableDateTime(string.Format(stringTimeValue, Name));
                            metadataPair.EndTime = helper.BindNullableDateTime(string.Format(stringTimeValueTo, Name));

                            metadataPair.Days = days;

                            metadataPair.Value = helper.BindText(string.Format("value_{1}_{0}", Name, i));
                        }
                        else if (metadataPair.SelectedField.Type == FieldType.Decimal || metadataPair.SelectedField.Type == FieldType.Int)
                        {
                            if (metadataPair.SelectedOperator == OperatorSearchType.Between)
                            {
                                metadataPair.ValueTo = helper.BindText(string.Format("value_{1}_{0}_to", Name, i));
                            }

                            metadataPair.Value = helper.BindText(string.Format("value_{1}_{0}", Name, i));
                        }
                        else if (metadataPair.SelectedField.Type == FieldType.AdvancedDate)
                        {

                            if (metadataPair.SelectedOperator == OperatorSearchType.Between)
                            {
                                metadataPair.ValueTo = helper.BindText(string.Format("value_{1}_{0}_to", Name, i));
                            }

                            metadataPair.InitDate = helper.BindNullableDateTime(string.Format(stringValue, Name));
                            metadataPair.EndDate = helper.BindNullableDateTime(string.Format(stringValueTo, Name));
                            metadataPair.SelectedRelativeOperator = string.IsNullOrEmpty(helper.BindText("operator_relative_" + i + "_" + this.Name)) ? OperatorRelativeSearchType.None : (OperatorRelativeSearchType)Enum.Parse(typeof(OperatorRelativeSearchType), helper.BindText("operator_relative_" + i + "_" + this.Name));
                            days = 0;
                            if (!string.IsNullOrEmpty(helper.BindText("value_days_" + i + "_" + this.Name)) && int.TryParse(helper.BindText("value_days_" + i + "_" + this.Name), out days))
                            {
                                days = int.Parse(helper.BindText("value_days_" + i + "_" + this.Name));
                            }
                            metadataPair.SelectedRelativeBetweenOperator = string.IsNullOrEmpty(helper.BindText("operator_between_relative_" + this.Name)) ? OperatorRelativeSearchType.None : (OperatorRelativeSearchType)Enum.Parse(typeof(OperatorRelativeSearchType), helper.BindText("operator_between_relative_" + this.Name));
                            metadataPair.SelectedRelativeBetweenToOperator = string.IsNullOrEmpty(helper.BindText("operator_between_to_relative_" + this.Name)) ? OperatorRelativeSearchType.None : (OperatorRelativeSearchType)Enum.Parse(typeof(OperatorRelativeSearchType), helper.BindText("operator_between_to_relative_" + this.Name));
                            metadataPair.InitTime = helper.BindNullableDateTime(string.Format(stringTimeValue, Name));
                            metadataPair.EndTime = helper.BindNullableDateTime(string.Format(stringTimeValueTo, Name));

                            metadataPair.Days = days;

                            metadataPair.Value = helper.BindText(string.Format("value_{1}_{0}", Name, i));
                        }
                        else
                        {
                            metadataPair.Value = helper.BindText(string.Format("value_{1}_{0}", Name, i));
                        }
                    }

                    MetadataCriterias.Add(metadataPair);
                    keyCount++;
                }
            }

            if (metadataToDelete.HasValue)
            {
                bindingContext.ModelState.SetModelValue("selectedMetadataToDelete", new ValueProviderResult("", "", CultureInfo.InvariantCulture));
                bindingContext.ModelState.SetModelValue("metadataCount", new ValueProviderResult(MetadataCriterias.Count, MetadataCriterias.Count.ToString(), CultureInfo.InvariantCulture));

                foreach (var pair in MetadataCriterias)
                {
                    var seletedSchemaId = pair.SelectedSchema != null
                                            ? pair.SelectedSchema.Id.ToString() : string.Empty;
                    var seletedFielId = pair.SelectedField != null
                                            ? pair.SelectedField.Id.ToString()
                                            : string.Empty;

                    bindingContext.ModelState.SetModelValue(string.Format("drw_{1}_{0}", Name, pair.Order), new ValueProviderResult(seletedSchemaId, seletedSchemaId, CultureInfo.InvariantCulture));
                    bindingContext.ModelState.SetModelValue(string.Format("dvValue_{1}_{0}", Name, pair.Order), new ValueProviderResult(seletedFielId, seletedFielId, CultureInfo.InvariantCulture));
                    bindingContext.ModelState.SetModelValue(string.Format("operator_{1}_{0}", Name, pair.Order), new ValueProviderResult(pair.SelectedOperator, pair.SelectedOperator.ToString(), CultureInfo.InvariantCulture));
                    bindingContext.ModelState.SetModelValue(string.Format("value_{1}_{0}", Name, pair.Order), new ValueProviderResult(pair.Value, pair.Value, CultureInfo.InvariantCulture));
                    bindingContext.ModelState.SetModelValue(string.Format("value_{1}_{0}_to", Name, pair.Order), new ValueProviderResult(pair.ValueTo, pair.ValueTo, CultureInfo.InvariantCulture));
                }
            }
        }

        public string GetQueryString(HtmlHelper helper)
        {
            var sb = new StringBuilder();

            foreach (var pair in MetadataCriterias)
            {
                if (pair.SelectedSchema != null && pair.SelectedField != null)
                {
                    if (pair.Order != 0)
                    {
                        sb.AppendFormat(", <strong>{0}</strong> ", operatorName);
                    }

                    switch (pair.SelectedOperator)
                    {
                        case OperatorSearchType.Greater:
                            sb.Append(string.Format("<strong>{0}</strong> <strong>{1}</strong> :  {2}", pair.SelectedField.Name.SingleString,
                                                 helper.Resource("Core, Greater").ToLower(), pair.SelectedField.ViewValue(helper, pair.Value,null)));
                            break;
                        case OperatorSearchType.GreaterOrEqual:
                            sb.Append(string.Format("<strong>{0}</strong> <strong>{1}</strong> :  {2}", pair.SelectedField.Name.SingleString,
                                                 helper.Resource("Core, GreaterOrEqual").ToLower(),
                                                 pair.SelectedField.ViewValue(helper, pair.Value,null)));
                            break;
                        case OperatorSearchType.LessOrEqual:
                            sb.Append(string.Format("<strong>{0}</strong> <strong>{1}</strong> :  {2}", pair.SelectedField.Name.SingleString,
                                                 helper.Resource("Core, LessOrEqual").ToLower(), pair.SelectedField.ViewValue(helper, pair.Value,null)));
                            break;
                        case OperatorSearchType.Less:
                            sb.Append(string.Format("<strong>{0}</strong> <strong>{1}</strong> :  {2}", pair.SelectedField.Name.SingleString,
                                                 helper.Resource("Core, Less").ToLower(), pair.SelectedField.ViewValue(helper, pair.Value,null)));
                            break;
                        case OperatorSearchType.Between:
                            if (!string.IsNullOrEmpty(pair.ValueTo))
                            {
                                sb.Append( string.Format("<strong>{0}</strong> : {1} <strong>{2}</strong> {3}",
                                                     pair.SelectedField.Name.SingleString, pair.SelectedField.ViewValue(helper, pair.Value,null),
                                                     helper.Resource("Core, To").ToLower(), pair.SelectedField.ViewValue(helper, pair.ValueTo,null)));
                            }
                            break;
                        case OperatorSearchType.NotEqual:
                            sb.Append(string.Format("<strong>{0}</strong> : <strong>{1}</strong> : {2}", pair.SelectedField.Name.SingleString, helper.Resource("Core, Different", string.Empty).ToLower(), pair.SelectedField.ViewValue(helper, pair.Value, null)));
                            break;
                        case OperatorSearchType.Relative:
                            if (pair.SelectedRelativeOperator == OperatorRelativeSearchType.In ||
                                pair.SelectedRelativeOperator == OperatorRelativeSearchType.DaysAgo ||
                                pair.SelectedRelativeOperator == OperatorRelativeSearchType.InLessThan ||
                                pair.SelectedRelativeOperator == OperatorRelativeSearchType.InMoreThan ||
                                pair.SelectedRelativeOperator == OperatorRelativeSearchType.LessThanDaysAgo ||
                                pair.SelectedRelativeOperator == OperatorRelativeSearchType.MoreThanDaysAgo)
                            {
                                sb.Append(string.Format("<strong>{0} {1}:</strong> {2} {3} {4}", helper.Resource(this.Label), pair.SelectedField.Name.SingleString,
                                                 helper.Resource("Core, " + pair.SelectedRelativeOperator), pair.Days, helper.Resource("Core, Days")));
                                continue;
                            }
                            if (pair.SelectedRelativeOperator == OperatorRelativeSearchType.Between)
                            {
                                if (pair.InitTime.HasValue)
                                {
                                    if (pair.SelectedRelativeBetweenToOperator == OperatorRelativeSearchType.Now)
                                    {
                                        return string.Format("<strong>{0}</strong> : {1} {2} ({3}) <strong>{4}</strong> {5}",
                                                             helper.Resource(this.Label),
                                                             helper.Resource("Core, " + pair.SelectedRelativeOperator),
                                                             helper.Resource("Core, " + pair.SelectedRelativeBetweenOperator),
                                                             pair.InitTime.Value.ToString("H:mm"),
                                                             helper.Resource("Core, To").ToLower(),
                                                             helper.Resource("Core, " + pair.SelectedRelativeBetweenToOperator));
                                    }
                                    else
                                    {
                                        if (pair.EndTime.HasValue)
                                        {
                                            return string.Format("<strong>{0}</strong> : {1} {2} ({3}) <strong>{4}</strong> {5} ({6})",
                                                                 helper.Resource(this.Label),
                                                                 helper.Resource("Core, " + pair.SelectedRelativeOperator),
                                                                 helper.Resource("Core, " + pair.SelectedRelativeBetweenOperator),
                                                                 pair.InitTime.Value.ToString("H:mm"),
                                                                 helper.Resource("Core, To").ToLower(),
                                                                 helper.Resource("Core, " + pair.SelectedRelativeBetweenToOperator),
                                                                 pair.EndTime.Value.ToString("H:mm"));
                                        }
                                    }
                                }
                            }
                            return string.Format("<strong>{0} {1}: </strong> {2}",
                                                 helper.Resource(this.Label), pair.SelectedField.Name.SingleString,
                                                 helper.Resource("Core, " + pair.SelectedRelativeOperator));
                        case OperatorSearchType.Current:
                            sb.AppendFormat(" <strong>{0} {1}</strong> : {2}", helper.Resource("Core, Valueof"), pair.SelectedField.Name.SingleString, helper.Resource("Core, ContainsValue") + " (" + helper.Resource("Core, CurrentUSer") + ")");
                            break;
                        default:
                            if (pair.SelectedField.Type == FieldType.OrganizationDataBaseLink || pair.SelectedField.Type == FieldType.CustomOrganizationDataBaseLink)
                            {
                                var orgList = pair.Value.Split(',');
                                var orgResult = new List<string>();

                                foreach(var item in orgList)
                                {
                                    var cleanDirtString = item.TrimStart("o_".ToCharArray());
                                    orgResult.Add(pair.SelectedField.ViewValue(helper, cleanDirtString, null).ToString());
                                }

                                var resultFormat = orgResult.Count >= 1 ? string.Join(",", orgResult.ToArray()) : string.Empty;

                                sb.AppendFormat(" <strong>{0} {1}</strong> : {2}", helper.Resource("Core, Valueof"), pair.SelectedField.Name.SingleString, resultFormat);
                            }
                            else if (pair.SelectedField.Type == FieldType.ContactDataBaseLink)
                            {
                                var cList = pair.Value.Split(',');
                                var cResult = new List<string>();

                                foreach (var item in cList)
                                {
                                    StringBuilder stringBuilder = new StringBuilder();

                                    var cleanDirtString = item.TrimStart("o_".ToCharArray());
                                    BaseContact contact = null;
                                    foreach (var i  in pair.SelectedField.MinValue.Split(','))
                                    {
                                        contact = Guid.TryParse(cleanDirtString, out Guid gui) ? CustomFieldService.GetContactByType(gui, i) : null;
                                        if (contact != null) break;
                                    }
                                    
                                    if(contact != null)
                                    {
                                        StringBuilder stringBuilderC = new StringBuilder();

                                        stringBuilderC.Append(string.Format("{0}: {1}", helper.Resource("EspContact, IdNumber"), contact.Code));
                                        stringBuilderC.Append("<br/>");
                                        // Name
                                        var userContactLink = helper.ActionLink(contact.Name, "Show", contact.GetType().Name , new { area = contact.GetType().Name, id = contact.Id }, new { });
                                        stringBuilderC.Append(string.Format("{0}: {1}", helper.Resource("EspContact, Name"), userContactLink.ToHtmlString()));
                                        stringBuilderC.Append("<br/>");
                                        cResult.Add(new MvcHtmlString(stringBuilderC.ToString()).ToString());
                                    }
                                }

                                var resultFormat = cResult.Count >= 1 ? string.Join(",", cResult.ToArray()) : string.Empty;

                                sb.AppendFormat(" <strong>{0} {1}</strong> : {2}", helper.Resource("Core, Valueof"), pair.SelectedField.Name.SingleString, resultFormat);
                            }
                            else
                            {
                                sb.AppendFormat(" <strong>{0} {1}</strong> : {2}", helper.Resource("Core, Valueof"), pair.SelectedField.Name.SingleString, pair.SelectedField.ViewValue(helper, pair.Value, null));
                            }
                            break;
                    }
                    

                }


            }
            return sb.ToString();
        }

        private static IList<Field> GetAllFields(EntityTypeBase type, IList<Field> fields)
        {
            var propInfo = type.GetType().GetProperty("Parent");

            if (propInfo != null)
            {
                var parent = propInfo.GetValue(type, null);
                if (parent != null)
                {
                    fields = GetAllFields((EntityTypeBase)parent, fields);
                }
            }

            foreach (var schema in type.Schemas)
            {
                foreach (var field in schema.Fields.Where(x => x.Searchable))
                {
                    if (fields == null)
                    {
                        fields = new List<Field>();
                    }

                    if (!fields.Contains(field))
                    {
                        fields.Add(field);
                    }
                }
            }

            return fields;
        }

        private static IList<Field> GetAllFields(Schema schema, IList<Field> fields)
        {
            foreach (var field in schema.Fields.Where(x => x.Searchable))
            {
                if (fields == null)
                {
                    fields = new List<Field>();
                }

                if (!fields.Contains(field))
                {
                    fields.Add(field);
                }
            }

            return fields;
        }

        public override void LoadModel(Controller controller)
        {
            Schemas = CustomFieldService.FindSchemasByEntityName(entity).OrderBy(x => x.Position).ToList();

            Schemas = (from schema in Schemas
                       from field in schema.Fields
                       where field.Searchable
                       select schema).Distinct().ToList();

            if (MetadataCriterias != null)
            {
                if (MetadataCount > 0)
                {
                    foreach (var pair in MetadataCriterias)
                    {
                        if (pair.SelectedSchema != null)
                        {
                            pair.AllFields = GetAllFields(pair.SelectedSchema, pair.AllFields);

                            if (pair.AllFields != null)
                            {
                                pair.AllFields = pair.AllFields.OrderBy(x => x.Name).ToList();
                            }
                        }

                        if (pair.SelectedField != null)
                        {
                            if (pair.SelectedField.Type == FieldType.String || pair.SelectedField.Type == FieldType.Memo)
                            {
                                pair.operators = new Dictionary<OperatorSearchType, string> { { OperatorSearchType.Contains, controller.Resource("Core, ContainsValue") }, { OperatorSearchType.Equal, controller.Resource("Core, Equal") }, { OperatorSearchType.NotEqual, controller.Resource("Core, Different") } };
                            }
                            else if (pair.SelectedField.Type == FieldType.Date || pair.SelectedField.Type == FieldType.AdvancedDate)
                            {
                                pair.operators = new Dictionary<OperatorSearchType, string> { { OperatorSearchType.Equal, controller.Resource("Core, Equal") }, { OperatorSearchType.NotEqual, controller.Resource("Core, Different") }, { OperatorSearchType.Greater, controller.Resource("Core, Greater") }, { OperatorSearchType.GreaterOrEqual, controller.Resource("Core, GreaterOrEqual") }, { OperatorSearchType.LessOrEqual, controller.Resource("Core, LessOrEqual") }, { OperatorSearchType.Less, controller.Resource("Core, Less") }, { OperatorSearchType.Between, controller.Resource("Core, Between") }, { OperatorSearchType.Relative, controller.Resource("Core, Relative") } };
                                LoadRelativeOperators(controller, pair);
                            }
                            else if (pair.SelectedField.Type == FieldType.Int || pair.SelectedField.Type == FieldType.Decimal)
                            {
                                pair.operators = new Dictionary<OperatorSearchType, string> { { OperatorSearchType.Equal, controller.Resource("Core, Equal") }, { OperatorSearchType.NotEqual, controller.Resource("Core, Different") }, { OperatorSearchType.Greater, controller.Resource("Core, Greater") }, { OperatorSearchType.GreaterOrEqual, controller.Resource("Core, GreaterOrEqual") }, { OperatorSearchType.LessOrEqual, controller.Resource("Core, LessOrEqual") }, { OperatorSearchType.Less, controller.Resource("Core, Less") }, { OperatorSearchType.Between, controller.Resource("Core, Between") } };
                            }
                            else if (pair.SelectedField.Type == FieldType.Boolean)
                            {
                                pair.operators = new Dictionary<OperatorSearchType, string> { { OperatorSearchType.Equal, controller.Resource("Core, Equal") }, { OperatorSearchType.NotEqual, controller.Resource("Core, Different") } };
                            }
                            else if (pair.SelectedField.Type == FieldType.Organization)
                            {
                                pair.operators = new Dictionary<OperatorSearchType, string> { { OperatorSearchType.Equal, controller.Resource("Core, Equal") }, { OperatorSearchType.NotEqual, controller.Resource("Core, Different") } };
                            }
                            else if (pair.SelectedField.Type == FieldType.RoleLink)
                            {
                                pair.operators = new Dictionary<OperatorSearchType, string> { { OperatorSearchType.Equal, controller.Resource("Core, Equal") }, { OperatorSearchType.NotEqual, controller.Resource("Core, Different") }, { OperatorSearchType.Someone, controller.Resource("Core, Someone") }, { OperatorSearchType.Contains, controller.Resource("Core, ContainsValue") }, { OperatorSearchType.Current, controller.Resource("Core, ContainsValue") + " (" + controller.Resource("Core, CurrentUSer") + ")" } };
                            }
                            else if (pair.SelectedField.Type == FieldType.OrganizationDataBaseLink || pair.SelectedField.Type == FieldType.CustomOrganizationDataBaseLink)
                            {
                                pair.operators = new Dictionary<OperatorSearchType, string> { { OperatorSearchType.Someone, controller.Resource("Core, Someone") }, { OperatorSearchType.NotEqual, controller.Resource("Core, Different") } };
                            }
                            else if (pair.SelectedField.Type == FieldType.ContactDataBaseLink || pair.SelectedField.Type == FieldType.ContactDataBaseLink)
                            {
                                pair.operators = new Dictionary<OperatorSearchType, string> { { OperatorSearchType.Someone, controller.Resource("Core, Someone") }, { OperatorSearchType.NotEqual, controller.Resource("Core, Different") } };
                            }
                            else
                            {
                                pair.operators = new Dictionary<OperatorSearchType, string> { { OperatorSearchType.Contains, controller.Resource("Core, ContainsValue") }, { OperatorSearchType.Equal, controller.Resource("Core, Equal") }, { OperatorSearchType.NotEqual, controller.Resource("Core, Different") } };
                            }
                        }
                    }
                }
                else
                {
                    MetadataCriterias.Add(new MetadataCriteriaPair() { Order = 0 });
                }
            }
        }

        public string ModuleName
        {
            get;
            set;
        }

        public override IDictionary<OperatorSearchType, string> Operators
        {
            get
            {
                return new Dictionary<OperatorSearchType, string>();
            }
        }

        public void LoadRelativeOperators(Controller controller, MetadataCriteriaPair pair)
        {
            pair.RelativeOperators = new Dictionary<OperatorRelativeSearchType, string>
                            {
                                //Hoy
                                {OperatorRelativeSearchType.Today,controller.Resource("Core, Today")},
                                //Esta semana
                                {OperatorRelativeSearchType.ThisWeek,controller.Resource("Core, ThisWeek")},
                                //Este mes
                                {OperatorRelativeSearchType.ThisMonth,controller.Resource("Core, ThisMonth")},
                                //Este año
                                {OperatorRelativeSearchType.ThisYear,controller.Resource("Core, ThisYear")},
                                //En
                                {OperatorRelativeSearchType.In,controller.Resource("Core, In")},
                                //Hace
                                {OperatorRelativeSearchType.DaysAgo,controller.Resource("Core, DaysAgo")},
                                //En menos que
                                {OperatorRelativeSearchType.InLessThan,controller.Resource("Core, InLessThan")},
                                //En más que
                                {OperatorRelativeSearchType.InMoreThan,controller.Resource("Core, InMoreThan")},
                                //Hace Menos de
                                {OperatorRelativeSearchType.LessThanDaysAgo,controller.Resource("Core, LessThanDaysAgo")},
                                //Hace Más de
                                {OperatorRelativeSearchType.MoreThanDaysAgo,controller.Resource("Core, MoreThanDaysAgo")},
                                //Entre
                                {OperatorRelativeSearchType.Between,controller.Resource("Core, Between")}
                            };

            pair.RelativeBetweenOperators = new Dictionary<OperatorRelativeSearchType, string>
                            {
                                //Hoy
                                {OperatorRelativeSearchType.Today,controller.Resource("Core, Today")},
                                //Ayer
                                {OperatorRelativeSearchType.Yesterday,controller.Resource("Core, Yesterday")},
                                //Lunes pasado
                                {OperatorRelativeSearchType.LastMonday,controller.Resource("Core, LastMonday")},
                                //Martes pasado
                                {OperatorRelativeSearchType.LastTuesday,controller.Resource("Core, LastTuesday")},
                                //Miercoles pasado
                                {OperatorRelativeSearchType.LastWednesday,controller.Resource("Core, LastWednesday")},
                                //Jueves pasado
                                {OperatorRelativeSearchType.LastThursday,controller.Resource("Core, LastThursday")},
                                //Viernes pasado
                                {OperatorRelativeSearchType.LastFriday,controller.Resource("Core, LastFriday")},
                                //Sabado pasado
                                {OperatorRelativeSearchType.LastSaturday,controller.Resource("Core, LastSaturday")},
                                //Domingo pasado
                                {OperatorRelativeSearchType.LastSunday,controller.Resource("Core, LastSunday")}
                            };

            pair.RelativeBetweenToOperators = new Dictionary<OperatorRelativeSearchType, string>
                            {
                                //Now
                                {OperatorRelativeSearchType.Now,controller.Resource("Core, Now")},
                                //Hoy
                                {OperatorRelativeSearchType.Today,controller.Resource("Core, Today")},
                                //Ayer
                                {OperatorRelativeSearchType.Yesterday,controller.Resource("Core, Yesterday")},
                                //Lunes pasado
                                {OperatorRelativeSearchType.LastMonday,controller.Resource("Core, LastMonday")},
                                //Martes pasado
                                {OperatorRelativeSearchType.LastTuesday,controller.Resource("Core, LastTuesday")},
                                //Miercoles pasado
                                {OperatorRelativeSearchType.LastWednesday,controller.Resource("Core, LastWednesday")},
                                //Jueves pasado
                                {OperatorRelativeSearchType.LastThursday,controller.Resource("Core, LastThursday")},
                                //Viernes pasado
                                {OperatorRelativeSearchType.LastFriday,controller.Resource("Core, LastFriday")},
                                //Sabado pasado
                                {OperatorRelativeSearchType.LastSaturday,controller.Resource("Core, LastSaturday")},
                                //Domingo pasado
                                {OperatorRelativeSearchType.LastSunday,controller.Resource("Core, LastSunday")}
                            };
        }

        


    }
}