using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Xml;
using System.Xml.Serialization;
using Adapting.Core.Metadata;
using Adapting.Document.Services;
using Adapting.TRD.Serializers;
using Adapting.TRD.Utils;
using InitialValuesRegistrar;
using Microsoft.Practices.ServiceLocation;

namespace Adapting.TRD.Services
{
    public class TrdService : ITrdService
    {
        private const string CalendarPath = "Config\\Calendars\\";

        private ITrdVersionService _trdVersionService;

        private ITrdVersionService TrdVersionService
        {
            get
            {
                return _trdVersionService ??
                    (_trdVersionService = ServiceLocator.Current.GetInstance<ITrdVersionService>());
            }
        }
        public void Initialize()
        {
            // TODO :: Completar la inicialización si es necesaria
        }

        public TrdService()
        {

        }

        /// <summary>
        /// Devuelve el valor por defecto de la TRD
        /// </summary>
        /// <param name="entityType">Codigo del tipo documental</param>
        /// <param name="metadata">Código del metadato</param>
        /// <param name="entity">document o casefolder</param>
        /// <returns>Valor por defecto o el código del metadato si no se encontro definición</returns>
        public string GetValueFromTrd(EntityTypeBase entityType, string metadata, string entity)
        {
            var version = TrdVersionService.GetTrdVersion(entityType.VersionId);
            string dataXml = version != null && !version.IsActive ?/* version.InitialValueFile */string.Empty : string.Empty;
            //(entityType is DocumentType) ? _documentMetadata : _caseFolderMetadata
            return GetValueFromTrdDocument(TrdUtil.LoadTrdMetadata(entity, dataXml), entityType, metadata);
        }

        private string GetValueFromTrdDocument(List<TrdMetadata> trdMetadatas, EntityTypeBase entityType, string metadata)
        {
            if (trdMetadatas.Count != 0)
            {
                var trdMetadata = trdMetadatas.FirstOrDefault(x => x.Code == metadata);

                if (trdMetadata != null)
                {
                    var value = trdMetadata.Types.FirstOrDefault(x => new Regex(@"^" + x.Key + "$").IsMatch(entityType.Code));
                    if (!string.IsNullOrEmpty(value.Key))
                        return value.Value;
                    if (!string.IsNullOrEmpty(trdMetadata.LastDefaultValue))
                        return trdMetadata.LastDefaultValue;
                }
            }
            return metadata;
        }

        public bool ExistHolidaysFile(string xmlFileName)
        {
            return File.Exists(GetFullCalendarPath(xmlFileName));
        }

        public DateTime AddDaysWithHolidays(DateTime initialDate, int daysToAdd, string xmlFileName)
        {
            if (!ExistHolidaysFile(xmlFileName)) return initialDate.AddDays(daysToAdd);

            //Leer XML
            CalendarSerializer calendar;
            using (var stream = File.Open(GetFullCalendarPath(xmlFileName), FileMode.Open))
            {
                var serializer = new XmlSerializer(typeof(CalendarSerializer));
                using (var reader = XmlReader.Create(stream))
                {
                    try
                    {
                        calendar = serializer.Deserialize(reader) as CalendarSerializer;
                        stream.Close();
                        reader.Close();
                    }
                    catch (FormatException ex)
                    {
                        stream.Close();
                        reader.Close();
                        throw new Exception(string.Format("Error en el formato de los datos: {0}", ex.Message));
                    }
                }
            }

            return TrdUtil.CalculateResultDateWithHolidays(initialDate, daysToAdd, calendar);
        }

        public string GetFullCalendarPath(string xmlFileName)
        {
            var holidaysroute = ConfigurationManager.AppSettings["holidaysFile"];
            holidaysroute = string.IsNullOrEmpty(holidaysroute) ? CalendarPath : holidaysroute.Replace("Holidays.xml","");
            var isurlexternal = Regex.IsMatch(holidaysroute, @"\\\\[^\\]+");
            var route = isurlexternal ? holidaysroute : Path.Combine(AppDomain.CurrentDomain.BaseDirectory, holidaysroute);
            return route + xmlFileName + ".xml"; 
        }

    }
}
