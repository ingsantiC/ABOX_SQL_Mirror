namespace Adapting.Core.Web.Search
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.Composition;
    using System.Linq;
    using Common.Attributes;
    using Common.Interfaces;
    using Models;

    [Provider]
    public class CriteriaProvider : ICriteriaProvider
    {
        [ImportMany]
        internal IEnumerable<Lazy<ICriteriaModel, ICriteriaModelMetadata>> Criterias { get; set; }

        public ICriteriaModel GetCriteria(Type criteriaType, string name)
        {
            // FIXME :: La idea es que funcione como un Factory por lo que se obtiene el tipo via MEF y luego se construye
            // FIXME :: Lo ideal sería que no hubiera que construir sin parámetros via MEF pero no se puede
            var criteria = (from c in Criterias where c.Metadata.CriteriaType == criteriaType select c.Metadata.ModelType).FirstOrDefault();

            if (criteria == null)
            {
                return null;
            }

            var constructor = criteria.GetConstructor(new[] {typeof (string)});

            var criteriaModel = constructor.Invoke(new[] {name});

            return criteriaModel as ICriteriaModel;
        }
    }
}
