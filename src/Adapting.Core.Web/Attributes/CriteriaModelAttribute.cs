namespace Adapting.Core.Web.Attributes
{
    using System;
    using System.ComponentModel.Composition;
    using Common.Interfaces;
    using Models;

    [MetadataAttribute]
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
    public class CriteriaModelAttribute : ExportAttribute, ICriteriaModelMetadata
    {
        public CriteriaModelAttribute(Type criteriaType, Type modelType):base(typeof(ICriteriaModel))
        {
            this.CriteriaType = criteriaType;
            this.ModelType = modelType;
        }

        public Type ModelType { get; set; }

        public Type CriteriaType
        {
            get;
            set;
        }

        public string Description
        {
            get;
            set;
        }
    }
}
