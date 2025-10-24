// <copyright file="CultureString.cs" company="Adapting, S.L.">
// Copyright (c) Adapting, S.L. All Rights Reserved.
// </copyright>
// <author>Marc Climent</author>
// <email>m.climent@adapting.com</email>
// <date>2008-11-03</date>
// <summary>Culture String</summary>

namespace Adapting.Common.Culture
{
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.Diagnostics.CodeAnalysis;
    using System.Diagnostics.Contracts;
    using System.Linq;
    using System.Runtime.Serialization;
    using System.Threading;
    using System.Xml.Linq;
    using Util;

    /// <summary>
    /// Holds a collection of strings and languages and serializes itself as XML to allow
    /// transparent database persistence.
    /// </summary>
    [Serializable]
    [DataContract(Name = "CultureString", Namespace = "Adapting.Common.Culture")]
    [SuppressMessage("Microsoft.Naming", "CA1710:IdentifiersShouldHaveCorrectSuffix", Justification = "La intención es que se maneje como un string de forma transparente.")]
    [SuppressMessage("Microsoft.Design", "CA1036:OverrideMethodsOnComparableTypes")]
    public class CultureString : IEnumerable<KeyValuePair<string, string>>, ICloneable, IComparable
    {
        private string xmlValue;

        private bool isDirty = true; // Indica si de ha modificado algún valor desde que se construyó el xmlValue
        private bool isReady = false; // Indica si se ha construido la esturctura interna desde el xmlValue

        /// <summary>
        /// Mantiene una colección de los pares idioma-traducción
        /// </summary>
        private IDictionary<string, string> translations;

        private string defaultLanguage;

