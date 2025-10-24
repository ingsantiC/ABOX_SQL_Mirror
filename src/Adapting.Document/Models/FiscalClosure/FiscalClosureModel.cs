namespace Adapting.Document.Models.FiscalClosure
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Security.Cryptography.X509Certificates;
    using System.Text;
    using System.Web.Mvc;
    using Core.Contents;
    using Core.Web.Extensions;
    using Core.Web.Models;
    using Domain;
    using Microsoft.Practices.ServiceLocation;
    using Network.Web.Models;
    using NHibernate.Validator.Engine;
    using Services;

    public class FiscalClosureModel : BaseViewModel, IViewModel
    {
        private string selectetFoldersString;

        public IRepositoryService RepositoryService { get; set; }

        public IDictionary<string, string> AllCertificates {get; set;}

        public X509Certificate2 Certificate { get; set; }

        public string PathCertificate { get; set; }

        public string PrivateKey { get; set; }

        public IList<Folder> SelectedFolders { get; set; }

        public string Name { get; set; }

        public bool HasCaseFolders { get; internal set; }

        public string SelectFoldersString
        {
            get
            {

                if (string.IsNullOrEmpty(this.selectetFoldersString))
                {
                    if (this.SelectedFolders != null)
                    {
                        var ls = new List<string>();
                        foreach (var folder in this.SelectedFolders.Where(x => x != null))
                        {
                            ls.Add(folder.Id.ToString());
                        }
                        this.selectetFoldersString = string.Join(",",ls);
                    }
                }
                return this.selectetFoldersString;
            }
        }

        public virtual void ValidateSelecFolders(Controller controller)
        {
            var folderService = ServiceLocator.Current.GetInstance<IClosureService>();

            if (this.SelectedFolders.Count == 0)
            {
                controller.ModelState.AddModelError("SelectedFolders", controller.Resource("Document, NotDocumentSelected"));
            }
            else
            {
                if (this.SelectedFolders.Where(x => x != null && x.IsClosed).Count() > 0)
                {
                    controller.ModelState.AddModelError("SelectedFolders", controller.Resource("Document, AnyFolderIsClosed"));
                }

                var notPossibleCloseFolders =
                    folderService.FindNotPossibleFiscalClosureFolders(
                        DocumentSettings.Current.FiscalClosureDocumentStateName);

                foreach (var folder in this.SelectedFolders)
                {
                    if (notPossibleCloseFolders.Contains(folder))
                    {
                        controller.ModelState.AddModelError("CloseCondition", controller.Resource("Document, FiscalClousureConditionIsNotPassed"));
                    }
                }
            }
        }

        public virtual void ValidateSelectCertificate(Controller controller)
        {
            this.ValidateSelecFolders(controller);

            if (string.IsNullOrEmpty(this.PathCertificate))
            {
                controller.ModelState.AddModelError("certificate", controller.Resource("Document, SelectCertificate"));
            }

            try
            {
                Certificate = new X509Certificate2(PathCertificate, PrivateKey, X509KeyStorageFlags.MachineKeySet);
            }
            catch (Exception)
            {
                controller.ModelState.AddModelError("privateKey", controller.Resource("Document, WrongPrivateKey"));
            }
            
        }

        public virtual void Validate(Controller controller)
        {
            this.ValidateSelectCertificate(controller);

        }

        public ListInfo ListInfo
        {
            get { throw new System.NotImplementedException(); }
            set { throw new System.NotImplementedException(); }
        }

        public string FormAction
        {
            get { throw new System.NotImplementedException(); }
            set { throw new System.NotImplementedException(); }
        }

        public string[] Cultures
        {
            get { throw new System.NotImplementedException(); }
            set { throw new System.NotImplementedException(); }
        }

        /// <summary>
        /// Validates the held entity.
        /// </summary>
        /// <returns>The results of the validation.</returns>
        public InvalidValue[] Validate()
        {
            throw new System.NotImplementedException();
        }
    }
}
