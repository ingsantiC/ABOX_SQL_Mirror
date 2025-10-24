using System;

namespace Adapting.Document.Models
{
    using Adapting.Core.Application;
    using Adapting.Core.Membership;
    using Adapting.Core.Web.Extensions;
    using Adapting.Core.Web.Models;
    using Adapting.Document.Domain;
    using Adapting.Document.Services;
    using Microsoft.Practices.ServiceLocation;
    using System.Collections.Generic;
    using System.IO;
    using System.Web;
    using System.Web.Mvc;
    using System.Web.Routing;

    public class TrdVersionsFormViewModel : FormViewModel<TrdVersion, Guid>
    {
        private IAuthorizationService _authorizationService;
        private IAuthorizationService AuthorizationService 
        { 
            get { return _authorizationService ?? (_authorizationService = ServiceLocator.Current.GetInstance<IAuthorizationService>()); }
        }

        public int BatchSizeImport { get; set; }
        public int InitImport { get; set; }
        public bool Overwrite { get; set; }
        public Stream Xml { get; set; }
        public string XmlFileName { get; set; }
        public IList<string> ResultMessages { get; set; }
        public string VersionLabel { get; set; }
        public string VersionType { get; set; }
        public bool MajorVersion { get; set; }
        public UploadFileFormViewModel UploadFileForm { get; set; }
        public string XmlTrd { get; set; }
        public bool ExistsTrd { get; set; }
        public bool ExistsXmlTrd { get; set; }
        public bool IsInactiveTrd { get; set; }
        public IList<Trd> RootParents { get; set; }
        public bool ThereIsACurrentversion { get; set; }
        public override bool IsNew()
        {
            return this.Id == Guid.Empty;
        }

        public IList<EventLog> Events { get; set; }

        /// <summary>
        /// Obtiene o establece el número de veces que el contenido ha sido visitado.
        /// </summary>
        /// <value>El número de visitas.</value>
        public int VisitsNumber { get; set; }

        /// <summary>
        /// Obtiene o establece el número de usuairos diferentes que han visitado el contenido
        /// </summary>
        /// <value>El número de usuarios.</value>
        public int UsersNumber { get; set; }
        public bool ShowStats { get; set; }

        public int TotalMessage { get; set; }

        //Agregando TRD valores iniciales
        public Stream XmlFile { get; set; }
        public string XmlFileNameValueInitial { get; set; }
        public string XmlValueInitialEdit { get; set; }

        //Modulo de importacion permisos TRD
        public Stream XmlImport { get; set; }
        public string XmlFileNameImport { get; set; }
        public string ModeImport { get; set; }

        public string Entity { get; set; }


        //Modulo de importacion permisos TRD
        public bool RecalculateValueInitial { get; set; }
        public string Source { get; set; }
        public string Destiny { get; set; }

        public string EntityType { get; set; }
        public string InitialEntitySelected { get; set; }

        public string SelectInitialEntitySelected { get; set; }

        public DateTime? InitialDateReport { get; set; }
        public DateTime? EndDateReport { get; set; }
        public string EntitySelected { get; set; }

        public string Format { get; set; }

        public string TrdVersionSelected { get; set; }

        //TrdDataImport

        public Stream TrdDataXmlImport { get; set; }
        public string TrdDataXmlFileNameImport { get; set; }



        public override void UpdateItem(TrdVersion item)
        {
            item.Name = this.Item.Name;
            item.Description = this.Item.Description;
            item.Author = this.Item.Author;
            item.VersionLabel = this.VersionLabel;
            item.LastVersion = this.Item.LastVersion;
            item.IsValid = this.Item.IsValid;
            item.IsTVD = this.Item.IsTVD;
            item.IsHidden = this.Item.IsHidden;
            if (this.Item.ActivationDate != null) item.ActivationDate = this.Item.ActivationDate;
            item.CreatedBy = this.Item.CreatedBy;
            item.ValidatedBy = this.Item.ValidatedBy;
            item.ApprovedBy = this.Item.ApprovedBy;
            item.StartDateOfPeriod = this.Item.StartDateOfPeriod;
            item.EndDateOfPeriod = this.Item.EndDateOfPeriod;
            item.XmlTrd = this.Item.XmlTrd;
            //item.XmlTrdInitialValue = this.Item.XmlTrdInitialValue;
            //item.XmlTrdInitialDescription = this.Item.XmlTrdInitialDescription;
            item.DateModifiedToEdit = this.Item.DateModifiedToEdit;
            item.CountPermission = this.Item.CountPermission;
        }

