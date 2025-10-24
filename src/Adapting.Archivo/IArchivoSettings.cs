namespace Adapting.Archivo
{
    using Core.Web.Settings;
    public interface IArchivoSettings : ISettings
    {
        string ContainerCodeGenerator { get; set; }
        string ContainerTypeCodeGenerator { get; set; }
        string ServiceTypeCodeGenerator { get; set; }
        string ServiceCodeGenerator { get; set; }
        int IdArchivoGestion { get; set; }
        int IdArchivoHistorico { get; set; }
        int IdArchivoCentral { get; set; }
        bool IsActivedService { get; set; }
        string FolderCode { get; set; }
        int NumSubContainerOnBrowser { get; set; }
        bool IsEnabledSeeMoreOnContainerBrowser { get; set; }

        ///<summary>
        /// Contiene los valores del listado de estado de prestamo en esquema de documentos
        ///</summary>
        string EstadoPrestamoDoc { get; set; }

        ///<summary>
        /// Contiene los valores del listado de estado de prestamo en esquema de expedientes
        ///</summary>
        string EstadoPrestamoExp { get; set; }

        ///<summary>
        /// Contiene los valores del listado de tipo de almacen en esquema de documentos
        ///</summary>
        string TipoAlmacenDoc { get; set; }

        ///<summary>
        /// Contiene los valores del listado de tipo de almacen en esquema de expedientes
        ///</summary>
        string TipoAlmacenExp { get; set; }

        ///<summary>
        /// Contiene los valores del listado de accesible a prestamo en esquema de expedientes
        ///</summary>
        string AccesiblePrestamoExp { get; set; }

        ///<summary>
        /// Contiene los valores del listado de tipo de archivo en esquema de archivo
        ///</summary>
        string TipoArchivo { get; set; }

        ///<summary>
        /// Permite indicar si la Organización será tenida en cuenta al archivar
        ///</summary>
        bool ValidateOrganizationInArchive { get; set; }

    }
}
