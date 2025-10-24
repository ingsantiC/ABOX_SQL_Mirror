namespace Adapting.Common.Messaging.Impl
{
    using System.IO;
    using DocumentFormat.OpenXml.Packaging;
    using DocumentFormat.OpenXml.Spreadsheet;

    /// <summary>
    /// Motor de plantillas base OpenXml para documentos de Office 2007
    /// </summary>
    public abstract class OpenXmlTemplateEngineBase : TemplateEngineBase
    {
        /// <summary>
        /// Copia la plantilla, para luego aplicarle los campos
        /// </summary>
        /// <param name="templateFile">Plantilla que se quiere copiar</param>
        /// <param name="outputFile">Plantilla sobre la que se va a plicar los cambios</param>
        protected static void CopyTemplate(string templateFile, string outputFile)
        {
            if (File.Exists(templateFile))
            {
                File.Copy(templateFile, outputFile, true);
            }
        }

        /// <summary>
        /// Inserta en una excel un nuevo valor de un string
        /// </summary>
        protected static int InsertSharedStringItem(string text, SharedStringTablePart shareStringPart)
        {
            // If the part does not contain a SharedStringTable, create one.
            if (shareStringPart.SharedStringTable == null)
            {
                shareStringPart.SharedStringTable = new SharedStringTable();
            }

            int i = 0;

            // Iterate through all the items in the SharedStringTable. If the text already exists, return its index.
            foreach (SharedStringItem item in shareStringPart.SharedStringTable.Elements<SharedStringItem>())
            {
                if (item.InnerText == text)
                {
                    return i;
                }

                i++;
            }

            // The text does not exist in the part. Create the SharedStringItem and return its index.
            shareStringPart.SharedStringTable.AppendChild(new SharedStringItem(new Text(text)));
            shareStringPart.SharedStringTable.Save();

            return i;
        }

        /// <summary>
        /// Trae la lista de codigos de metadatos insertados en la plantilla.
        /// </summary>
        public override string[] GetMetadataCodes(string templateFile)
        {
            return new string[] { };
        }
    }
}
