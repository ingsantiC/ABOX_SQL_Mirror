namespace Adapting.Archivo
{
    using Core.Application;
    using Common.Attributes;

    [Module("Archivo")]
    public class ArchivoModule : Module
    {
        public static string ModuleName
        {
            get { return "Archivo"; }
        }
        public static string ContainersRepository
        {
            get { return "Containers"; }
        }
        public static string ServicesRepository
        {
            get { return "Services"; }
        }

        public override void Init()
        {

        }
    }
}
