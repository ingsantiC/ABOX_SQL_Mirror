namespace Adapting.Network.Models
{
    using System.Collections.Generic;
    using Common.Interfaces;
    using Core.Web.Models;

    public class VersionViewModel : BaseViewModel
    {
        public string MachineName { get; set; }
        public string OSVersion { get; set; }
        public int Processors { get; set; }
        public string NetVersion { get; set; }
        public IDictionary<string, string> Variables { get; set; }
        public IDictionary<string, System.Reflection.Assembly> Modules { get; set; }
    }
}
