namespace Adapting.Core.Messaging
{
    /// <summary>
    /// Representa un fichero adjunto que se va a enviar por correo
    /// </summary>
    public class Attachment
    {
        public string Name { get; set; }

        public string Path { get; set; }

        public string Extension { get; set; }
    }
}
