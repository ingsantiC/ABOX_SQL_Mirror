namespace Adapting.Network.Services
{
    using System;
    using System.IO;
    using System.Linq;
    using Common.BaseResults;
    using Common.Data;
    using Common.Events;
    using Common.Exceptions;
    using Common.XML;
    using Core.Contents;
    using Core.Forms;

    public class FormService : IFormService
    {
        private IRepository<Form> FormRepository { get; set; }
        private IRepository<FormField> FormFieldRepository { get; set; }
        private IRepositoryService RepositoryService { get; set; }

        public void Initialize()
        {

        }

        public FormService(IRepositoryService repositoryService, IRepository<Form> formRepository, IRepository<FormField> formFieldRepository)
        {
            FormRepository = formRepository;
            FormFieldRepository = formFieldRepository;
            this.RepositoryService = repositoryService;
        }

        #region Form
        public Form GetForm(Guid id)
        {
            return FormRepository.Get(id);
        }

        public Form GetForm(string code)
        {
            return FormRepository.FindOne(x => x.Code == code);
        }

        public Form SaveForm(Form form)
        {
            var e = new SaveEventArgs();

            OnBeforeSavingForm(form, e);

            if (!e.Cancel)
            {
                var savedForm = FormRepository.SaveOrUpdate(form);

                OnAfterSavingForm(form, e);

                return savedForm;
            }

            throw new OperationNotPossibleException(e.Message);
        }


        public void DeleteForm(Form form)
        {
            var e = new DeleteEventArgs();

            OnDeletingFormValidation(form, e);

            if (e.Cancel)
            {
                throw new OperationNotPossibleException(e.Message);
            }

            OnBeforeDeletingForm(form, e);

            if (e.Cancel)
            {
                throw new OperationNotPossibleException(e.Message);
            }
            
            FormRepository.Delete(form);
        }

        public void DeleteForm(Guid id)
        {
            FormRepository.Delete(FormRepository.Get(id));
        }

        public IQueryable<Form> FindAllForm()
        {
            return FormRepository.FindAll();
        }

        public IQueryable<Form> FindAllFormsByCode(string code)
        {
            return FormRepository.FindAll().Where(x => x.Code == code);
        }

        public IQueryable<Form> FindAllFormsByCodeExceptActual(string code, Guid id)
        {
            return FormRepository.FindAll().Where(x => x.Code == code && x.Id != id);
        }

        public BaseResult ValidateXml(string xmlFormActionPath)
        {
            // Validamos estructura
            var formActionRepository = RepositoryService.GetRepository(NetworkModule.FormActionRepository);

            var xmlPath = Path.Combine(formActionRepository.RootPath, xmlFormActionPath);
            var xsdPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Content/Xsd/formAction.xsd");

            var result = XMLValidator.Validate(xmlPath, xsdPath, "urn:formAction-configuration");

            switch (result.Result)
            {
                case XmlValidationResult.Ok:

                    //Validamos contenidos
                    return new BaseResult(true, result.Message);
                    
                case XmlValidationResult.Invalid:

                    return new BaseResult(false, result.Message);
            }

            return new BaseResult(false, result.Message);
        }

        #endregion

        #region FormFields
        public FormField GetFormField(Guid id)
        {
            return FormFieldRepository.Get(id);
        }

        public FormField GetFormField(string code)
        {
            return FormFieldRepository.FindOne(x => x.Code == code);
        }

        public FormField SaveFormField(FormField formField)
        {
            var e = new SaveEventArgs();

            OnBeforeSavingFormField(formField, e);

            if (!e.Cancel)
            {
                var savedForm = FormFieldRepository.SaveOrUpdate(formField);

                OnAfterSavingFormField(formField, e);

                return savedForm;
            }

            throw new OperationNotPossibleException(e.Message);
        }
        
        public void DeleteFormField(FormField formField)
        {
            var e = new DeleteEventArgs();

            OnDeletingFormFieldValidation(formField, e);

            if (e.Cancel)
            {
                throw new OperationNotPossibleException(e.Message);
            }

            OnBeforeDeletingFormField(formField, e);

            if (e.Cancel)
            {
                throw new OperationNotPossibleException(e.Message);
            }

            FormFieldRepository.Delete(formField);
        }

        public void DeleteFormField(Guid id)
        {
            var formField = FormFieldRepository.Get(id);
            DeleteFormField(formField);
        }
        
        public IQueryable<FormField> FindAllFormField()
        {
            return FormFieldRepository.FindAll();
        }

        public IQueryable<FormField> FindAllFormFieldByForm(Form form)
        {
            return FormFieldRepository.FindAll().Where(x => x.Form == form);
        }

        public IQueryable<FormField> FindAllFormFieldByFormAndCode(Form form, string code)
        {
            return FormFieldRepository.FindAll().Where(x => x.Form == form && x.Code == code);
        }

        public IQueryable<FormField> FindAllFormFieldsByCode(string code)
        {
            return FormFieldRepository.FindAll().Where(x => x.Code == code);
        }

        public FormField GetPreviusFormField(FormField element)
        {
            return FormFieldRepository.FindOne(x => x.Form == element.Form && x.Position == element.Position - 1);
        }

        public FormField GetNextFormField(FormField element)
        {
            return FormFieldRepository.FindOne(x => x.Form == element.Form && x.Position == element.Position + 1);
        }

        public FormField GetFirstFormField(FormField formField)
        {
            return FormFieldRepository.FindAll().Where(x => x.Form == formField.Form).OrderBy(x => x.Position).FirstOrDefault();
        }

        public FormField GetLastFormField(FormField formField)
        {
            return FormFieldRepository.FindAll().Where(x => x.Form == formField.Form).OrderByDescending(x => x.Position).FirstOrDefault();
        }

        public void ToogleFormFieldElementPosition(FormField fromElementPosition, FormField toElementPosition)
        {
            if (fromElementPosition != null && toElementPosition != null && fromElementPosition.Position > 0 && toElementPosition.Position > 0)
            {
                int auxPosition = fromElementPosition.Position;
                fromElementPosition.Position = toElementPosition.Position;
                toElementPosition.Position = auxPosition;

                FormFieldRepository.SaveOrUpdate(fromElementPosition);
                FormFieldRepository.SaveOrUpdate(toElementPosition);
            }
        }



        /// <summary>
        /// Obtiene el fichero de configuración de un formulario
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        private XmlFormActionMachine LoadFormAction(Form form) 
        {
            var formActionRepository = this.RepositoryService.GetRepository(NetworkModule.FormActionRepository);

            var xmlPath = Path.Combine(formActionRepository.RootPath, form.FormActionFile.Path);

            if (!System.IO.File.Exists(xmlPath))
            {
                // Falta el fichero xml de configuración
                throw new FileNotFoundException("No se encuentra el fichero de configuración de los formularios", xmlPath);
            }

            return new XmlFormActionMachine(xmlPath);
        }



        /// <summary>
        /// Ejecuta las acciones del formulario
        /// </summary>
        /// <param name="form"></param>
        /// <param name="context"></param>
        /// <returns></returns>
        public BaseResult ExecuteFormActions(Form form, FormActionContextBase context)
        {
            var formActionFile = this.LoadFormAction(form);

            if (formActionFile == null)
            {
                return new BaseResult(false, string.Format("El formulario {0} no tiene un fichero de configuración asignado", form.Name));
            }

            if (context == null)
            {
                return new BaseResult(false, string.Format("No existe un contexto válido para la ejecución del workflow. Consulte con el administrador."));
            }
            
            var result = formActionFile.ExecuteAction(context);

            return result;
        }

        #endregion

        #region Eventos

        public static event EventHandler<SaveEventArgs> BeforeSavingForm;

        public void OnBeforeSavingForm(Form form, SaveEventArgs e)
        {
            if (BeforeSavingForm != null)
            {
                BeforeSavingForm(form, e);
            }
        }

        public static event EventHandler<SaveEventArgs> AfterSavingForm;

        public void OnAfterSavingForm(Form form, SaveEventArgs e)
        {
            if (AfterSavingForm != null)
            {
                AfterSavingForm(form, e);
            }
        }

        public static event EventHandler<SaveEventArgs> BeforeSavingFormField;

        public void OnBeforeSavingFormField(FormField formField, SaveEventArgs e)
        {
            if (BeforeSavingFormField != null)
            {
                BeforeSavingFormField(formField, e);
            }
        }

        public static event EventHandler<SaveEventArgs> AfterSavingFormField;

        public void OnAfterSavingFormField(FormField formField, SaveEventArgs e)
        {
            if (AfterSavingFormField != null)
            {
                AfterSavingFormField(formField, e);
            }
        }

        public static event EventHandler<DeleteEventArgs> DeletingFormValidation;

        public void OnDeletingFormValidation(Form form, DeleteEventArgs e)
        {
            if (DeletingFormValidation != null)
            {
                DeletingFormValidation(form, e);
            }
        }


        public static event EventHandler<DeleteEventArgs> BeforeDeletingForm;

        public void OnBeforeDeletingForm(Form form, DeleteEventArgs e)
        {
            if (BeforeDeletingForm != null)
            {
                BeforeDeletingForm(form, e);
            }
        }

        public static event EventHandler<DeleteEventArgs> DeletingFormFieldValidation;

        public void OnDeletingFormFieldValidation(FormField formField, DeleteEventArgs e)
        {
            if (DeletingFormFieldValidation != null)
            {
                DeletingFormFieldValidation(formField, e);
            }
        }


        public static event EventHandler<DeleteEventArgs> BeforeDeletingFormField;

        public void OnBeforeDeletingFormField(FormField formField, DeleteEventArgs e)
        {
            if (BeforeDeletingFormField != null)
            {
                BeforeDeletingFormField(formField, e);
            }
        }
        #endregion
    }
}