        public override void Validate(Controller controller)
        {
            if (string.IsNullOrEmpty(this.Item.Name))
            {
                controller.ModelState.AddModelError("Name", controller.S("NotEmpty", "Core"));
            }

            if (string.IsNullOrEmpty(this.Item.Description))
            {
                controller.ModelState.AddModelError("Description", controller.S("NotEmpty", "Core"));
            }

            if (this.Item.StartDateOfPeriod == null)
            {
                controller.ModelState.AddModelError("StartDateOfPeriod", controller.S("NotEmpty", "Core"));
            }

            // Historico
            if (this.Item.IsTVD && this.Item.EndDateOfPeriod == null)
            {
                controller.ModelState.AddModelError("EndDateOfPeriod", controller.S("NotEmpty", "Core"));
            }

            // Vigente
            if (this.Item.IsValid && this.Item.EndDateOfPeriod == null)
            {
                controller.ModelState.AddModelError("EndDateOfPeriod", controller.S("NotEmpty", "Core"));
            }

            if(this.Item.EndDateOfPeriod < this.Item.StartDateOfPeriod)
            {
                controller.ModelState.AddModelError("EndDateOfPeriod", controller.S("EndDateHigherStartDate, Messages"));
            }

            if(this.Item.EndDateOfPeriod == this.Item.StartDateOfPeriod)
            {
                controller.ModelState.AddModelError("EndDateOfPeriod", controller.S("EndDateEqualStartDate, Messages"));
            }

            if (this.VersionType == "manual")
            {
                if (string.IsNullOrEmpty(VersionLabel))
                {
                    controller.ModelState.AddModelError("version", controller.S("EmptyVersion", "TrdVersion"));
                }
                else
                {
                    var trdVersionService = ServiceLocator.Current.GetInstance<ITrdVersionService>();
                    var result = trdVersionService.ValidateVersion(VersionLabel);

                    if (!result.IsSuccess)
                    {
                        controller.ModelState.AddModelError("version", controller.S(string.Format("{0}", result.Message), "TrdVersion"));
                    }
                }
            }
        }

        public bool CanImportTRDXml()
        {
            if (this.ExistsTrd) return false;

            if (HttpContext.Current.User.IsInRole(Role.Partner))
            {
                return true;
            }

            return (AuthorizationService.CheckAccess(HttpContext.Current.User, new[] { "TrdVersion_New" }) &&
                AuthorizationService.CheckAccess(HttpContext.Current.User, new[] { "TrdVersion_Edit" }));
        }

        public bool CanEditTrd()
        {
            return (AuthorizationService.CheckAccess(HttpContext.Current.User, new[] { "TrdVersion_Edit" })) ;
        }

        public bool CanDeleteTrd()
        {
            if (HttpContext.Current.User.IsInRole(Role.Partner) || HttpContext.Current.User.IsInRole(Role.SuperUser) || HttpContext.Current.User.IsInRole(Role.Admin))
                return true;

            return false;
        }

        public bool IsNullOrEmptyXmlTrd(TrdVersion version)
        {
            return string.IsNullOrEmpty(version?.XmlTrd);
        }

        public bool CanDownload()
        {
            return (AuthorizationService.CheckAccess(HttpContext.Current.User, new[] { "TrdVersion_Download" }));
        }

        public List<SelectListItem> SelectOptions()
        {
            List<SelectListItem> options = new List<SelectListItem>();
            options.Add(new SelectListItem { Value = "manual", Text = "Manual" });
            options.Add(new SelectListItem { Value = "automatico", Text = "Automatico" });

            return options;
        }
        public List<SelectListItem> SelectTrdVersionTree(Guid trdId)
        {
            var trdVersion = ServiceLocator.Current.GetInstance<ITrdVersionService>();
            List<SelectListItem> trdversionLabel = new List<SelectListItem>();
            foreach (var item in trdVersion.TrdVersions)
            {
                if(item.Id != trdId && !string.IsNullOrEmpty(item.XmlTrd))
                {
                    trdversionLabel.Add(new SelectListItem { Value = item.Id.ToString(), Text = item.VersionLabel });

                }
                
            }
            
            return trdversionLabel;
        }
        public List<SelectListItem> SelectTrdVersionValueInitial(Guid trdId)
        {
            var trdVersion = ServiceLocator.Current.GetInstance<ITrdVersionService>();
            List<SelectListItem> XmlTrdInitialValue = new List<SelectListItem>();
            foreach (var item in trdVersion.TrdVersions)
            {
                if (item.Id != trdId && !string.IsNullOrEmpty(item.XmlTrdInitialValue))
                {

                    XmlTrdInitialValue.Add(new SelectListItem { Value = item.Id.ToString(), Text = item.VersionLabel });

                }

            }

            return XmlTrdInitialValue;
        }
    }
}
