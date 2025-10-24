namespace Adapting.AboxReport
{
    using Common.Attributes;
    using Core.Application;

    [Module("AboxReport")]
    public class AboxReportModule : Module
    {
        public static string ModuleName
        {
            get { return "AboxReport"; }
        }
        
        public override void Init()
        {
            //To do initial actions
        }
    }
}