        /// <summary>
        /// Initializes a new instance of the <see cref="CultureString"/> class.
        /// </summary>
        /// <param name="value">The XML string containing the serialized data.</param>
        public CultureString(string value)
        {
            this.xmlValue = value;
            this.isDirty = false;
            this.isReady = false;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CultureString"/> class.
        /// </summary>
        /// <param name="lang">Two letter ISO language code.</param>
        /// <param name="value">Text for the selected language.</param>
        public CultureString(string lang, string value)
        {
            Contract.Requires(lang.Length == 5 || lang.Length == 2);

            Contract.Ensures(this.translations.Count == 1);
            Contract.Ensures(this.translations.ContainsKey(this.DefaultLanguage));

            this.translations = new Dictionary<string, string>
                                    {
                                        { lang, value }
                                    };

            this.defaultLanguage = lang;

            this.isDirty = true;
            this.isReady = true;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CultureString"/> class.
        /// </summary>
        /// <param name="dictionary">Dictionary with the translations.</param>
        /// <param name="defaultLanguage">Default language. Must be in the dictionary.</param>
        public CultureString(IDictionary<string, string> dictionary, string defaultLanguage)
        {
            Contract.Requires(dictionary != null);
            Contract.Requires(!string.IsNullOrEmpty(defaultLanguage));

            Contract.Ensures(this.translations != null);
            Contract.Ensures(!string.IsNullOrEmpty(this.defaultLanguage));
            
            if (dictionary.Any() && !dictionary.ContainsKey(defaultLanguage))
            {
                throw new ArgumentOutOfRangeException(defaultLanguage, "El idioma por defecto no está en la colección.");
            }

            this.translations = dictionary;
            this.defaultLanguage = defaultLanguage;

            this.isDirty = true;
            this.isReady = true;
        }

        /// <summary>
        /// Colección de traducciones indexadas por idioma
        /// </summary>
        [DataMember]
        public IDictionary<string, string> Translations
        {
            get
            {
                if (!isReady && !string.IsNullOrEmpty(xmlValue))
                {
                    UpdateFromXml(XDocument.Parse(xmlValue));
                }

                return translations;
            }
            private set
            {
                if (!isReady && !string.IsNullOrEmpty(xmlValue))
                {
                    UpdateFromXml(XDocument.Parse(xmlValue));
                }

                translations = value;
                this.isDirty = true;
            }
        }

        /// <summary>
        /// Gets or sets the default language.
        /// </summary>
        /// <value>Two letter ISO code of the default language.</value>
        [DataMember]
        public string DefaultLanguage
        {
            get
            {
                if (!isReady && !string.IsNullOrEmpty(xmlValue))
                {
                    UpdateFromXml(XDocument.Parse(xmlValue));
                }

                return defaultLanguage;
            }
            set
            {
                if (!isReady && !string.IsNullOrEmpty(xmlValue))
                {
                    UpdateFromXml(XDocument.Parse(xmlValue));
                }

                this.defaultLanguage = value;
                this.isDirty = true;
            }
        }

        /// <summary>
        /// Gets the XML string representation of the object.
        /// </summary>
        /// <value>The XML string.</value>
        public string XmlString
        {
            get
            {
                return this.GetXmlString();
            }

            internal set
            {
                this.UpdateFromXml(XDocument.Parse(value));
            }
        }

        /// <summary>
        /// Devuelve la representación del valor en el idioma actual.
        /// Útil cuando no se puede usar el método ToString() por algún motivo.
        /// </summary>
        public string SingleString
        {
            get
            {
                return this.ToString();
            }
        }

        /// <summary>
        /// Gets the declared languages.
        /// </summary>
        /// <value>The languages.</value>
        public IEnumerable<string> Languages
        {
            get
            {
                if (!isReady)
                {
                    UpdateFromXml(XDocument.Parse(xmlValue));
                }

                return this.translations.Keys;
            }
        }


        /// <summary>
        /// Gets the values for all the languages.
        /// </summary>
        /// <value>The values.</value>
        public IEnumerable<string> Values
        {
            get
            {
                if (!isReady)
                {
                    UpdateFromXml(XDocument.Parse(xmlValue));
                }

                return this.translations.Values;
            }
        }

        /// <summary>
        /// Adds or updates a value to the internal dictionary.
        /// </summary>
        /// <param name="lang">Two letter ISO language.</param>
        /// <param name="value">The string value.</param>
        public void AddValue(string lang, string value)
        {
            Contract.Requires(!string.IsNullOrEmpty(lang));
            Contract.Requires(value != null);
            Contract.Requires(lang.Length == 5 || lang.Length == 2);

            if (!isReady)
            {
                UpdateFromXml(XDocument.Parse(xmlValue));
            }

            if (this.translations.ContainsKey(lang))
            {
                this.translations[lang] = value;
            }
            else
            {
                this.translations.Add(lang, value);
            }

            this.isDirty = true;
        }

        /// <summary>
        /// Removes a value from the collection. Before removing the default language, it must
        /// be changed to other available language.
        /// </summary>
        /// <param name="lang">The language to remove.</param>
        public void RemoveValue(string lang)
        {
            Contract.Requires(!string.IsNullOrEmpty(lang));
            Contract.Requires(lang.Length == 5 || lang.Length == 2);
            Contract.Requires(lang != this.DefaultLanguage);

            if (!isReady)
            {
                UpdateFromXml(XDocument.Parse(xmlValue));
            }

            if (this.translations.ContainsKey(lang))
            {
                this.translations.Remove(lang);
            }

            this.isDirty = true;
        }

        /// <summary>
        /// Determines whether [contains] [the specified search string].
        /// </summary>
        /// <param name="value">The string to search.</param>
        /// <returns>
        /// <c>true</c> if [contains] [the specified search string]; otherwise, <c>false</c>.
        /// </returns>
        public bool Contains(string value)
        {
            return this.ToString().Contains(value);
        }

        /// <summary>
        /// Returns a <see cref="T:System.String"/> that represents the current <see cref="T:System.Object"/>.
        /// </summary>
        /// <returns>
        /// A <see cref="T:System.String"/> that represents the current <see cref="T:System.Object"/>.
        /// </returns>
        public new string ToString()
        {
            if (!isReady && !String.IsNullOrEmpty(xmlValue))
            {
                UpdateFromXml(XDocument.Parse(xmlValue));
            }

            // Si en el idioma actual no hay valor, obtengo el del idioma por defecto
            var value = this.GetValue(Thread.CurrentThread.CurrentUICulture.Name);

            if (string.IsNullOrEmpty(value))
            {
                return this.GetValue(this.DefaultLanguage);
            }

            return value;
        }

        /// <summary>
        /// Returns a <see cref="T:System.String"/> with the translation of the indicated language.
        /// </summary>
        /// <param name="lang">The language to get the translation.</param>
        /// <returns>The string with the selected translation.</returns>
        [SuppressMessage("Microsoft.Globalization", "CA1308:NormalizeStringsToUppercase")]
        public string ToString(string lang)
        {
            if (!isReady)
            {
                UpdateFromXml(XDocument.Parse(xmlValue));
            }

            if (!this.translations.Keys.Contains(lang) || string.IsNullOrEmpty(this.GetValue(lang)))
            {
                return this.GetValue(this.DefaultLanguage);
            }

            return this.GetValue(lang);
        }

        /// <summary>
        /// Comprueba si el <see cref="CultureString" /> es vacío para el idioma actual.
        /// </summary>
        /// <returns>Devuelve true si está vacío.</returns>
        public bool IsEmpty()
        {
            return string.IsNullOrEmpty(this.ToString());
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        public override bool Equals(object obj)
        {
            var cs = obj as CultureString;

            if (cs == null)
            {
                return false;
            }

            return this.ToXmlString().Equals(cs.ToXmlString());
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override int GetHashCode()
        {
            return this.ToXmlString().GetHashCode();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        [SuppressMessage("Microsoft.Naming", "CA1720:IdentifiersShouldNotContainTypeNames", MessageId = "obj")]
        public int CompareTo(object obj)
        {
            var other = obj as CultureString;

            if (other != null)
            {
                return string.Compare(this.ToString(), other.ToString(), StringComparison.CurrentCulture);
            }

            return -1;
        }

        /// <summary>
        /// Returns the XML string representation of the object.
        /// </summary>
        /// <returns>The XML string representation of the object.</returns>
        public string ToXmlString()
        {
            return this.XmlString;
        }

        #region Miembros de IEnumerator

        /// <summary>
        /// Returns an enumerator that iterates through a collection.
        /// </summary>
        /// <returns>
        /// An <see cref="T:System.Collections.IEnumerator"/> object that can be used to iterate through the collection.
        /// </returns>
        IEnumerator IEnumerable.GetEnumerator()
        {
            return this.GetEnumerator();
        }

        /// <summary>
        /// Returns an enumerator that iterates through the collection.
        /// </summary>
        /// <returns>
        /// A <see cref="T:System.Collections.Generic.IEnumerator`1"/> that can be used to iterate through the collection.
        /// </returns>
        public IEnumerator<KeyValuePair<string, string>> GetEnumerator()
        {
            if (!isReady)
            {
                UpdateFromXml(XDocument.Parse(xmlValue));
            }

            return this.translations.GetEnumerator();
        }

        #endregion

        #region Miembros de ICloneable

        /// <summary>
        /// Creates a new object that is a copy of the current instance.
        /// </summary>
        /// <returns>
        /// A new object that is a copy of this instance.
        /// </returns>
        public object Clone()
        {
            return new CultureString(this.ToXmlString());
        }

        #endregion

        /// <summary>
        /// Gets the translation for the default language.
        /// </summary>
        /// <returns>The translation.</returns>
        private string GetDefaultValue()
        {
            if (!isReady)
            {
                UpdateFromXml(XDocument.Parse(xmlValue));
            }

            if (this.translations.ContainsKey(this.DefaultLanguage))
            {
                return this.translations[this.DefaultLanguage];
            }
            return string.Empty;
        }

        /// <summary>
        /// Gets the value for the selected tranlsation.
        /// </summary>
        /// <param name="lang">The language.</param>
        /// <returns>The translation.</returns>
        private string GetValue(string lang)
        {
            if (!isReady && !String.IsNullOrEmpty(xmlValue))
            {
                UpdateFromXml(XDocument.Parse(xmlValue));
            }

            if (this.translations.ContainsKey(lang))
            {
                var value = this.translations[lang];

                return value;
            }

            return string.Empty;
        }

        /// <summary>
        /// Updates the internal collection with a XML document.
        /// </summary>
        /// <param name="xml">The XML document.</param>
        private void UpdateFromXml(XContainer xml)
        {

            var languages = (from value
                                 in xml.Descendants(XName.Get("value"))
                             select value.Attribute(XName.Get("lang")).Value).ToList();

            var values = (from value
                              in xml.Descendants(XName.Get("value"))
                          select value.Value).ToList();

            this.translations = new Dictionary<string, string>();

            for (int i = 0; i < languages.Count; i++)
            {
                this.translations.Add(languages[i], values[i]);
            }

            this.defaultLanguage = xml.Element(XName.Get("string")).Attribute(XName.Get("default")).Value;

            this.isReady = true;
        }

        /// <summary>
        /// Gets the XML string representation of the collection.
        /// </summary>
        /// <returns>A XML string with the whole collection.</returns>
        private string GetXmlString()
        {
            if (isDirty || string.IsNullOrEmpty(xmlValue))
            {
                var xml = new XElement("string", new XAttribute("default", this.defaultLanguage));

                foreach (var pair in this.translations)
                {
                    // Si cumple esto se ignora y así no entran valores espúreos en la base de datos
                    if (pair.Value == null || string.IsNullOrEmpty(pair.Value.HtmlSimpleDecode().StripHtml("")))
                    {
                        continue;
                    }

                    xml.Add(new XElement("value", new XAttribute("lang", pair.Key), pair.Value));
                }

                xmlValue = xml.ToString(SaveOptions.DisableFormatting);
            }

            this.isDirty = false;

            return xmlValue;
        }

        #region Miembros de IComparable

        [SuppressMessage("Microsoft.Naming", "CA1720:IdentifiersShouldNotContainTypeNames", MessageId = "obj")]
        int IComparable.CompareTo(object obj)
        {
            var other = obj as CultureString;

            if (other == null)
            {
                return 1;
            }

            return string.Compare(this.SingleString, other.SingleString, StringComparison.Ordinal);
        }

        #endregion
    }
}