// <copyright file="XmlData.cs" company="Adapting, S.L.">
// Copyright (c) Adapting, S.L. All Rights Reserved.
// </copyright>
// <author>Marc Climent</author>
// <email>m.climent@adapting.com</email>
// <date>2008-11-12</date>
// <summary>XmlData type</summary>

namespace Adapting.Common.NH
{
    using System;
    using System.Xml.Linq;
    using System.Xml.Serialization;

    /// <summary>
    /// XmlData permite almacenar una estructura XML en la base de datos y devolverla como un
    /// XmlDocument utilizable por LINQ.
    /// Además, permite crear un XML a partir de un array de objetos que se serializan para
    /// que se puedan almacenar en base de datos.
    /// Basado en http://www.hibernate.org/368.html
    /// </summary>
    [Serializable]
    public class XmlData : ICloneable
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="XmlData"/> class.
        /// </summary>
        /// <param name="data">The data in xml string format.</param>
        public XmlData(string data)
        {
            if (data == null)
            {
                data = string.Empty;
            }

            this.StringData = data;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="XmlData"/> class.
        /// </summary>
        /// <param name="xml">The XML in a <see cref="XDocument"/>.</param>
        public XmlData(XDocument xml)
        {
            this.XmlDoc = xml;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="XmlData"/> class.
        /// </summary>
        /// <param name="data">The data as an object collection.</param>
        public XmlData(object[] data)
        {
            if (data != null && data.Length > 0)
            {
                var dataElement = new XElement("data");

                foreach (var item in data)
                {
                    if (item is XDocument)
                    {
                        var xd = item as XDocument;

                        if (xd != null)
                        {
                            this.XmlDoc = xd;
                            return;
                        }
                    }

                    var itemType = new XElement(XName.Get("type"), item.GetType());
                    var itemValue = new XElement(XName.Get("value"), item);

                    dataElement.Add(new XElement(XName.Get("item"), itemType, itemValue));
                }

                this.XmlDoc = new XDocument(dataElement);
            }
            else
            {
                this.XmlDoc = new XDocument();
            }
        }

        /// <summary>
        /// 
        /// </summary>
        protected XmlData()
        {
        }

        /// <summary>
        /// Gets or sets the xml string of the data.
        /// </summary>
        /// <value>The string.</value>
        [XmlIgnore]
        public string String
        {
            get { return this.StringData ?? (this.StringData = this.XmlDoc.ToString(SaveOptions.DisableFormatting)); }

            set
            {
                this.StringData = value;
                this.XmlDoc = null;
                this.Unsubscribe();
            }
        }

        /// <summary>
        /// Gets the XML representation of the data.
        /// </summary>
        /// <value>The XML as <see cref="XDocument"/>.</value>
        [XmlAnyElement]
        public XDocument Xml
        {
            get
            {
                if (this.XmlDoc == null)
                {
                    this.XmlDoc = !string.IsNullOrEmpty(this.StringData) ? XDocument.Parse(this.StringData) : new XDocument();

                    this.Subscribe();
                }

                return this.XmlDoc;
            }
        }

        /// <summary>
        /// Xml representation.
        /// </summary>
        protected XDocument XmlDoc { get; set; }

        /// <summary>
        /// String representation.
        /// </summary>
        private string StringData { get; set; }

        /// <summary>
        /// Performs an explicit conversion from <see cref="XmlData"/> to <see cref="System.String"/>.
        /// </summary>
        /// <param name="data">The data to convert.</param>
        /// <returns>The result of the conversion.</returns>
        public static explicit operator string(XmlData data)
        {
            return data.ToString();
        }

        /// <summary>
        /// Performs an explicit conversion from <see cref="XmlData"/> to <see cref="System.Xml.Linq.XDocument"/>.
        /// </summary>
        /// <param name="data">The data to convert.</param>
        /// <returns>The result of the conversion.</returns>
        public static explicit operator XDocument(XmlData data)
        {
            return data.Xml;
        }

        /// <summary>
        /// Gets the XML representation of the data.
        /// </summary>
        /// <returns>The XML data.</returns>
        public XDocument ToXml()
        {
            return this.Xml;
        }

        /// <summary>
        /// Returns a <see cref="T:System.String"/> that represents the current <see cref="T:System.Object"/>.
        /// </summary>
        /// <returns>
        /// A <see cref="T:System.String"/> that represents the current <see cref="T:System.Object"/>.
        /// </returns>
        public override string ToString()
        {
            return this.String;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        public override bool Equals(object obj)
        {
            var xmlData = obj as XmlData;

            if (xmlData == null)
            {
                return false;
            }

            return this.ToString().Equals(xmlData.ToString());
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override int GetHashCode()
        {
            return this.ToString().GetHashCode();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public object Clone()
        {
            return new XmlData(this.ToString());
        }

        /// <summary>
        /// Unsubscribes this instance from the changed event.
        /// </summary>
        private void Unsubscribe()
        {
            if (this.XmlDoc != null)
            {
                this.XmlDoc.Changed -= this.OnDocumentChanged;
            }
        }

        /// <summary>
        /// Subscribes this instance to the changed event.
        /// </summary>
        private void Subscribe()
        {
            this.XmlDoc.Changed += this.OnDocumentChanged;
        }

        /// <summary>
        /// Called when [document changed].
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The <see cref="System.Xml.Linq.XObjectChangeEventArgs"/> instance containing the event data.</param>
        private void OnDocumentChanged(object sender, XObjectChangeEventArgs e)
        {
            this.StringData = null;
        }
    }
}