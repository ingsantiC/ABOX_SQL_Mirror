using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Adapting.Document.WebServices.FormData
{
    public class IniciaSesionFormData
    {
        public string usuario { get; set; }
        public string clave { get; set; }
        public string acceso { get; set; }
        public bool rememberMe { get; set; }
        public string deviceToLogin { get; set; }
    }
}
