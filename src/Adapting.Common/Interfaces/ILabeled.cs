namespace Adapting.Common.Interfaces
{
    using System;

    /// <summary>
    /// Todas aquellas entidades que la implementen, serán entidades etiquetables.
    /// </summary>
    public interface ILabeled
    {
        /// <summary>
        /// Indica si ya se ha generado la etiqueta de la entidad
        /// </summary>
        bool IsLabeled { get; set; }

        /// <summary>
        /// Indica la fecha en la que fue etiquetado el elemento
        /// </summary>
        DateTime? LabeledDate { get; set; }
    }
}
