namespace Adapting.Common.Licensing
{
    /// <summary>
    /// Representa las características de abox que se pueden habilitar por licencia
    /// </summary>
    public static class LicenseFeatures
    {
        /// <summary>
        /// Indica que el módulo Document esta disponible
        /// </summary>
        public static string Document = "document";

        /// <summary>
        /// Indica que el módulo WebManager esta disponible
        /// </summary>
        public static string WebManager = "webmanager";

        /// <summary>
        /// Indica que se pueden dar de alta nuevos worklofws
        /// </summary>
        public static string NewWorkflows = "new_workflows";

        /// <summary>
        /// Indica que el módulo Shop esta disponible
        /// </summary>
        public static string Shop = "shop";

        /// <summary>
        /// Indica que el módulo de campus esta disponible
        /// </summary>
        public static string Campus = "campus";

        /// <summary>
        /// Indica que esta disponible la api de webservice de abox
        /// </summary>
        public static string ApiWsCapture = "api_ws_capture";

        /// <summary>
        /// Indica que se pueden dar de alta nuevos tipos documentales
        /// </summary>
        public static string NewDocumentTypes = "new_document_types";

        /// <summary>
        /// Indica que se pueden dar de alta nuevos tipos de expedientes
        /// </summary>
        public static string NewCaseFolderTypes = "new_caseFolder_types";

        /// <summary>
        /// Indica que se pueden dar de alta nuevos usuarios pasivos
        /// </summary>
        public static string NewPassiveUsers = "new_passive_users";

        /// <summary>
        /// Indica que se pueden dar de alta nuevos sitios web
        /// </summary>
        public static string NewSites = "new_sites";

        /// <summary>
        /// Indica que se podrán configurar varios idiomas en abox
        /// </summary>
        public static string MultiLanguage = "multilanguage";

    }
}
