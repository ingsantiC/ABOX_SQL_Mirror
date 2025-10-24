namespace Adapting.Common.Util
{
    using System.Collections;
    using System.Collections.Generic;
    using System.Diagnostics.CodeAnalysis;
    using System.Linq;
    using System.Reflection;
    using System.Security.Cryptography;
    using System.Security.Cryptography.X509Certificates;
    using System.Security.Cryptography.Xml;
    using System.Xml;
    using Org.BouncyCastle.X509.Store;

    /// <summary>
    /// Utilidades de criptografía
    /// http://msdn.microsoft.com/en-us/library/ms229745.aspx
    /// </summary>
    public static class CryptoUtils
    {
        /// <summary>
        /// Firma un fichero XML usando DSIG RSA.
        /// </summary>
        /// <param name="pathCertificate">Ruta del certificado .pfx</param>
        /// <param name="privateKey">Clave privada del certificado</param>
        /// <param name="reader">Lector de XML de entrada.</param>
        /// <param name="writer">Escritor de XML de salida</param>
        public static void SignXmlFile(string pathCertificate, string privateKey, XmlReader reader, XmlWriter writer)
        {
            X509Certificate2 cert = new X509Certificate2(pathCertificate, privateKey, X509KeyStorageFlags.MachineKeySet);
            KeyInfo keyInfo = new KeyInfo();
            KeyInfoX509Data data = new KeyInfoX509Data(cert);
            keyInfo.AddClause(data);

            if (cert.HasPrivateKey)
            {
                SignXml(cert.PrivateKey, keyInfo, reader, writer);
            }
            else
            {
                SignXml(reader, writer);
            }
        }

        /// <summary>
        /// Firma un fichero XML usando DSIG RSA.
        /// </summary>
        /// <param name="keySerial">Número de serie de la clave en el depósito de claves del sistema.</param>
        /// <param name="reader">Lector de XML de entrada.</param>
        /// <param name="writer">Escritor de XML de salida</param>
        public static void SignXml(string keySerial, XmlReader reader, XmlWriter writer)
        {
            X509Store store = new X509Store(StoreName.My);
            store.Open(OpenFlags.ReadOnly);
            var certs = store.Certificates.Find(X509FindType.FindBySerialNumber, keySerial, false);

            if (certs.Count == 0)
            {
                throw new X509StoreException("No se ha encontrado el certificado en el contenedor X509.");
            }

            var cert = certs[0];
            // Creamos el KeyInfo para incrustar en la firma (si no no se puede validar)
            KeyInfo keyInfo = new KeyInfo();
            KeyInfoX509Data data = new KeyInfoX509Data(cert);
            keyInfo.AddClause(data);
            SignXml(cert.PrivateKey, keyInfo, reader, writer);
        }

        /// <summary>
        /// Firma un fichero XML usando DSIG RSA.
        /// </summary>
        /// <param name="reader">Lector de XML de entrada.</param>
        /// <param name="writer">Escritor de XML de salida</param>
        public static void SignXml(XmlReader reader, XmlWriter writer)
        {
            var rsaKey = new RSACryptoServiceProvider(2048);
            SignXml(rsaKey, reader, writer);
        }

        /// <summary>
        /// Verifica la firma XML de un fichero.
        /// </summary>
        /// <param name="reader">Lector XML del fichero.</param>
        /// <returns>Devuelve true si se valida la firma.</returns>
        public static bool VerifyXml(XmlReader reader)
        {
            XmlDocument doc = new XmlDocument();
            doc.XmlResolver = null;
            doc.PreserveWhitespace = true;
            doc.Load(reader);
            SignedXml signed = new SignedXml(doc);
            XmlNodeList nodeList = doc.GetElementsByTagName("Signature");

            if (nodeList.Count == 0)
            {
                return false;
            }

            signed.LoadXml((XmlElement)nodeList[0]);
            var result = signed.CheckSignature();
            return result;
        }

        /// <summary>
        /// Obtiene una lista de claves del almacén de certificados.
        /// </summary>
        /// <param name="validOnly">Si es true sólo devolverá claves válidas en el tiempo.</param>
        /// <returns>Un diccionario con la clave y el valor de la misma.</returns>
        public static IDictionary<string, string> GetAvailableKeys(bool validOnly)
        {
            X509Store store = new X509Store(StoreName.My);
            store.Open(OpenFlags.ReadOnly);
            var certs = store.Certificates.Find(X509FindType.FindByKeyUsage, X509KeyUsageFlags.DigitalSignature, validOnly);
            var dict = (from X509Certificate2 cert in certs select new { Key = cert.SerialNumber, Value = cert.GetNameInfo(X509NameType.SimpleName, false) }).ToDictionary(x => x.Key, x => x.Value);
            return dict;
        }

        /// <summary>
        /// Obtiene un certificado <see cref="X509Certificate2" /> a partir del número de serie.
        /// </summary>
        /// <param name="serialNumber">Número de serie del certificado.</param>
        /// <returns>El certificado buscado.</returns>
        public static X509Certificate2 GetCertificateBySerialNumber(string serialNumber)
        {
            return GetCertificateBySerialNumber(serialNumber, false);
        }

        /// <summary>
        /// Obtiene un certificado <see cref="X509Certificate2" /> a partir del número de serie.
        /// </summary>
        /// <param name="serialNumber">Número de serie del certificado.</param>
        /// <param name="validOnly">Si es true, solamente devolverá el certificado si es válido.</param>
        /// <returns>El certificado buscado.</returns>
        public static X509Certificate2 GetCertificateBySerialNumber(string serialNumber, bool validOnly)
        {
            X509Store store = new X509Store(StoreName.My);
            store.Open(OpenFlags.ReadOnly);
            var allCerts = store.Certificates.Find(X509FindType.FindByKeyUsage, X509KeyUsageFlags.DigitalSignature, validOnly);
            var certs = (from X509Certificate2 cert in allCerts where cert.SerialNumber == serialNumber select cert).ToList();
            return certs.FirstOrDefault();
        }

        /// <summary>
        /// Inicializa la colección de OIDs criptográficas
        /// Ver: http://www.pcreview.co.uk/forums/thread-3428177.php
        /// </summary>
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Oids")]
        public static void InitializeCryptoOids()
        {
            var cryptoConfigType = typeof(CryptoConfig);
            const BindingFlags flags = BindingFlags.Static | BindingFlags.NonPublic;
            // First retrieve the value of the property CryptoConfig.DefaultOidHT. This will initialize
            // the Hashtable defaultOidHT (the static field)
            PropertyInfo propertyInfo = cryptoConfigType.GetProperty("DefaultOidHT", flags);
            propertyInfo.GetValue(null, null);
            // Second, retrieve the value of the field defaultOidHT (the Hashtable)
            FieldInfo fieldInfo = cryptoConfigType.GetField("defaultOidHT", flags);
            Hashtable defaultOidHT = fieldInfo.GetValue(null) as Hashtable;

            if (defaultOidHT != null)
            {
                Hashtable copy = new Hashtable(defaultOidHT);
                foreach (DictionaryEntry entry in copy)
                {
                    if (!defaultOidHT.ContainsKey(entry.Value))
                    {
                        defaultOidHT.Add(entry.Value, entry.Value);
                    }
                }
            }
        }

        private static void SignXml(AsymmetricAlgorithm algorithm, KeyInfo keyInfo, XmlReader reader, XmlWriter writer)
        {
            XmlDocument doc = new XmlDocument();
            doc.XmlResolver = null;
            doc.PreserveWhitespace = true;
            doc.Load(reader);
            SignedXml signed = new SignedXml(doc);
            signed.SigningKey = algorithm;
            Reference reference = new Reference("");
            XmlDsigEnvelopedSignatureTransform envelope = new XmlDsigEnvelopedSignatureTransform();
            reference.AddTransform(envelope);
            signed.AddReference(reference);

            if (keyInfo != null)
            {
                signed.KeyInfo = keyInfo;
            }

            signed.ComputeSignature();
            XmlElement signature = signed.GetXml();
            doc.DocumentElement.AppendChild(doc.ImportNode(signature, true));
            doc.Save(writer);
            writer.Close();
        }

        private static void SignXml(AsymmetricAlgorithm algorithm, XmlReader reader, XmlWriter writer)
        {
            SignXml(algorithm, null, reader, writer);
        }
    }
}
