namespace Adapting.Core.Web.Models
{
    using System.Collections;
    using System.Collections.Generic;
    using System.Linq;
    using System.Reflection;
    using Contents;
    using Core.Contents;
    using Microsoft.Practices.ServiceLocation;
    using Search;
    using Web.Search;
    using Core.Metadata;

    public static class CriteriaModelFactory
    {
        private static ICriteriaProvider provider;

        private const string WorkflowStatePropertyName = "WorkflowState";
        private const string AuthorPropertyName = "Author";
        private const string SpecificMetadataCriteriaName = "SpecificMetadata";
        private const string DocumentRegistryMode = "Mode";
        private const string TrdVersion = "TrdVersionId";

        private static ICriteriaProvider Provider
        {
            get
            {
                if (provider == null)
                {
                    return ServiceLocator.Current.GetInstance<CriteriaProvider>();
                }

                return provider;
            }
        }

        public static void SetCriteriaProvider(ICriteriaProvider criteriaProvider)
        {
            provider = criteriaProvider;
        }

        public static ICriteriaModel Create(PropertyInfo property)
        {
            if (property.PropertyType.IsGenericType)
            {
                var genericParameter = property.PropertyType.GetGenericArguments().FirstOrDefault();

                if (typeof(IDictionary<IProperty, IPropertyValue>).IsAssignableFrom(property.PropertyType))
                {
                    return Provider.GetCriteria(typeof(MetadataCriteriaModel), property.Name);
                }

                if (typeof(IEnumerable).IsAssignableFrom(property.PropertyType))
                {
                    return Provider.GetCriteria(genericParameter, property.Name);
                }


            }

            if (property.Name == DocumentRegistryMode)
            {
                return Provider.GetCriteria(typeof(ModeCriteriaModel), property.Name);
            }

            if (property.Name == AuthorPropertyName)
            {
                return Provider.GetCriteria(typeof (AuthorCriteriaModel), property.Name);
            }

            if (property.Name == WorkflowStatePropertyName)
            {
                return Provider.GetCriteria(typeof(WorkflowStateCriteriaModel), property.Name);
            }

            if (typeof(EntityTypeBase).IsAssignableFrom(property.PropertyType))
            {
                return Provider.GetCriteria(typeof(EntityTypeBase), property.Name);
            }

            if (property.Name == TrdVersion)
            {
                return Provider.GetCriteria(typeof(VersionTrdCriteriaModel), property.Name);
            }

            return Provider.GetCriteria(property.PropertyType, property.Name);
        }

        public static ICriteriaModel CreateSpecificMetadatCriteriaModel()
        {
            return Provider.GetCriteria(typeof(SpecificMetadataCriteriaModel), SpecificMetadataCriteriaName);
        }

        public static ICriteriaModel CreateStringCriteriaModel(string name)
        {
            return Provider.GetCriteria(typeof(string), name);
    }
}
}
