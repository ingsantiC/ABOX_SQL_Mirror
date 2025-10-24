namespace Adapting.Core.Contents
{
    using System;
    using System.Collections.Generic;
    using Common.Interfaces;

    /// <summary>
    /// Interfaz a implementar por aquellos contenidos que contienen contenidos relacionados pero que no son hijos del contenido ni son relaciones.
    /// </summary>
    public interface IHasRelatedContents: IEntity<Guid>
    {
        IList<StaticContent> RelatedContents { get; }
    }
}
