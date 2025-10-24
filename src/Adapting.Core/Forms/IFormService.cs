namespace Adapting.Network.Services
{
    using System;
    using System.Linq;
    using Common.BaseResults;
    using Common.Interfaces;
    using Core.Forms;

    public interface IFormService : IService
    {
        #region Form
            Form GetForm(Guid id);
            Form GetForm(string code);
            Form SaveForm(Form form);
            void DeleteForm(Form form);
            void DeleteForm(Guid id);
            IQueryable<Form> FindAllForm();
            IQueryable<Form> FindAllFormsByCode(string code);
            IQueryable<Form> FindAllFormsByCodeExceptActual(string code, Guid id);
            
            /// <summary>
            /// Valida tanto la estructura como el contenido del xml
            /// </summary>
            /// <param name="xmlFormActionPath">Ruta donde se encuentra el xml de configuración a validar</param>
            /// <returns></returns>
            BaseResult ValidateXml(string xmlFormActionPath);

            BaseResult ExecuteFormActions(Form form, FormActionContextBase context);
        #endregion

        #region FormField
            FormField GetFormField(Guid id);
            FormField GetFormField(string code);
            FormField SaveFormField(FormField formField);
            void DeleteFormField(FormField formField);
            void DeleteFormField(Guid id);
            IQueryable<FormField> FindAllFormField();
            IQueryable<FormField> FindAllFormFieldByForm(Form form);
            IQueryable<FormField> FindAllFormFieldByFormAndCode(Form form, string code);
            IQueryable<FormField> FindAllFormFieldsByCode(string code);
            FormField GetPreviusFormField(FormField element);
            FormField GetNextFormField(FormField element);
            FormField GetFirstFormField(FormField formField);
            FormField GetLastFormField(FormField formField);
            void ToogleFormFieldElementPosition(FormField fromElementPosition, FormField toElementPosition);
        #endregion
    }
}
