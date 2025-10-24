namespace Adapting.Common.Interfaces
{
    using System.Collections.Generic;
    using System.IO;

    /// <summary>
    /// Interfaz a implementar por todas las entidades que se puedan importar
    /// </summary>
    public interface IImportSerializer
    {
        /// <summary>
        /// Valida que el xml a deserializar es válido
        /// </summary>
        ImportResult ValidateDeserialization(Stream stream, bool overwrite, string importCode, int init, int range, bool updateClosed = false);

        /// <summary>
        /// Importa elementos a partir de un xml
        /// </summary>
        /// <param name="stream">Stream del fichero xml con los elementos a importar</param>
        /// <param name="overwrite">Indica si se actualizan los datos de los elementos ya existentes en la BD</param>
        /// <param name="importCode">Código para localizar los ficheros físicos a importar que deberán estar en el repositorio temporal</param>
        /// <returns></returns>
        ImportResult Deserialize(Stream stream, bool overwrite, string importCode, int init, int range, bool updateClosed = false);
        AdvancedImportResult ValidateDeserializationAdvancedImport(Stream stream, bool overwrite, string body, string idTempTemplate, string lastId = "", string LastImportId ="");
        /// <summary>
        /// Importa elementos a partir de un xml
        /// </summary>
        /// <param name="stream">Stream del fichero xml con los elementos a importar</param>
        /// <param name="overwrite">Indica si se actualizan los datos de los elementos ya existentes en la BD</param>
        /// <param name="importCode">Código para localizar los ficheros físicos a importar que deberán estar en el repositorio temporal</param>
        /// <returns></returns>
        AdvancedImportResult AdvancedImportDeserialize(Stream stream, bool overwrite, string importCode, int init, int range, string body, string idTempTemplate,string lastId = "",string LastImportId="");

    }

    /// <summary>
    /// Representa el resultado de la importación
    /// </summary>
    public class ImportResult
    {
        /// <summary>
        /// Indica si la importación se ha realizado con éxito, o bien que los elementos del fichero xml a importar son válidos
        /// </summary>
        public bool IsValid { get; set; }

        /// <summary>
        /// Mensajes de error o warning de la importación
        /// </summary>
        public IList<string> WarningMessages { get; set; }

        /// <summary>
        /// Mensajes de la importación
        /// </summary>
        public IList<string> ImportMessages { get; set; }

        /// <summary>
        /// Resumen de la importación
        /// </summary>
        public IList<string> Summary { get; set; }

        /// <summary>
        /// Determina si la importación llego al final
        /// </summary>
        public bool final { get; set; }

        /// <summary>
        /// Habilita el import si es correcta la validacion
        /// </summary>
        public bool IsSuccess { get; set; }


        public bool entityImport { get; set; }
    }
    /// <summary>
    /// Representa el resultado de la importación
    /// </summary>
    public class AdvancedImportResult
    {
        /// <summary>
        /// Indica si la importación se ha realizado con éxito, o bien que los elementos del fichero xml a importar son válidos
        /// </summary>
        public bool IsValid { get; set; }
        /// <summary>
        /// Indica el Id del ultimo  documento Importado
        /// </summary>
        public string LastId { get; set; } 
        /// <summary>
        /// Indica el ImportId del ultimo  documento Importado
        /// </summary>
        public string LastImportId { get; set; }


        /// <summary>
        /// Mensajes de error o warning de la importación
        /// </summary>
        public IList<string> WarningMessages { get; set; }

        /// <summary>
        /// Mensajes de la importación
        /// </summary>
        public IList<string> ImportMessages { get; set; }

        /// <summary>
        /// Resumen de la importación
        /// </summary>
        public IList<string> Summary { get; set; }

        /// <summary>
        /// Determina si la importación llego al final
        /// </summary>
        public bool final { get; set; }
    }
}
