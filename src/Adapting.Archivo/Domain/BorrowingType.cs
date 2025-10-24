using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using Adapting.Core.Metadata;

namespace Adapting.Archivo.Domain
{

    [DataContract(Name = "BorrowingType", Namespace = "Adapting.Archivo.Domain")]
    public class BorrowingType : EntityTypeBase
    {
        /// <summary>
        /// Código con el que se identifica el tipo de carpata raíz, del  que heredan  todos
        /// </summary>
        public const string RootCode = "BorrowingType";

        public virtual string Solicitante { get; set; }
        public virtual string FuncionarioDevuelve { get; set; }
        public virtual string FuncionarioRecibe { get; set; }

        public virtual DateTime FechaSolicitud { get; set; }
        public virtual DateTime FechaEntrega { get; set; }
        public virtual DateTime FechaVencimiento { get; set; }
        public virtual DateTime FechaDevolucion { get; set; }

        public BorrowingType()
        {
            Entity = "Folder";
            Schemas = new List<Schema>();
            Children = new List<EntityTypeBase>();
        }
    }
}
