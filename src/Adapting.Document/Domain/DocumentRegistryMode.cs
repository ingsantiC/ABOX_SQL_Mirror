namespace Adapting.Document.Domain
{
    /// <summary>
    /// Enumerado utilizado para indicar el modo del alta de un documento,
    /// se suele utilizar en algunos proyectos para decidir los criterios 
    /// a seguir a la hora de asignar códigos a los documentos nuevos
    /// </summary>
    public enum DocumentRegistryMode
    {
        Normal,
        In,
        Out,
        Undefined
    }
}
