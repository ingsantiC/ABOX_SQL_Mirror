namespace Adapting.Network.Models.Template
{
    using System.Collections;
    using System.Collections.Generic;
    using System.Linq;
    using Common.Interfaces;
    using Core.Template;

    public class TemplateFilter : IViewFilter<Template>
    {
        public string FilterString { get; set; }

        public TemplateType Type { get; set; }

        public TemplateEntity Entity { get; set; }

        public IEnumerable AllTemplatesTypes { get; set; }

        public IEnumerable AllTemplateEntities { get; set; } 

        public int PageSize { get; set; }

        public void Validate()
        {

        }

        public IEnumerable<Template> Apply(IEnumerable<Template> collection)
        {
            if (!string.IsNullOrEmpty(FilterString))
            {
                collection = collection.Where(x => x.Name.ToLower().Contains(FilterString.ToLower()) || x.Code.ToLower().Contains(FilterString.ToLower()));
            }

            if (Type!=TemplateType.SelectTemplateType)
            {
                collection = collection.Where(x => x.TemplateType == Type);
            }

            if (Entity != TemplateEntity.SelectTemplateEntity)
            {
                collection = collection.Where(x => x.Entity == Entity);
            }

            return collection;
        }

        public bool IsActive
        {
            get
            {
                return (!string.IsNullOrEmpty(FilterString) || Type!= TemplateType.SelectTemplateType || Entity!=TemplateEntity.SelectTemplateEntity);
            }
        }
    }
}
