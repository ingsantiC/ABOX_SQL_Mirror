using System.Linq;
using Adapting.Core.Application;
using Microsoft.Practices.ServiceLocation;

namespace Adapting.Archivo
{
    public class ArchivoSettings : IArchivoSettings
    {
        private IConfigurationService configurationService;

        public string ContainerCodeGenerator { get; set; }
        public string ContainerTypeCodeGenerator { get; set; }
        public string ServiceTypeCodeGenerator { get; set; }
        public string ServiceCodeGenerator { get; set; }
        public int IdArchivoGestion { get; set; }
        public int IdArchivoHistorico { get; set; }
        public int IdArchivoCentral { get; set; }
        public bool IsActivedService { get; set; }
        public string FolderCode { get; set; }
        public int NumSubContainerOnBrowser { get; set; }
        public bool IsEnabledSeeMoreOnContainerBrowser { get; set; }
        public string EstadoPrestamoDoc { get; set; }
        public string EstadoPrestamoExp { get; set; }
        public string TipoAlmacenDoc { get; set; }
        public string TipoAlmacenExp { get; set; }
        public string AccesiblePrestamoExp { get; set; }
        public string TipoArchivo { get; set; }
        public bool ValidateOrganizationInArchive { get; set; }

        public static IArchivoSettings Current
        {
            get
            {
                return ServiceLocator.Current.GetInstance<IArchivoSettings>();
            }
        }

        public ArchivoSettings(IConfigurationService configurationService)
        {
            this.configurationService = configurationService;

            this.UpdateSettings();
        }


        public void UpdateSettings()
        {

           var settings = (from entry in this.configurationService.FindAllConfigurationEntries()
                            where entry.Section == "Archivo"
                            select entry).ToDictionary(e => e.Keyword, e => e);

            this.ContainerCodeGenerator = settings["ContainerCodeGenerator"].GetValueAsString();
            this.ContainerTypeCodeGenerator = settings["ContainerTypeCodeGenerator"].GetValueAsString();
            this.ServiceCodeGenerator = settings["ServiceCodeGenerator"].GetValueAsString();

            settings = (from entry in this.configurationService.FindAllConfigurationEntries()
                        where entry.Section == "Network"
                        select entry).ToDictionary(e => e.Keyword, e => e);

            this.EstadoPrestamoDoc = settings["EstadoPrestamoDoc"].GetValueAsString();
            this.EstadoPrestamoExp = settings["EstadoPrestamoExp"].GetValueAsString();
            this.TipoAlmacenDoc = settings["TipoAlmacenDoc"].GetValueAsString();
            this.TipoAlmacenExp = settings["TipoAlmacenExp"].GetValueAsString();
            this.AccesiblePrestamoExp = settings["AccesiblePrestamoExp"].GetValueAsString();
            this.TipoArchivo = settings["TipoArchivo"].GetValueAsString();
            this.ValidateOrganizationInArchive = settings["ValidateOrganizationInArchive"].GetValueAsBool();
        }
    }
}
