namespace Adapting.Network.Serializers
{
    using System.Collections.Generic;

    /// <summary>
    /// Representa el resultado de serializar los metadadatos de un contenido
    /// </summary>
    public class SetMetadataSerializerResult
    {
        public SetMetadataSerializerResult()
        {
            WarningMessages = new List<string>();
        }

        public IList<string> WarningMessages { get; set; }

        public bool IsValid { get; set; }

    }
}
