namespace Adapting.Document.Models
{
    using System;
    using System.Collections.Generic;
    using System.Web.Mvc;
    using Common.Interfaces;
    using Core.Contents;
    using Core.Membership;
    using Core.Web.Extensions;
    using Core.Web.Models;
    using Network.Web.Models;
    using NHibernate.Validator.Engine;

    public class PermissionReportModel : BaseViewModel, IViewModel
    {
        public string SelectedEntityName { get; set; }
        public IEntity<Guid> SelectedEntity { get; set; }
        public IList<INode> RootFolders { get; set; }

        public Role SelectedRole { get; set; }
        public INode Node { get; set; }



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

        public void Validate(Controller controller)
        {
            if (this.SelectedEntity==null)
            {
                controller.ModelState.AddModelError("selectedEntityId", controller.Resource("Document, NoSelectedEntityForPermissionsReport"));
            }
        }
    }
}
