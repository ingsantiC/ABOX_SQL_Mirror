using Adapting.Common.Attributes;
using Adapting.Core.Web.Models.Search;

namespace Adapting.Core.Web.Helpers
{
    using System;
    using System.Globalization;
    using System.Linq;
    using System.Collections.Generic;
    using System.Reflection;
    using System.Web.Mvc;

    using Adapting.Common;

    using Binding;
    using Common.Interfaces;
    using Common.Providers;
    using Core.Metadata;
    using Extensions;
    using Lucene.Net.Index;
    using Lucene.Net.QueryParsers;
    using Lucene.Net.Search;
    using Models;
    using NHibernate.Search.Attributes;
    using Parsers;

    public static class SearchHelper
    {

        public static IDictionary<string, string> GetModuleEntities(IModule module, Controller controller)
        {
            var result = new Dictionary<string, string>();
            if (module != null)
            {
                // TODO :: Esto se podrá quitar cuando se junte Network con Core
                var moduleName = module.Name;
                if (moduleName == "Network")
                {
                    moduleName = "Core";
                }

                foreach (var key in EntityRegistry.GetKeys(moduleName))
                {

                    result.Add(key, controller.Resource(string.Format("{0}, {1}", moduleName, key)));
                }
            }
            return result;
        }

        public static IList<ICriteriaModel> GetCriterionsByEntity(Type entity)
        {
            if (entity == null)
            {
                throw new ArgumentOutOfRangeException(nameof(entity));

            }

            var result = new List<ICriteriaModel>();
            var dicProperties = new Dictionary<string, List<ICriteriaModel>>();
            foreach (var property in entity.GetProperties(BindingFlags.Public | BindingFlags.Instance))
            {
                var isVisible = property.GetCustomAttributes(typeof(HideSearchFieldAttribute), true).Count() <= 0;
                if (property.GetCustomAttributes(typeof(FieldAttribute), false).Count() > 0 && isVisible)
                {
                    var listCriteriaModel = new List<ICriteriaModel>();

                    var criteriaModel = CriteriaModelFactory.Create(property);

                    if (criteriaModel != null)
                    {
                        if (criteriaModel.GetType()==typeof(FileCriteriaModel))
                        {
                            var fileNameCriteriaModel = CriteriaModelFactory.CreateStringCriteriaModel("FileName");

                            if (fileNameCriteriaModel!=null)
                            {
                                listCriteriaModel.Add(fileNameCriteriaModel);
                            }

                            var fileExtensionCriteriaModel = CriteriaModelFactory.CreateStringCriteriaModel("FileExtension");

                            if (fileExtensionCriteriaModel != null)
                            {
                                listCriteriaModel.Add(fileExtensionCriteriaModel);
                            }
                            
                        }

                        if (criteriaModel.GetType() == typeof (MetadataCriteriaModel))
                        {
                            if (entity.GetProperty("EntityType") != null || entity.GetProperty("UserType") != null || entity.GetProperty("OrganizationType") != null)
                            {
                                if (!dicProperties.ContainsKey(property.Name))
                                    dicProperties.Add(property.Name, new List<ICriteriaModel>() { criteriaModel });
                            }
                        }
                        else
                        {
                            if (string.Equals(property.Name, "mainFile", StringComparison.OrdinalIgnoreCase))
                            {
                                if (!dicProperties.ContainsKey(property.Name))
                                    listCriteriaModel.Add(criteriaModel);
                                    dicProperties.Add(property.Name, listCriteriaModel);

                            }
                            else
                            {
                                if (!dicProperties.ContainsKey(property.Name))
                                    dicProperties.Add(property.Name, new List<ICriteriaModel>() { criteriaModel });
                            }
                        }
                    }
                }

            }

            if (entity.Name.ToLower() == "document")
            {
                result = PropertiesOrder(dicProperties, true);
            }
            else
            {
                result = PropertiesOrder(dicProperties);
            }
                
            if (result.Where(x => x.Name == "Metadata").FirstOrDefault() != null)
            {
                var criteriaModel = CriteriaModelFactory.CreateSpecificMetadatCriteriaModel();

                if (criteriaModel != null)
                {
                    result.Add(criteriaModel);
                }
            }

            return result;
        }

