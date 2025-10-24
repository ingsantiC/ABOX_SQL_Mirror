using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Adapting.Core.Contents;

namespace Adapting.Core.Web.Models
{
    public class SigninContentFormViewModel
    {
        public SigninContentFormViewModel()
        {
            PropertyContent = new List<string>();
        }

        public StaticContent Content { get; set; }
        public string FieldId { get; set; }
        public List<string> PropertyContent { get; set; }
        public Boolean Valid { get; set; }
        public string ToolTipInformation { get; set; }
        public string ToolTipInfoToValidate { get; set; }
    }
}
