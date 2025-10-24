using System;
using System.Collections.Generic;

namespace Adapting.Core.Web.Util
{
    public static class DelegateUtils
    {
        public delegate DateTime? GetDateClassification(Guid documentId, Guid casefolderId);
        public delegate string GetIsReference(Guid documentId, Guid casefolderId);
        public delegate List<FoliationAnnexInServe> GetFileAnnxeInServer(Guid documentId);
    }

    public class FoliationAnnexInServe
    {
        public string Name { get; set; }
        public string Mark { get; set; }
        public string NDocs { get; set; }
        public string Size { get; set; }
        public string DateCreation { get; set; }
        public string DateRecord { get; set; }
        public string Format { get; set; }
        public string Code { get; set; }
    }
}
