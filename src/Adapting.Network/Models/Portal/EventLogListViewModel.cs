namespace Adapting.Network.Models.Portal
{
    using Adapting.Network.Web.Models.Portal;
    using Core.Application;
    using Core.Web.Models;
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Xml.Serialization;
    public class EventLogListViewModel : NhListViewModel<EventLog>
    {
        public string Title { get; set; }

        public string Username { get; set; }

        public string ModuleName { get; set; }

        /// <summary>
        /// Nombre del tipo de entitdad (Role, Tipo documental, Usuario, etc.)
        /// </summary>
        public string EntityType { get; set; }

        public static string GetLastItemValue(string xml)
        {
            XmlSerializer serializer = new XmlSerializer(typeof(Data));
            using (StringReader reader = new StringReader(xml))
            {
                // Deserializar el XML en un objeto Data
                Data data = (Data)serializer.Deserialize(reader);

                // Obtener el último item de la lista
                if (data.Items != null && data.Items.Count > 0)
                {
                    Item lastItem = data.Items[data.Items.Count - 1];
                    return lastItem.Value; // Retornar el value del último item
                }
            }

            return null; // Si no hay items, retornar null
        }

        public bool GetFilterStarDateAndFilterActive(EventLogListViewModel model)
        {
            if (!model.Filter.IsActive) return true;
            if (model.Filter is EventLogFilter eventLogFilter && !eventLogFilter.StartDate.HasValue)
                return true;

            return false;
        }
    }

 

    [XmlRoot("data")]
    public class Data
    {
        [XmlElement("item")]
        public List<Item> Items { get; set; }
    }

    public class Item
    {
        [XmlElement("type")]
        public string Type { get; set; }

        [XmlElement("value")]
        public string Value { get; set; }
    }

    

}