        private static List<ICriteriaModel> PropertiesOrder(Dictionary<string, List<ICriteriaModel>> dicProperties, bool showOfficialDate=false)
        {
            var result = new List<ICriteriaModel>();
            var globalSetting = Settings.GlobalSettings.Current;

            if (dicProperties.ContainsKey(SearchHelperArgs.Code))
            {
                foreach (var item in dicProperties[SearchHelperArgs.Code])
                {
                    result.Add(item);
                }
            }

            if (dicProperties.ContainsKey(SearchHelperArgs.Title))
            {
                foreach (var item in dicProperties[SearchHelperArgs.Title])
                {
                    result.Add(item);
                }
            }

            if (dicProperties.ContainsKey(SearchHelperArgs.Author))
            {
                foreach (var item in dicProperties[SearchHelperArgs.Author])
                {
                    result.Add(item);
                }
            }

            if (dicProperties.ContainsKey(SearchHelperArgs.Description))
            {
                foreach (var item in dicProperties[SearchHelperArgs.Description])
                {
                    result.Add(item);
                }
            }

            if (dicProperties.ContainsKey(SearchHelperArgs.EntityType))
            {
                foreach (var item in dicProperties[SearchHelperArgs.EntityType])
                {
                    result.Add(item);
                }
            }

            if (dicProperties.ContainsKey(SearchHelperArgs.Folder))
            {
                foreach (var item in dicProperties[SearchHelperArgs.Folder])
                {
                    result.Add(item);
                }
            }

            if (dicProperties.ContainsKey(SearchHelperArgs.WorkflowState))
            {
                foreach (var item in dicProperties[SearchHelperArgs.WorkflowState])
                {
                    result.Add(item);
                }
            }

            if (dicProperties.ContainsKey(SearchHelperArgs.Keywords))
            {
                foreach (var item in dicProperties[SearchHelperArgs.Keywords])
                {
                    result.Add(item);
                }
            }

            if (dicProperties.ContainsKey(SearchHelperArgs.Mode))
            {
                foreach (var item in dicProperties[SearchHelperArgs.Mode])
                {
                    result.Add(item);
                }
            }

            if (dicProperties.ContainsKey(SearchHelperArgs.VersionLabel))
            {
                foreach (var item in dicProperties[SearchHelperArgs.VersionLabel])
                {
                    result.Add(item);
                }
            }

            if (dicProperties.ContainsKey(SearchHelperArgs.TrdVersion))
            {
                foreach (var item in dicProperties[SearchHelperArgs.TrdVersion])
                {
                    result.Add(item);
                }
            }

            if (dicProperties.ContainsKey(SearchHelperArgs.IsRecord))
            {
                foreach (var item in dicProperties[SearchHelperArgs.IsRecord])
                {
                    result.Add(item);
                }
            }

            if (dicProperties.ContainsKey(SearchHelperArgs.DateCreated))
            {
                foreach (var item in dicProperties[SearchHelperArgs.DateCreated])
                {
                    result.Add(item);
                }
            }

            if (dicProperties.ContainsKey(SearchHelperArgs.DateModified))
            {
                foreach (var item in dicProperties[SearchHelperArgs.DateModified])
                {
                    result.Add(item);
                }
            }

            if (showOfficialDate == true && globalSetting.ShowOfficialDate == true && dicProperties.ContainsKey(SearchHelperArgs.OfficialDate))
            {
                foreach (var item in dicProperties[SearchHelperArgs.OfficialDate])
                {
                    result.Add(item);
                }
            }

            foreach (var dicProperty in dicProperties)
            {
                if (dicProperty.Key.Equals(SearchHelperArgs.Code) || dicProperty.Key.Equals(SearchHelperArgs.Title) || dicProperty.Key.Equals(SearchHelperArgs.Author)
                    || dicProperty.Key.Equals(SearchHelperArgs.Description) || dicProperty.Key.Equals(SearchHelperArgs.EntityType) || dicProperty.Key.Equals(SearchHelperArgs.Folder)
                    || dicProperty.Key.Equals(SearchHelperArgs.WorkflowState) || dicProperty.Key.Equals(SearchHelperArgs.WorkflowState) || dicProperty.Key.Equals(SearchHelperArgs.Keywords)
                    || dicProperty.Key.Equals(SearchHelperArgs.Mode) || dicProperty.Key.Equals(SearchHelperArgs.VersionLabel)  || dicProperty.Key.Equals(SearchHelperArgs.IsRecord)
                    || dicProperty.Key.Equals(SearchHelperArgs.DateCreated) || dicProperty.Key.Equals(SearchHelperArgs.DateModified) || dicProperty.Key.Equals(SearchHelperArgs.OfficialDate) || dicProperty.Key.Equals(SearchHelperArgs.TrdVersion))
                {
                    continue;
                }

                foreach (var item in dicProperties[dicProperty.Key])
                {
                    result.Add(item);
                }
            }

            return result;
        }

        public static Query BindQuery(string criterions, BooleanClause.Occur contextOperator, ModelBindingHelper helper, ICustomFieldService customFieldService)
        {
            return BindQuery(criterions, contextOperator, helper, customFieldService, CultureInfo.InvariantCulture);
        }

