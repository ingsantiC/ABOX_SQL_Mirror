namespace Adapting.Document.Models
{
    using Adapting.Network.Models;
    using Domain;
    using Network.Models.Contents;
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.Web.Mvc;

    public class DocumentPermissionsFormViewModel : PermissionsFormViewModelBase<Document>
    {
        public bool CanChangeDocumentTypeOnHolder { get; set; }
        public string DocumentCode { get; set; }
        public string DocumentVersion { get; set; }
        public LevelRiskPermissionViewModel LevelRiskPermissionViewModel { get; set; }
        public string ClickButtomPermission { get; set; }
        
    }
}
