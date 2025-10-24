using Adapting.Common.Interfaces;

namespace Adapting.Document.Helpers
{
    using System;
    using System.Collections.Generic;
    using Domain;

    public class ExpectedDocumentGridItem 
    {
        private Document document;

        public Document Document 
        { 
            get 
            {
                if (isExpectedDocument)
                {
                    return Holder.Document;
                }
                return this.document;
            }
            
            set { document = value; }
        }

        public IList<IEntity<Guid>> HideRoles { get; set; }

        public CaseFolderHolder Holder { get; set; }

        public bool isExpectedDocument
        {
            get { return !(Holder == null); }
        }

        public bool IsFirstChild = true;
    }
}
