using Adapting.Archivo.Models;
using Adapting.Document.Domain;
using Adapting.Document.Domain.Compress;
using Adapting.Document.Services;
using Microsoft.Practices.ServiceLocation;
using System;

namespace Adapting.Archivo.Helpers
{
    public class CaseFolderHelper
    {
        private static IDocumentService _DocumentService;
        private static IDocumentService DocumentService
        {
            get { return _DocumentService ?? (_DocumentService = ServiceLocator.Current.GetInstance<IDocumentService>()); }
        }
        private static ICompressService _CompressService;
        private static ICompressService CompressService
        {
            get { return _CompressService ?? (_CompressService = ServiceLocator.Current.GetInstance<ICompressService>()); }
        }
        public static ArchiveViewerEntity GetCaseFolder(Guid folderId)
        {
            CaseFolder caseFolder = DocumentService.GetCaseFolder(folderId);
            if (caseFolder != null)
            {
                return new ArchiveViewerEntity()
                {
                    Id = caseFolder.Id,
                    Title = caseFolder.Name,
                    Code = caseFolder.Code,
                    TypeTitle = caseFolder.EntityType.Name.ToString(),
                    TypeId = caseFolder.EntityType.Id,
                    Entity = caseFolder.EntityType.Entity,
                    IsInactive = false
                };
            }
            else
            {
                FolderCompressed caseFolderI = CompressService.GetFolderCompressed(folderId);
                if (caseFolderI != null)
                {
                    return  new ArchiveViewerEntity()
                    {
                        Id = caseFolderI.Id,
                        Title = caseFolderI.Name,
                        Code = caseFolderI.Code,
                        TypeId = caseFolderI.FolderTypeCompressed != null ? caseFolderI.FolderTypeCompressed.Id : caseFolderI.TrdId != Guid.Empty ? caseFolderI.TrdId : Guid.Empty,
                        TypeTitle = caseFolderI.FolderTypeCompressed != null ? caseFolderI.FolderTypeCompressed.Name : caseFolderI.TrdId != Guid.Empty ? caseFolderI.Trd.Name : string.Empty,
                        TypeCode = caseFolderI.FolderTypeCompressed != null ? caseFolderI.FolderTypeCompressed.Code : caseFolderI.TrdId != Guid.Empty ? caseFolderI.Trd.Code : string.Empty,
                        Entity = caseFolderI.FolderTypeCompressed != null ? caseFolderI.FolderTypeCompressed.Entity : caseFolderI.TrdId != Guid.Empty ? caseFolderI.Trd.EntityTypeRef.Entity : "casefolder",
                        IsInactive = true
                    };
                }
                return null;
            }
        }
    }
}
