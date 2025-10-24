namespace Adapting.Document.Helpers
{
    using Core.Contents;
    using Domain;
    using Domain.Compress;
    using System;
    using System.Threading;

    public class DocumentRelationGridItem
    {
        public bool IsBidirecctional { get; set; }
        public RelationType RelationType { get; set; }
        public bool Relationinactive { get; set; }

        public string  IsRelationinactive {
            get
            {
                return Relationinactive ? "Si" : "No";
            }

                }

        public Guid Id {
            get
            {
                if (Document !=null)
                {
                    return Document.Id;
                }
                if (DocumentCompressed !=null)
                {
                    return DocumentCompressed.Id;
                }
                return Guid.Empty;
            }
        }
        public bool IsArchived {
            get
            {
                return Document != null ? Document.IsArchived : false;
            }
        }
     public bool IsLocked
        {
            get
            {
                return Document != null ? Document.IsLocked : false;
            }
        }
        public string LockedBy
        {
            get
            {
                return   Document != null ? Document.LockedBy : "";
                
            }
        }
        public string Title
        {
            get
            {
                if(Document !=null)
                {
                    return Document.Title.ToString(Thread.CurrentThread.CurrentCulture.Name);
                }
                if (DocumentCompressed!=null)
                {
                    return DocumentCompressed.Name;
                }
                return "";
            }
        }
       public string WorkflowState
        {
            get
            {
                if (Document !=null)
                {
                    return Document.WorkflowState;
                }
                if (DocumentCompressed !=null)
                {
                    return DocumentCompressed.WorkflowState ;
                }
                return "";
            }
        }
       public DocumentCompressed DocumentCompressed { get; set; }
        public Document Document { get; set; }
        public string EntityType
        {
            get
            {
                if (Document !=null)
                {
                    return Document.EntityType != null ? Document.EntityType.Name.ToString () +"["+ Document.EntityType.Code +"]": "";
                }
                if (DocumentCompressed !=null)
                {
                    return DocumentCompressed.DocumentTypeCompressed != null ?   DocumentCompressed.DocumentTypeCompressed.Name+"["+ DocumentCompressed.DocumentTypeCompressed.Code+"]"  :
                        DocumentCompressed.Trd != null ? DocumentCompressed.Trd.Name+"["+ DocumentCompressed.Trd.Code+"]"  : "";
                }
                return "";
            }
        }
        public bool IsRecord {
            get
            {
                return Document != null ? Document.IsRecord : false;
            }
        }
        public string VersionLabel
        {
            get
            {
                if (Document !=null)
                {
                    return Document.VersionLabel;
                }
                if(DocumentCompressed !=null )
                {
                    return DocumentCompressed.VersionLabel;
                }
                return "";
            }
        }
        public DateTime  DateCreated
        {
            get
            {
                if (Document !=null)
                {
                    return Document.DateCreated.ToLocalTime();
                }
                if (DocumentCompressed != null)
                {
                    return DocumentCompressed.DateCreated.ToLocalTime();
                }
                return DateTime .Now ;
            }
        }
        public string Code
        {
            get
            {
                return Document != null ? Document.Code : DocumentCompressed != null ? DocumentCompressed.Code : "";
            }
        }
        public string Author
        {
            get
            {
                return Document != null ? Document.Author  : DocumentCompressed != null ? DocumentCompressed.Author  : "";
            }
        }

    }
}
