using System.IO;

namespace Adapting.Network.Services
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Common.Data;
    using Common.Events;
    using Common.Exceptions;
    using Core.Contents;
    using Core.Template;

    public class TemplateService : ITemplateService
    {
        private IRepository<Template> TemplateRepository { get; set; }
        public IContentService ContentService { get; set; }
        public IRepositoryService RepositoryService { get; set; }

        public TemplateService(IRepository<Template> templateRepository)
        {
            TemplateRepository = templateRepository;
        }

        public Template GetTemplate(Guid id)
        {
            return TemplateRepository.Get(id);
        }

        public Template GetTemplate(string code)
        {
            return TemplateRepository.FindAll().Where(x => x.Code == code).FirstOrDefault();
        }

        public Template SaveTemplate(Template item)
        {
            var returnTemplate=TemplateRepository.SaveOrUpdate(item);

            if (returnTemplate.IsDefault)
            {
                var allDefaultTemplates =
                    TemplateRepository.FindAll().Where(x => x.IsDefault && x.TemplateType == returnTemplate.TemplateType && x.Entity == returnTemplate.Entity);

                foreach (var defaultTemplate in allDefaultTemplates)
                {
                    if (defaultTemplate.Id != returnTemplate.Id)
                    {
                        defaultTemplate.IsDefault = false;
                        TemplateRepository.SaveOrUpdate(defaultTemplate);
                    }
                }
            }


            return returnTemplate;
        }

        public Template UpdateTemplate(Template item)
        {
            return TemplateRepository.SaveOrUpdate(item);
        }

        public bool DeleteTemplate(Template item)
        {
            var e = new DeleteEventArgs();

            OnDeletingTemplateValidation(item, e);

            if (e.Cancel)
            {
                throw new OperationNotPossibleException(e.Message);
            }

            OnBeforeDeletingTemplate(item, e);

            if (e.Cancel)
            {
                throw new OperationNotPossibleException(e.Message);
            }

            if (item.TemplateFiles!=null)
            {
                foreach (var templateFile in item.TemplateFiles)
                {
                    //para evitar errores de borrado por restricciones de la base de datos y datos basura.
                    ContentService.DeleteFile(templateFile);

                }
            }



            TemplateRepository.Delete(item);

            return true;
        }

        public bool DeleteTemplate(Guid id)
        {
            var template = this.GetTemplate(id);

            return DeleteTemplate(template);
        }

        public IQueryable<Template> FindAllTemplates()
        {
            return TemplateRepository.FindAll();
        }

        public IList<Template> FindAllTemplatesByEntity(TemplateEntity entity)
        {
            return TemplateRepository.FindAll().Where(x => x.Entity == entity).ToList();
        }

        public IList<Template> FindAllTemplatesByEntityAndType(TemplateEntity entity, TemplateType type)
        {
            return TemplateRepository.FindAll().Where(x => x.Entity == entity && x.TemplateType == type).ToList();
        }

        public Template GetDefaultTemplateByEntity(TemplateEntity entity)
        {
            var template =
                (from t in this.TemplateRepository.FindAll()
                 where t.IsDefault && t.Entity == entity
                 select t).FirstOrDefault();

            if (template == null)
            {
                return FindAllTemplatesByEntity(entity).FirstOrDefault();
            }
            
            return template;
        }

        public Template GetDefaultTemplateByEntityAndType(TemplateEntity entity, TemplateType type)
        {
            var template =
               (from t in this.TemplateRepository.FindAll()
                where t.IsDefault && t.Entity == entity && t.TemplateType == type
                select t).FirstOrDefault();

            return template;
        }

        public string GenerateTemplateCode()
        {
            var templateCount = TemplateRepository.FindAll().Count() + 1;

            var code = string.Format("tmp-{0}", templateCount.ToString("000"));

            var isInvalid = TemplateRepository.FindAll().Where(x => x.Code == code).FirstOrDefault() != null;

            return isInvalid ? CalculateTemplateCode(templateCount) : code;
        }

        private string CalculateTemplateCode(int lastCount)
        {
            lastCount += 1;

            var newCode = string.Format("tmp-{0}", lastCount.ToString("000"));

            var isInvalid = TemplateRepository.FindAll().Where(x => x.Code == newCode).FirstOrDefault() != null;

            if (isInvalid)
            {
                return CalculateTemplateCode(lastCount);
            }

            return newCode;            
        }

        public Template DuplicateTemplate(Template template)
        {
            var templateRepository = RepositoryService.GetRepository(NetworkModule.TemplateRepository);
            
            var cloneTemp = new Template();

            cloneTemp.Code = GenerateTemplateCode();
            cloneTemp.Name = template.Name;
            cloneTemp.DateCreated = DateTime.Now.ToLocalTime();
            cloneTemp.DateModified = DateTime.Now.ToLocalTime();
            cloneTemp.Entity = template.Entity;
            cloneTemp.IsDefault = false;
            cloneTemp.TemplateType = template.TemplateType;
            SaveTemplate(cloneTemp);
            foreach (var tempFile in template.TemplateFiles)
            {
                if (!System.IO.File.Exists(Path.Combine(templateRepository.RootPath, tempFile.Path)))
                {
                    continue;
                }
                
                if (cloneTemp.TemplateFiles == null)
                {
                    cloneTemp.TemplateFiles = new List<File>();
                }
               
                var temporalFile = RepositoryService.GetRepository(FileRepository.TempRepository).RootPath +
                                   tempFile.Name;
                System.IO.File.Copy(Path.Combine(templateRepository.RootPath,tempFile.Path),temporalFile,true);

                var stream = new System.IO.FileStream(temporalFile,FileMode.Open);

                var fileClone = new File
                {
                    Code = "form_" + DateTime.Now.Ticks,
                    Size = stream.Length,
                    MimeType = tempFile.MimeType,
                    Name = Path.GetFileName(tempFile.Name),
                    Path = Guid.NewGuid() + "_" + Path.GetFileName(tempFile.Name),
                    Language = tempFile.Language
                };
                cloneTemp.TemplateFiles.Add(fileClone);
                templateRepository.SaveContent(stream, fileClone);
                stream.Close();
            }
            return cloneTemp;
        }

        public void Initialize()
        {

        }

        #region Eventos

        public static event EventHandler<DeleteEventArgs> DeletingTemplateValidation;

        public void OnDeletingTemplateValidation(Template template, DeleteEventArgs e)
        {
            if (DeletingTemplateValidation != null)
            {
                DeletingTemplateValidation(template, e);
            }
        }

        public static event EventHandler<DeleteEventArgs> BeforeDeletingTemplate;

        public void OnBeforeDeletingTemplate(Template template, DeleteEventArgs e)
        {
            if (BeforeDeletingTemplate != null)
            {
                BeforeDeletingTemplate(template, e);
            }
        }

        #endregion
    }
}
