/*
 * 
 * @Description:
 * ContainerType: Crear un Tipo de Contenedor en el módulo de custodia
 * La clase hereda de EntityTypeBase ya que el contenedor presenta una estructura
 * parecida a la de Carpetas en Abox * 
 * 
 * @Author Karen Gómez
 */
namespace Adapting.Archivo.Domain
{
    using System.Collections.Generic;
    using System.Runtime.Serialization;
    using Adapting.Core.Metadata;

    [DataContract(Name = "ContainerType", Namespace = "Adapting.Archivo.Domain")]
    public class ContainerType : EntityTypeBase
    {
        /// <summary>
        /// Código con el que se identifica el tipo de Contenedor raíz, del que heredan todos
        /// </summary>
        public static string RootCode = "RootContainerType";
        /// <summary>
        /// Capacidad del Contenedor para almacenar otros contenedores- Tamaño máximo 
        /// </summary>
        public virtual int CapacityContainer { get; set; }
        /// <summary>
        /// Capacidad del Contenedor para almacenar documentos- Tamaño máximo 
        /// </summary>
        public virtual int CapacityDocument { get; set; }
        /// <summary>
        /// Saber si el contenedor permite documentos
        /// </summary>
        public virtual bool AllowsDocuments { get; set; }
        /// <summary>
        /// Saber si el contenedor permite metros lineales
        /// </summary>
        public virtual bool LinearMeters { get; set; }
        /// <summary>
        /// Ruta de la imagen pequeña rellena por defecto del tipo de entidad actual
        /// </summary>
        public static string DefaultSmallFilledContainerImageSource = "~/Content/Images/caja_cerrada.png";
        /// <summary>
        /// Ruta de la imagen grande rellena por defecto del tipo de entidad actual
        /// </summary>
        public static string DefaultLargeFilledContainerImageSource = "~/Content/Images/contenedor_lleno.png";
        /// <summary>
        /// Ruta de la imagen pequeña vacia por defecto del tipo de entidad actual
        /// </summary>
        public static string DefaultSmallEmptyContainerImageSource = "~/Content/Images/caja_abierta.png";
        /// <summary>
        /// Ruta de la imagen grande vacia por defecto del tipo de entidad actual
        /// </summary>
        public static string DefaultLargeEmptyContainerImageSource = "~/Content/Images/contenedor_vacio.png";
        /// <summary>
        /// Identificador de la imagen pequeña rellena
        /// </summary>
        public static string SmallFilledContainerImage = "smallFilledContainerImage";
        /// <summary>
        /// Identificador de la imagen grande rellena
        /// </summary>
        public static string LargeFilledContainerImage = "largeFilledContainerImage";
        /// <summary>
        /// Identificador de la imagen pequeña vacia
        /// </summary>
        public static string SmallEmptyContainerImage = "smallEmptyContainerImage";
        /// <summary>
        /// Identificador de la imagen grande vacia
        /// </summary>
        public static string LargeEmptyContainerImage = "largeEmptyContainerImage";
        public ContainerType()
        {
            this.Entity = "Container";
            Schemas = new List<Schema>();
            Children = new List<EntityTypeBase>();
        }       
    }
}
