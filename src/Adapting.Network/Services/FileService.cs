namespace Adapting.Network.Services
{
    using System;
    using System.Linq;
    using System.Security.Principal;
    using System.Text;
    using System.Web;
    using System.Web.Mvc;

    using Adapting.Common.Interfaces;

    using Common.Attributes;
    using Common.Events;
    using Common.Exceptions;
    using Core.Contents;
    using Core.Contexts.CodeGenerators;
    using Core.Data;
    using Core.Web.Models;
    using Core.Web.Providers;
    using Core.Web.Settings;
    using NHibernate;
    using Core.Portal;
    using Utils;

    using DocumentFormat.OpenXml.Packaging;
    using DocumentFormat.OpenXml.CustomProperties;
    using DocumentFormat.OpenXml.VariantTypes;
    
    public class FileService : IFileService
    {
        private IContentRepository<DownloadFile> DownloadsRepository { get; set; }
        public IContentRepository<StaticContentCategory> StaticContentCategoryRepository { get; set; }

        public ContentPresentationProvider PresentationProvider { get; set; }

        public StaticContentCodeGenerator ContentCodeGenerator { get; set; }
        public IContentService ContentsService { get; set; }

        public FileService(IContentRepository<StaticContentCategory> staticContentCategoryRepository, IContentRepository<DownloadFile> downloadsRepository)
        {
            this.StaticContentCategoryRepository = staticContentCategoryRepository;
            this.DownloadsRepository = downloadsRepository;
        }

        /// <summary>
        /// Initializes this instance.
        /// </summary>
        public void Initialize()
        {

        }
        
        #region FileCategory

        public FileCategory SaveFileCategory(StaticContentCategory category)
        {
            return SaveFileCategory(category, false);
        }

        /// <summary>
        /// Guardar una categoría de descargables
        /// </summary>
        /// <param name="category"></param>
        /// <param name="rebuildHierarchie">indica si se han de reconstruir los permisos y la jerarquía</param>
        /// <returns></returns>
        public FileCategory SaveFileCategory(StaticContentCategory category, bool rebuildHierarchie)
        {
            var e = new SaveEventArgs();

            OnBeforeSavingFileCategory(category, e);

            if (!e.Cancel)
            {
                var savedCategory = StaticContentCategoryRepository.SaveOrUpdateContent(category, rebuildHierarchie);

                OnAfterSavingFileCategory(category, e);

                return savedCategory as FileCategory;
            }

            throw new OperationNotPossibleException(e.Message);

        }

        /// <summary>
        /// Elimina una categoría de descargables.
        /// </summary>
        /// <param name="category"></param>
        public void DeleteFileCategory(StaticContentCategory category)
        {
            var e = new DeleteEventArgs();

            OnDeletingDownloadFileCategoryValidation(category, e);

            if (e.Cancel)
            {
                throw new OperationNotPossibleException(e.Message);
            }

            OnBeforeDeletingDownloadFileCategory(category, e);

            if (e.Cancel)
            {
                throw new OperationNotPossibleException(e.Message);
            }

            this.StaticContentCategoryRepository.Delete(category);
        }

        /// <summary>
        /// Genera el código para una categoría nueva.
        /// </summary>
        /// <returns></returns>
        public string GenerateFileCategoryCode()
        {
            var context = new DownloadsCodeGenerationContext(this);
            return this.ContentCodeGenerator.Generate(typeof(FileCategory), CoreSettings.Current.FileCategoryCodeGenerator, context, false);


        }

#endregion
        
        #region Downloads
        /// <summary>
        /// Obtiene un <see cref="DownloadFile"> fichero descargable</see> por id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public DownloadFile GetDowloadFile(Guid id)
        {
            return this.DownloadsRepository.Get(id);
        }

        /// <summary>
        /// Obtiene un <see cref="DownloadFile"> fichero descargable</see> por código
        /// </summary>
        /// <param name="code"></param>
        /// <returns></returns>
        public DownloadFile GetDownloadFile(string code)
        {
            return this.DownloadsRepository.GetBySpec(new { Code = code });
        }


        public DownloadFile SaveDownloadFile(DownloadFile file, bool rebuildHierarchie)
        {
            var e = new SaveEventArgs();

            OnBeforeSavingDownloadFile(file, e);

            if (!e.Cancel)
            {
                var savedFile = DownloadsRepository.SaveOrUpdateContent(file, rebuildHierarchie);

                OnAfterSavingDownloadFile(file, e);

                return savedFile;
            }

            throw new OperationNotPossibleException(e.Message);
        }

        /// <summary>
        /// Guarda una instancia de un <see cref="DownloadFile"> fichero descargable</see>
        /// </summary>
        /// <param name="file"></param>
        /// <returns></returns>
        public DownloadFile SaveDownloadFile(DownloadFile file)
        {
            return SaveDownloadFile(file, false);
        }

        /// <summary>
        /// Elimina una instancia de un <see cref="DownloadFile"> fichero descargable</see>
        /// </summary>
        /// <param name="file"></param>
        public void DeleteDownloadFile(DownloadFile file)
        {
            var e = new DeleteEventArgs();

            OnDeletingDownloadFileValidation(file, e);

            if (e.Cancel)
            {
                throw new OperationNotPossibleException(e.Message);
            }

            OnBeforeDeletingDownloadFile(file, e);

            if (e.Cancel)
            {
                throw new OperationNotPossibleException(e.Message);
            }

            this.DownloadsRepository.Delete(file);
        }

        /// <summary>
        /// Obtiene todos los <see cref="DownloadFile"> ficheros descargables</see>
        /// </summary>
        /// <returns></returns>
        public IQueryable<DownloadFile> FindAllDownloads()
        {
            return this.DownloadsRepository.FindAll();
        }

        /// <summary>
        /// Obtiene todos los <see cref="DownloadFile"> ficheros descargables</see> por <see cref="FileCategory">categoría </see>
        /// </summary>
        /// <param name="category"></param>
        /// <returns></returns>
        public IQueryable<DownloadFile> FindAllDownloadsByCategory(FileCategory category)
        {
            var allDownloads = this.DownloadsRepository.FindAll();

            var downloads = from d in allDownloads where d.Parent == category  select d;

            return downloads;
        }

        public IQueryOver<DownloadFile, DownloadFile> FindAllAllowedDownloadFiles(IPrincipal user, string permission)
        {
            return this.DownloadsRepository.FindAllFiltered(user, permission);
        }

        /// <summary>
        /// Genera el código para una instancia de <see cref="DownloadFile"/>
        /// </summary>
        /// <returns></returns>
        public string GenerateDownloadFileCode()
        {
            var context = new DownloadsCodeGenerationContext(this);

            return this.ContentCodeGenerator.Generate(typeof(DownloadFile), CoreSettings.Current.DownloadsCodeGenerator, context, false);
        }

#endregion

        #region Eventos

        public static event EventHandler<DeleteEventArgs> DeletingDownloadFileValidation;

        public void OnDeletingDownloadFileValidation(DownloadFile file, DeleteEventArgs e)
        {
            if (DeletingDownloadFileValidation != null)
            {
                DeletingDownloadFileValidation(file, e);
            }
        }

        public static event EventHandler<DeleteEventArgs> BeforeDeletingDownloadFile;

        public void OnBeforeDeletingDownloadFile(DownloadFile file, DeleteEventArgs e)
        {
            if (BeforeDeletingDownloadFile != null)
            {
                BeforeDeletingDownloadFile(file, e);
            }
        }

        public static event EventHandler<SaveEventArgs> BeforeSavingDownloadFile;

        public void OnBeforeSavingDownloadFile(DownloadFile file, SaveEventArgs e)
        {
            if (BeforeSavingDownloadFile != null)
            {
                BeforeSavingDownloadFile(file, e);
            }
        }

        public static event EventHandler<SaveEventArgs> AfterSavingDownloadFile;

        public void OnAfterSavingDownloadFile(DownloadFile file, SaveEventArgs e)
        {
            if (AfterSavingDownloadFile != null)
            {
                AfterSavingDownloadFile(file, e);
            }
        }

        public static event EventHandler<DeleteEventArgs> DeletingDownloadFileCategoryValidation;

        public void OnDeletingDownloadFileCategoryValidation(StaticContentCategory category, DeleteEventArgs e)
        {
            if (DeletingDownloadFileCategoryValidation != null)
            {
                DeletingDownloadFileCategoryValidation(category, e);
            }
        }

        public static event EventHandler<DeleteEventArgs> BeforeDeletingDownloadFileCategory;

        public void OnBeforeDeletingDownloadFileCategory(StaticContentCategory category, DeleteEventArgs e)
        {
            if (BeforeDeletingDownloadFileCategory != null)
            {
                BeforeDeletingDownloadFileCategory(category, e);
            }
        }

        public static event EventHandler<SaveEventArgs> BeforeSavingFileCategory;

        public void OnBeforeSavingFileCategory(StaticContentCategory category, SaveEventArgs e)
        {
            if (BeforeSavingFileCategory != null)
            {
                BeforeSavingFileCategory(category, e);
            }
        }

        public static event EventHandler<SaveEventArgs> AfterSavingFileCategory;

        public void OnAfterSavingFileCategory(StaticContentCategory category, SaveEventArgs e)
        {
            if (AfterSavingFileCategory != null)
            {
                AfterSavingFileCategory(category, e);
            }
        }

        #endregion

        public void FillDocxDocumentProperties(File file, FileRepository repository)
        {
            try
            {
                var recalculateHash = false;
                if (!string.IsNullOrWhiteSpace(file.Hash))
                {
                    recalculateHash = ContentsService.CalculateFileHash(file) == file.Hash;
                }

                var fullPath = repository.GetFullPath(file.Path);
                using (System.IO.FileStream fsSource = new System.IO.FileStream(fullPath, System.IO.FileMode.Open, System.IO.FileAccess.Read))
                {
                    var docx = WordprocessingDocument.Open(fsSource, true);
                    var customProps = docx.CustomFilePropertiesPart ?? docx.AddCustomFilePropertiesPart();
                    SetAboxPropertiesForOffice(ref customProps, file);
                    docx.Close();
                    //Esto se hace para que recalcule el hash del documento
                    if (recalculateHash && ContentsService.CalculateFileHash(file) != file.Hash)
                    {
                        ContentsService.SaveFile(file);
                    }
                }
            }
            catch (Exception)
            {
                // ignored
            }
        }

        public void FillXlsxDocumentProperties(File file, FileRepository repository)
        {
            try
            {
                var recalculateHash = false;
                if (!string.IsNullOrWhiteSpace(file.Hash))
                {
                    recalculateHash = ContentsService.CalculateFileHash(file) == file.Hash;
                }

                var fullPath = repository.GetFullPath(file.Path);
                using (System.IO.FileStream fsSource = new System.IO.FileStream(fullPath, System.IO.FileMode.Open, System.IO.FileAccess.Read))
                {
                    var xlsx = SpreadsheetDocument.Open(fsSource, true);

                    var customProps = xlsx.CustomFilePropertiesPart ?? xlsx.AddCustomFilePropertiesPart();
                    SetAboxPropertiesForOffice(ref customProps, file);
                    xlsx.Close();
                    //Esto se hace para que recalcule el hash del documento
                    if (recalculateHash && ContentsService.CalculateFileHash(file) != file.Hash)
                    {
                        ContentsService.SaveFile(file);
                    }
                }
            }
            catch (Exception)
            {
                // ignored
            }
        }

        private void SetAboxPropertiesForOffice(ref CustomFilePropertiesPart customProps, File file)
        {
            var props = customProps.Properties;
            if (props == null)
            {
                props = new Properties();
                customProps.Properties = props;
            }

            if (file.Parent != null && HttpContext.Current.Request.Url != null)
            {
                var staticContent = ContentsService.GetContent(file.Parent.Id);
                var url = HttpContext.Current.Request.Url.GetLeftPart(UriPartial.Authority);
                var urlWithDomain = (GlobalSettings.Current.SiteViewMode == SiteView.PathMode)
                    ? url + "/" + TemporalDatasUtils.Sessions.CurrentSiteView.Get().Domain
                    : url;

                //Creamos las propiedades para el documento
                CreateOrUpdateCustomDocumentProperty(ref props, "aboxGuid", staticContent.Id);
                CreateOrUpdateCustomDocumentProperty(ref props, "aboxVersion", GetVersionByStaticCode(staticContent));
                CreateOrUpdateCustomDocumentProperty(ref props, "aboxUrl", urlWithDomain);
                CreateOrUpdateCustomDocumentProperty(ref props, "dateUploaded", file.DateCreated);
                CreateOrUpdateCustomDocumentProperty(ref props, url, staticContent.Id);
                CreateOrUpdateCustomDocumentProperty(ref props, "aboxCode", staticContent.Code);

                var pid = 2;
                foreach (var item in props.Cast<CustomDocumentProperty>())
                {
                    item.PropertyId = pid++;
                }
            }
        }

        private void CreateOrUpdateCustomDocumentProperty(ref Properties props, string name, DateTime value)
        {
            CreateOrUpdateCustomDocumentProperty(ref props, name, value.ToString("G"));
        }

        private void CreateOrUpdateCustomDocumentProperty(ref Properties props, string name, Guid value)
        {
            CreateOrUpdateCustomDocumentProperty(ref props, name, value.ToString("D"));
        }

        private void CreateOrUpdateCustomDocumentProperty(ref Properties props, string name, string value)
        {
            if (props.Cast<CustomDocumentProperty>().All(x => x.Name != name))
            {
                props.AppendChild(CreateCustomDocumentProperty(name, value));
            }
            else
            {
                var porperty = props.Cast<CustomDocumentProperty>().First(x => x.Name == name);
                UpdateCustomDocumentProperty(ref porperty, value);
            }
        }

        private CustomDocumentProperty CreateCustomDocumentProperty(string name, string value)
        {
            return new CustomDocumentProperty
            {
                FormatId = "{D5CDD505-2E9C-101B-9397-08002B2CF9AE}",
                Name = name,
                VTLPWSTR = new VTLPWSTR(value)
            };
        }

        private void UpdateCustomDocumentProperty(ref CustomDocumentProperty prop, string value)
        {
            prop.VTLPWSTR = new VTLPWSTR(value);
        }

        private string GetVersionByStaticCode(StaticContent sc)
        {
            return (string)sc.GetType().GetProperty("VersionLabel").GetValue(sc, null);
        }
    }
}
