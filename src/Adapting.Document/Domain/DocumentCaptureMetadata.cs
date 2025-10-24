namespace Adapting.Document.Domain
{
    public class DocumentCaptureMetadata
    {
        // Códigos de los campos del esquema de captura
        public static string DeviceCode = "deviceCode";
        public static string DeviceName = "deviceName";
        public static string DeviceVersion = "deviceVersion";
        public static string CaptureIp = "captureIp";
        public static string CaptureDate = "captureDate";
        public static string CaptureMac = "captureMac";
        public static string CodeGenerator = "codeGenerator";
        public static string OriginalFormat = "originalFormat";

        // Códigos de dipositivos de captura
        public static string StandardNewCode = "standardNewAbox";
        public static string QuickNewCode = "quickNewAbox";
        public static string FormNewCode = "formNewAbox";

        // Nombres de dispositivos de captura
        public static string StandardNewName = "Alta normal";
        public static string QuickNewName = "Alta rápida";
        public static string FormNewName = "Alta desde formulario";

        // Campos para el registro de E/S
        public static string RegistryDeviceCode = "registryDevice"; // dispositivo de captura desde donde se ha pasado el documento por E/S, puede ser distinto al del alta
        public static string RegistryCaptureDate = "registryDate";
        public static string RegistryAuthor = "registryAuthor"; // código de usuario que ha pasado el documento por registro de E/S
        public static string RegistryPreviousCode = "registryPreviousCode"; // código del documento antes de pasarlo por registro de E/S

        /// <summary>
        /// Id del documento orginal del que se originó la copia
        /// </summary>
        public static string CopySourceId = "copySourceId";
    }

}