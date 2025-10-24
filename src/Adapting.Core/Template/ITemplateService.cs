namespace Adapting.Core.Template
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Common.Interfaces;

    public interface ITemplateService : IService
    {
        Template GetTemplate(Guid id);

        Template GetTemplate(string code);

        Template SaveTemplate(Template item);

        Template UpdateTemplate(Template item);

        bool DeleteTemplate(Template item);

        bool DeleteTemplate(Guid id);

        IQueryable<Template> FindAllTemplates();

        IList<Template> FindAllTemplatesByEntity(TemplateEntity entity);

        IList<Template> FindAllTemplatesByEntityAndType(TemplateEntity entity, TemplateType type);

        Template GetDefaultTemplateByEntity(TemplateEntity entity);

        Template GetDefaultTemplateByEntityAndType(TemplateEntity entity, TemplateType type);

        /// <summary>
        /// Genera un código de plantilla válido
        /// </summary>
        /// <returns></returns>
        string GenerateTemplateCode();

        Template DuplicateTemplate(Template template);
    }
}
