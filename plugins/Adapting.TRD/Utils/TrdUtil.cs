using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Xml;
using System.Xml.Linq;
using Adapting.Core.Metadata;
using Adapting.Document.Domain;
using Adapting.Document.Services;
using Adapting.TRD.Serializers;
using InitialValuesRegistrar;
using Microsoft.Practices.ServiceLocation;

namespace Adapting.TRD.Utils
{
    public class TrdUtil
    {
        private static ITrdVersionService _trdVersionService;

        private static ITrdVersionService TrdVersionService
        {
            get
            {
                return _trdVersionService ??
                    (_trdVersionService = ServiceLocator.Current.GetInstance<ITrdVersionService>());
            }
        }
        public static List<TrdMetadata> LoadTrdMetadata(string content, string dataXml)
        {
            
            TrdVersion trdVersion = TrdVersionService.TrdVersions.Where(x => x.IsActive).FirstOrDefault();


            XmlNode xmlTrd = LoadTrdXml(content, trdVersion);
            List<TrdMetadata> metadata = new List<TrdMetadata>();

            if (xmlTrd != null)
            {
                if (xmlTrd[content] != null)
                {
                    foreach (XmlElement xmlMetadata in xmlTrd[content].ChildNodes)
                    {
                        TrdMetadata trdMetadata = new TrdMetadata();
                        trdMetadata.Code = xmlMetadata.Attributes["code"].InnerText;
                        trdMetadata.Type = xmlMetadata.Attributes["type"].InnerText;

                        if (xmlMetadata["defaultValue"] != null)
                        {
                            trdMetadata.FirstDefaultValue = xmlMetadata["defaultValue"].InnerText;
                        }

                        if (xmlMetadata["lastDefaultValue"] != null)
                        {
                            trdMetadata.LastDefaultValue = xmlMetadata["lastDefaultValue"].InnerText;
                        }

                        foreach (XmlElement type in xmlMetadata.GetElementsByTagName("type"))
                        {
                            trdMetadata.Types.Add(type.Attributes["code"].InnerText, type.InnerText);
                        }

                        foreach (XmlElement type in xmlMetadata.GetElementsByTagName("folder"))
                        {
                            trdMetadata.Folders.Add(type.Attributes["code"].InnerText, type.InnerText);
                        }

                        metadata.Add(trdMetadata);
                    }
                }
            }

            return metadata;
        }

        private static XmlNode LoadTrdXml(string content, TrdVersion trdVersion)
        {
            if (trdVersion == null)
            {
                throw new ConfigurationErrorsException("No existe versión activa de TRD");
            }

            if (string.IsNullOrEmpty(content))
            {
                throw new ConfigurationErrorsException("No se define la entidad en el cual se tomaran los valores iniciales del XML");
            }

            TrdValues trdValue = TrdVersionService.TrdValues.Where(x => x.Entity.ToLower() == content.ToLower() && x.TrdVersion == trdVersion).FirstOrDefault();

            if (trdValue == null)
            {
                return null;
            }

            if (string.IsNullOrEmpty(trdValue.XmlTrd))
            {
                return null;
            }

            string refMensaje = string.Empty;
            if (!IsValidXml(trdValue.XmlTrd, ref refMensaje))
            {
                throw new ConfigurationErrorsException(refMensaje);
            }


            //Obtenemos el string y lo convertimos a un Stream
            byte[] byteArray = Encoding.UTF8.GetBytes(trdValue.XmlTrd);
            MemoryStream stream = new MemoryStream(byteArray);

            var xmlDocument = new XmlDocument();
            xmlDocument.XmlResolver = null;

            // Configurar los settings del lector XML para ignorar comentarios
            var xmlReaderSettings = new XmlReaderSettings();
            xmlReaderSettings.IgnoreComments = true;

            using (XmlReader xmlReader = XmlReader.Create(stream, xmlReaderSettings))
            {

                xmlDocument.Load(xmlReader);
            }


            XmlNode trdNode = xmlDocument["trd"];
            if (trdNode == null)
            {
                throw new ConfigurationErrorsException("El elemento 'trd' no se encontró en el XML.");
            }

            return trdNode;
           
        }


        private static  bool IsValidXml(string xmlContent, ref string refMensaje)
        {
            try
            {
                XDocument.Load(new StringReader(xmlContent));
                return true;
            }
            catch (Exception e)
            {
                refMensaje =  $"Error al leer el contenido XML: {e.Message}";
                return false;
            }
        }

        public static DateTime CalculateResultDateWithHolidays(DateTime initial, int daysToAdd, CalendarSerializer calendar)
        {
            if (calendar == null || daysToAdd <= 0) return initial;

            var i = 0;
            while (i < daysToAdd)
            {
                initial = initial.AddDays(1);
                if (!calendar.IsIn(initial)) i++;
            }

            return initial;
        }

        public static DateTime CalculateResultDateWithHolidaysInHours(DateTime initial, int hoursToAdd, CalendarSerializer calendar)
        {
            if (calendar == null || hoursToAdd <= 0) return initial;

            DateTime dateTimeAux = initial.AddHours(hoursToAdd);
            var i = 0;
            var countAux = 30;
            while (i < countAux)
            {
                if (!calendar.IsIn(dateTimeAux))
                {
                    i++;
                    initial = dateTimeAux;
                    break;
                }
                else
                {
                    dateTimeAux = dateTimeAux.AddDays(1);
                }
            }
            return initial;
        }
    }
}