        public static Query BindQuery(string criterions, BooleanClause.Occur contextOperator, ModelBindingHelper helper, ICustomFieldService customFieldService, CultureInfo currentCulture)
        {
            var vCriterions = criterions.Split(',');

            if (vCriterions.Count() == 1)
            {
                var queryOperator = helper.BindText("operator_" + vCriterions[0]);
                return GetQuery(vCriterions[0], helper, queryOperator, customFieldService, currentCulture);

            }

            var booleanQuery = new BooleanQuery(true);

            foreach (var criteria in vCriterions)
            {
                var queryOperator = helper.BindText("operator_" + criteria);
                var query = GetQuery(criteria, helper, queryOperator, customFieldService, currentCulture);

                if (query != null)
                {
                    booleanQuery.Add(query, queryOperator == "noteq" ? BooleanClause.Occur.MUST_NOT : contextOperator);
                }
            }

            return booleanQuery;
        }

        public static Query GetQuery(string criteria, ModelBindingHelper helper, string queryOperator, ICustomFieldService customFieldService, CultureInfo currentCulture)
        {
            var criteriaName = criteria;

            var value = helper.BindText("value_" + criteria).Trim();

            if (!string.IsNullOrEmpty(value))
            {
                if (criteria == "Metadata" || criteria == "SpecificMetadata")
                {
                    var fieldId = helper.BindInt("drw" + criteria);
                    var field = customFieldService.GetField(fieldId);

                    if (field != null)
                    {
                        criteriaName = string.Format("{0}.{1}", field.Schema.Code, field.Code);
                    }
                }

                switch (queryOperator)
                {
                    case "contains":
                        var booleanQuery = new BooleanQuery(true);
                        foreach (var str in value.Split(' '))
                        {
                            var tq = new TermQuery(new Term(criteriaName, string.Format("*{0}*", QueryParser.Escape(str))));
                            booleanQuery.Add(tq, BooleanClause.Occur.SHOULD);
                        }
                        return booleanQuery;

                    case "noteq":
                        return new TermQuery(new Term(criteriaName, QueryParser.Escape(value)));

                    case "prefix":
                        return new PrefixQuery(new Term(criteriaName, QueryParser.Escape(value)));

                    case "range":
                        var valueTo = helper.BindText("value_" + criteria + "_to");
                        DateTime dateValue, dateValueTo;

                        if (DateTime.TryParse(value, currentCulture.DateTimeFormat, DateTimeStyles.None, out dateValue) && DateTime.TryParse(valueTo, currentCulture.DateTimeFormat, DateTimeStyles.None, out dateValueTo))
                        {
                            var termFrom = new Term(criteriaName, dateValue.Date.ToString("yyyyMMddHHmmss", CultureInfo.InvariantCulture));
                            var termTo = new Term(criteriaName, dateValueTo.Date.ToString("yyyyMMddHHmmss", CultureInfo.InvariantCulture));

                            return new RangeQuery(termFrom, termTo, true);
                        }

                        return new RangeQuery(new Term(criteriaName, QueryParser.Escape(value)), new Term(criteriaName, QueryParser.Escape(valueTo)), true);

                    case "eq":
                        var q = new PhraseQuery();
                        foreach (var str in value.Split(' '))
                        {
                            q.Add(new Term(criteriaName, QueryParser.Escape(str)));
                        }
                        return q;
                }
            }
            return null;
        }

        public static string BindOperations(string criterions, ModelBindingHelper helper)
        {
            var operations = "";

            foreach (var criteria in criterions.Split(','))
            {
                var operation = helper.BindText("operator_" + criteria);
                operations += operation + ",";
            }

            if (!string.IsNullOrEmpty(operations))
            {
                operations = operations.Substring(0, operations.Length - 1);
            }

            return operations;
        }

        public static string BindValues(string criterions, ModelBindingHelper helper)
        {
            var values = "";

            foreach (var criteria in criterions.Split(','))
            {
                var value = helper.BindText("value_" + criteria);
                var valueTo = helper.BindText("value_" + criteria + "_to");
                if (!string.IsNullOrEmpty(valueTo))
                {
                    value = value + "_" + valueTo;
                }
                values += value + ",";
            }

            if (!string.IsNullOrEmpty(values))
            {
                values = values.Substring(0, values.Length - 1);
            }

            return values;
        }        
    }

    internal class SearchHelperArgs
    {
        public const string Code = "Code";
        public const string Title = "Title";
        public const string Author = "Author";
        public const string Description = "Description";
        public const string EntityType = "EntityType";
        public const string Folder = "Folder";
        public const string WorkflowState = "WorkflowState";
        public const string Keywords = "Keywords";
        public const string Mode = "Mode";
        public const string VersionLabel = "VersionLabel";
        public const string TrdVersion = "TrdVersionId";
        public const string IsRecord = "IsRecord";
        public const string DateCreated = "DateCreated";
        public const string DateModified = "DateModified";
        public const string OfficialDate = "OfficialDate";
    }
}
