using System;
using Adapting.Core.Contents;

namespace Adapting.Common.Interfaces
{
    /// <summary>
    /// Esta interfaz es usada para las entidades auditables
    /// </summary>
    public interface IRecordable
    {

        /// <summary>
        /// Indica si el documento es un record
        /// </summary>
        bool IsRecord { get; set; }

        /// <summary>
        /// Fecha de creación del record
        /// </summary>
        DateTime? RecordDateCreated { get; set; }

        /// <summary>
        /// Usuario que creó el record
        /// </summary>
        string RecordAuthor { get; set; }

        /// <summary>
        /// Fecha de la última vez que se verificó el hash del record
        /// </summary>
        DateTime? RecordDateHashChecked { get; set; }

        /// <summary>
        /// Fichero con información del contenido para verificar el record
        /// </summary>
        File RecordFile { get; }

    }
}