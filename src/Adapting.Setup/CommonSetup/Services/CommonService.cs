namespace CommonSetup.Services
{
    using System.IO;
    using System.Xml;


    public static class CommonService
    {
        /// <summary>
        /// Comprueba que en el web.config no se haya dejado el parámetro de compilation debug=true
        /// </summary>
        public static bool CheckDebugModeIsDisabled(string webConfigPath)
        {            
            var isDisabled = false;

            if (File.Exists(webConfigPath))
            {
                var xmlWebConfig = new XmlDocument();

                xmlWebConfig.Load(webConfigPath);

                // Añado el nodo
                var rootNode = xmlWebConfig.DocumentElement;

                if (rootNode == null) return false;

                var compilationNode = rootNode.SelectSingleNode("//configuration//system.web//compilation");

                if (compilationNode != null && compilationNode.Attributes != null)
                {
                    var debugAttribute = compilationNode.Attributes["debug"];
                    if (debugAttribute != null)
                    {
                        if (debugAttribute.Value == "true")
                        {
                            debugAttribute.Value = "false";
                        }

                        isDisabled = true;
                    }
                }

                xmlWebConfig.Save(webConfigPath);
            }

            return isDisabled;
        }
    }
}
