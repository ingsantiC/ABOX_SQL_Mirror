using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web.Mvc;
using Adapting.Core.Metadata;
using Adapting.Core.Search;
using Adapting.Core.Web.Models;

namespace Adapting.Document.Models
{
    public class CompressExtensionsViewModel
    {
        public string src { get; set; }
        public string docId { get; set; }
        public string plainTextData { get; set; }
        public IList<MvcHtmlString> htmlFields { get; set; }

    }
}
