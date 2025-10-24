namespace Adapting.Common.Serializers
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Text;
    using System.Xml;
    using System.Runtime.Serialization;


    //FIXME: Este Serializador no funciona despues de la implementación del Provider de Serializadores. No se borra, aun.
    /// <summary>
    /// Serializador simple de entidades
    /// </summary>
    public class SimpleSerializer //: ISerializer
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="target"></param>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public string Serialize<T>(T target)
        {
            DataContractSerializer serializer = new DataContractSerializer(typeof(T), null, int.MaxValue, false, true, new HibernateDataContractSurrogate());
            StringBuilder sb = new StringBuilder();
            XmlWriterSettings settings = new XmlWriterSettings { Encoding = Encoding.UTF8, OmitXmlDeclaration = true };
            XmlWriter xmlWriterToString = XmlWriter.Create(sb, settings);
            serializer.WriteObject(xmlWriterToString, target);
            xmlWriterToString.Flush();
            return sb.ToString();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="filePath"></param>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public T Deserialize<T>(string filePath)
        {
            T deserializedObject;
            DataContractSerializer serializer = new DataContractSerializer(typeof(T));
            using (FileStream file = new FileStream(filePath, FileMode.OpenOrCreate))
            {
                deserializedObject = (T)serializer.ReadObject(file);
            }
            return deserializedObject;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="targets"></param>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public string Serialize<T>(IEnumerable<T> targets)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="targets"></param>
        /// <param name="excludedProperties"></param>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public string Serialize<T>(IEnumerable<T> targets, IList<string> excludedProperties)
        {
            Type type = typeof(T);
            StringBuilder xml = new StringBuilder();
            xml.AppendFormat("<{0}s>", type.Name);
            foreach (var t in targets)
            {
                var txml = Serialize(t);
                xml.Append(txml);
            }
            xml.AppendFormat("</{0}s>", type.Name);
            return xml.ToString();
        }
    }
}
