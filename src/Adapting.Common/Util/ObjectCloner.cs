namespace Adapting.Common.Util
{
    using System;
    using System.IO;
    using System.Runtime.Serialization.Formatters.Binary;

    /// <summary>
    /// Clona objetos serializables.
    /// Sacado de http://www.codeproject.com/KB/tips/SerializedObjectCloner.aspx
    /// </summary>
    public static class ObjectCloner
    {
        /// <summary>
        /// Clona un objeto dado (debe ser Serializable).
        /// </summary>
        /// <typeparam name="T">Tipo del objeto a serializar.</typeparam>
        /// <param name="original">Objeto a clonar.</param>
        /// <returns>Objeto clonado.</returns>
        /// <exception cref="ArgumentException">Si el objeto no es serializable</exception>
        public static T Clone<T>(T original)
        {
            if (!typeof(T).IsSerializable)
            {
                throw new ArgumentException("El objeto no es serializable.", nameof(original));
            }

            if (ReferenceEquals(original, null))
            {
                return default(T);
            }

            var formatter = new BinaryFormatter();
            
            using (var stream = new MemoryStream())
            {
                formatter.Serialize(stream, original);
                stream.Seek(0, SeekOrigin.Begin);
                return (T) formatter.Deserialize(stream);
            }
        }
    }
}
