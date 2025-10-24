namespace Adapting.Common.XML
{
    using System.IO;
    using System.Xml;
    using System.Xml.Schema;

    /// <summary>
    /// Validación XSD de un documento XML
    /// </summary>
    public static class XMLValidator
    {
        /// <summary>
        /// Comprueba que el xml se corresponde con la estructura predefinida en el xsd
        /// </summary>
        /// <param name="xml"></param>
        /// <param name="xsd"></param>
        /// <param name="xmlNameSpace">Namespace que hay que añadirle al xml</param>
        /// <returns></returns>
        public static XmlValidationResponse Validate(Stream xml, Stream xsd, string xmlNameSpace)
        {
            // Create the XmlSchemaSet class.
            var sc = new XmlSchemaSet();
            var xsdReader = XmlReader.Create(xsd);

            // Add the schema to the collection.
            sc.Add(xmlNameSpace, xsdReader);

            // Set the validation settings.
            var settings = new XmlReaderSettings
            {
                ValidationType = ValidationType.Schema,
                Schemas = sc
            };

            // Create the XmlReader object.
            var reader = XmlReader.Create(xml, settings);

            // Parse the file. 
            try
            {
                while (reader.Read())
                {
                    continue;
                }
            }
            catch (XmlSchemaException ex)
            {
                return new XmlValidationResponse(XmlValidationResult.Invalid, ex.Message);
            }
            catch (XmlException ex)
            {
                return new XmlValidationResponse(XmlValidationResult.Invalid, ex.Message);
            }


            return new XmlValidationResponse(XmlValidationResult.Ok);
        }

        /// <summary>
        /// Valida un XML dado contra un XSD.
        /// </summary>
        /// <param name="xmlPath">Ruta del XML a validad.</param>
        /// <param name="xsdPath">Ruta del XSD a usar para validar.</param>
        /// <param name="xmlNameSpace">Namespace que hay que añadirle al xml </param>
        /// <returns>Una respuesta de validación con los resultados.</returns>
        public static XmlValidationResponse Validate(string xmlPath, string xsdPath, string xmlNameSpace)
        {            
            if (!File.Exists(xsdPath))
            {
                return new XmlValidationResponse(XmlValidationResult.XsdFileNotFound);
            }

            if (!File.Exists(xmlPath))
            {
                return new XmlValidationResponse(XmlValidationResult.XmlFileNotFound);
            }

            var xmlFileStream = new FileStream(xmlPath, FileMode.Open, FileAccess.Read);
            
            var xsdFileStream = new FileStream(xsdPath, FileMode.Open, FileAccess.Read);

            var isValid = Validate(xmlFileStream, xsdFileStream,xmlNameSpace);

            xmlFileStream.Close();

            xsdFileStream.Close();
            
            return isValid;
        }
    }
}
