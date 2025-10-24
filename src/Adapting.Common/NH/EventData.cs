using System.Linq;

namespace Adapting.Common.NH
{
    using System.Collections;
    using System.Collections.Generic;
    using System.Diagnostics.CodeAnalysis;
    using System.Xml.Linq;
    using Culture;
    using Util;

    /// <summary>
    /// Es un XmlData con una inicialización especial para que le pasen una colección
    /// de claves y objetos con sus valores anteriores y presentes.
    /// </summary>
    public class EventData : XmlData
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="EventData"/> class.
        /// </summary>
        /// <param name="data">The data, with a key indicating the property and the old and new values.</param>
        [SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
        public EventData(IDictionary<string, KeyValuePair<object, object>> data)
        {
            InitializeXmlDoc(data);
        }

        private void InitializeXmlDoc(IDictionary<string, KeyValuePair<object, object>> data)
        {
            if (data != null && data.Count > 0)
            {
                var dataElement = new XElement("data");

                foreach (var item in data)
                {
                    var name = item.Key;
                    string fieldId = string.Empty;

                    if (name.StartsWith("id_"))
                    {
                        var pos = name.IndexOf(':');

                        if (pos > -1)
                        {
                            fieldId = name.Substring(0, pos);
                            fieldId = fieldId.Replace("id_", "");

                            if (int.TryParse(fieldId, out var intfieldId))
                                name = name.Substring(pos+1);
                        }
                    }

                    var itemId = new XElement(XName.Get("fieldId"), fieldId);
                    var itemName = new XElement(XName.Get("name"), name);
                    var itemType = new XElement(XName.Get("type"), item.Value.Key.GetType());
                    var itemOldValue = new XElement(XName.Get("oldValue"), FormatObject(item.Value.Key));
                    var itemValue = new XElement(XName.Get("value"), FormatObject(item.Value.Value));

                    dataElement.Add(new XElement(XName.Get("item"), itemName, itemType, itemValue, itemOldValue, itemId));
                }

                this.XmlDoc = new XDocument(dataElement);
            }
            else
            {
                this.XmlDoc = new XDocument();
            }
        }

        private static string FormatObject(object o)
        {
            var collection = o as ICollection;

            if (collection != null)
            {
                return collection.ToString(",");
            }

            var cs = o as CultureString;

            if (cs != null)
            {
                return cs.ToString();
            }

            if(o.GetType().Name.ToLower().Contains("class"))
            {
               return o.GetType().GetProperty("Name")?.GetValue(o, null).ToString();
            }

            return o.ToString();
        }

        public void AddData(IDictionary<string, KeyValuePair<object, object>> datas)
        {
            if (!datas.Any()) return;

            if (string.IsNullOrEmpty(ToString())) InitializeXmlDoc(datas);

            var p = ToXml();

            var actualData = new Dictionary<string, KeyValuePair<object, object>>();

            if (p.Elements(XName.Get("data")) != null)
            {
                var items = p.Elements(XName.Get("data")).Elements(XName.Get("item"));

                foreach (var item in items)
                {
                    var name = item.Element(XName.Get("name"));
                    var oldValues = item.Element(XName.Get("oldValue"));
                    var newValues = item.Element(XName.Get("value"));
                    var fieldId = item.Element(XName.Get("fieldId"));

                    if (name != null && !string.IsNullOrEmpty(name.Value) && oldValues != null && newValues != null)
                    {
                        if (!actualData.ContainsKey(name.Value))
                        {
                            var nameFormat = string.Format("id_{0}:{1}", fieldId.Value, name.Value);
                            actualData.Add(nameFormat, new KeyValuePair<object, object>(oldValues.Value, newValues.Value));
                        }
                    }
                }
            }

            var updateData = false;

            foreach (var data in datas)
            {
                if (!actualData.ContainsKey(data.Key))
                {
                    var itemOldValue = FormatObject(data.Value.Key);
                    var itemValue = FormatObject(data.Value.Value);
                    actualData.Add(data.Key, new KeyValuePair<object, object>(itemOldValue, itemValue));
                    updateData = true;
                }
            }

            if (updateData)
            {
                InitializeXmlDoc(actualData);
                String = this.XmlDoc.ToString(SaveOptions.DisableFormatting);
            }

        }
    }
}