namespace Adapting.Core.Contents
{
    using Metadata;

    /// <summary>
    /// Interfaz a implemetar por aquellas clases que no son StaticContent y se quiere 
    /// tener Metadatos de una forma homogenea al resto de contenidos (ejem: User, Organization)
    /// </summary>
    public interface IHasContent : IHasMetadata
    {
        StaticContent Content { get; set; }
    }
}