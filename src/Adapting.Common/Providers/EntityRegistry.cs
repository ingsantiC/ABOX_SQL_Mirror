namespace Adapting.Common.Providers
{
    using System;
    using System.Collections.Generic;
    using System.Diagnostics.CodeAnalysis;
    using System.Linq;

    /// <summary>
    /// Registro de tipos conocidos, para poder obtener el tipo de un elemento por nombre.
    /// </summary>
    public static class EntityRegistry
    {
        private readonly static IDictionary<string,IDictionary<string, KeyValuePair<string, Type>>> RegistryDictionaries = new Dictionary<string, IDictionary<string, KeyValuePair<string, Type>>>();

        /// <summary>
        /// Por defecto, si no se introduce Key de diccionario, el método actúa en el diccionario de KnowTypes
        /// </summary>
        /// <param name="key">La clave a añadir a la colección.</param>
        /// <param name="module">Módulo al que asociar el tipo.</param>
        /// <param name="type">El tipo asociado a la clave.</param>
        [SuppressMessage("Microsoft.Globalization", "CA1308:NormalizeStringsToUppercase")]
        public static void AddType(string key, string module, Type type)
        {
            AddType(KnowTypes.KnownTypes, key, module, type);
        }

        /// <summary>
        /// Añade un tipo conocido a la colección
        /// </summary>
        /// <param name="dictionaryKey">La clave del diccionario donde se van a registrar la colección</param>
        /// <param name="key">La clave a añadir a la colección.</param>
        /// <param name="module">Módulo al que asociar el tipo.</param>
        /// <param name="type">El tipo asociado a la clave.</param>
        [SuppressMessage("Microsoft.Globalization", "CA1308:NormalizeStringsToUppercase")]
        public static void AddType(KnowTypes dictionaryKey, string key, string module, Type type)
        {
            if (!RegistryDictionaries[dictionaryKey.ToString().ToLowerInvariant()].ContainsKey(key.ToLowerInvariant()))
            {
                RegistryDictionaries[dictionaryKey.ToString().ToLowerInvariant()].Add(key.ToLowerInvariant(), new KeyValuePair<string, Type>(module.ToLowerInvariant(), type));
            }
        }

        /// <summary>
        /// Añade un diccionario a los diccionarios registrados
        /// </summary>
        /// <param name="key"></param>
        [SuppressMessage("Microsoft.Globalization", "CA1308:NormalizeStringsToUppercase")]
        public static void AddDictionary(string key)
        {
            if (!RegistryDictionaries.ContainsKey(key.ToLowerInvariant()))
            {
                RegistryDictionaries.Add(key.ToLowerInvariant(), new Dictionary<string, KeyValuePair<string, Type>>());
            }
        }


        /// <summary>
        /// OPor defecto, si no se introduce Key de diccionario, el método actúa en el diccionario de KnowTypes
        /// </summary>
        /// <param name="key">La clave o identificador de la entidad.</param>
        /// <returns>El tipo asociado a la clave.</returns>
        /// <exception cref="ArgumentOutOfRangeException">Si no encuentra la entidad en el registro.</exception>
        [SuppressMessage("Microsoft.Globalization", "CA1308:NormalizeStringsToUppercase")]
        public static Type GetType(string key)
        {
            return GetType(KnowTypes.KnownTypes, key);
        }

        /// <summary>
        /// Obtiene un tipo a partir de una clave dada.
        /// </summary>
        /// <param name="dictionaryKey">La clave del diccionario donde se van a registrar la colección</param>
        /// <param name="key">La clave o identificador de la entidad.</param>
        /// <returns>El tipo asociado a la clave.</returns>
        /// <exception cref="ArgumentOutOfRangeException">Si no encuentra la entidad en el registro.</exception>
        [SuppressMessage("Microsoft.Globalization", "CA1308:NormalizeStringsToUppercase")]
        public static Type GetType(KnowTypes dictionaryKey, string key)
        {
            if (!RegistryDictionaries[dictionaryKey.ToString().ToLowerInvariant()].ContainsKey(key.ToLowerInvariant()))
            {
                throw new ArgumentOutOfRangeException(nameof(key), key, "Entidad desconocida.");
            }

            return RegistryDictionaries[dictionaryKey.ToString().ToLowerInvariant()][key.ToLowerInvariant()].Value;
        }

        /// <summary>
        /// Por defecto, si no se introduce Key de diccionario, el método actúa en el diccionario de KnowTypes
        /// </summary>
        /// <returns>Las claves de objetos conocidos.</returns>
        public static IEnumerable<string> GetKeys()
        {
            return GetKeys(KnowTypes.KnownTypes);
        }

        /// <summary>
        /// Obtiene todas las claves declaradas para tipos conocidos.
        /// </summary>
        /// <returns>Las claves de objetos conocidos.</returns>
        public static IEnumerable<string> GetKeys(KnowTypes dictionaryKey)
        {
            return RegistryDictionaries[dictionaryKey.ToString().ToLowerInvariant()].Keys;
        }

        /// <summary>
        /// Por defecto, si no se introduce Key de diccionario, el método actúa en el diccionario de KnowTypes
        /// </summary>
        /// <param name="moduleName">Nombre del módulo a obtener los tipos.</param>
        /// <returns>Las claves de objetos conocidos para el módulo.</returns>
        [SuppressMessage("Microsoft.Globalization", "CA1308:NormalizeStringsToUppercase")]
        public static IEnumerable<string> GetKeys(string moduleName)
        {
            return GetKeys(KnowTypes.KnownTypes, moduleName);
        }


        /// <summary>
        /// Obtiene todas las claves declaradas para tipos conocidos del modulo especificado.
        /// </summary>
        /// <param name="dictionaryKey">La clave del diccionario donde se van a registrar la colección</param>
        /// <param name="moduleName">Nombre del módulo a obtener los tipos.</param>
        /// <returns>Las claves de objetos conocidos para el módulo.</returns>
        [SuppressMessage("Microsoft.Globalization", "CA1308:NormalizeStringsToUppercase")]
        public static IEnumerable<string> GetKeys(KnowTypes dictionaryKey, string moduleName)
        {
            return (from t in RegistryDictionaries[dictionaryKey.ToString().ToLowerInvariant()] where t.Value.Key == moduleName.ToLowerInvariant() select t.Key);
        }


        /// <summary>
        /// Obtiene el nombre del módulo al que corresponde una entidad
        /// </summary>
        /// <param name="key">Clave de la entidad</param>
        /// <returns>Nombre del módulo</returns>
        /// <exception cref="ArgumentOutOfRangeException">Si no encuentra la entidad en el registro.</exception>
        [SuppressMessage("Microsoft.Globalization", "CA1308:NormalizeStringsToUppercase")]
        public static string GetModuleName(string key)
        {
            return GetModuleName(KnowTypes.KnownTypes, key);
        }

        /// <summary>
        /// Obtiene el nombre del módulo al que corresponde una entidad
        /// </summary>
        /// <param name="dictionaryKey">La clave del diccionario donde se van a registrar la colección</param>
        /// <param name="key">Clave de la entidad</param>
        /// <returns>Nombre del módulo</returns>
        /// <exception cref="ArgumentOutOfRangeException">Si no encuentra la entidad en el registro.</exception>
        [SuppressMessage("Microsoft.Globalization", "CA1308:NormalizeStringsToUppercase")]
        public static string GetModuleName(KnowTypes dictionaryKey, string key)
        {
            if (!RegistryDictionaries[dictionaryKey.ToString().ToLowerInvariant()].ContainsKey(key.ToLowerInvariant()))
            {
                throw new ArgumentOutOfRangeException(nameof(key), key, "Entidad desconocida.");
            }

            var value = RegistryDictionaries[dictionaryKey.ToString().ToLowerInvariant()][key.ToLowerInvariant()];

            return value.Key;
        }
    }


    /// <summary>
    /// Indica los tipos de diccionario que hay. Será la clave de RegistryDictionaries
    /// </summary>
    public enum KnowTypes
    {
        /// <summary>
        /// Entidades buscables
        /// </summary>
        KnownTypes,
        /// <summary>
        /// Entidades con workflow
        /// </summary>
        WorkflowTypes,
        /// <summary>
        /// Entidades exportables
        /// </summary>
        ExportableTypes,
        /// <summary>
        /// Entidades importables
        /// </summary>
        ImportableTypes,
        /// <summary>
        /// Entidades importables con ajax
        /// </summary>
        ImportableAjaxTypes,
        /// <summary>
        /// Entidades etiquetables
        /// </summary>
        LabeledTypes,
        /// <summary>
        /// Entidades con tipo (tipo documental, tipo de expediente, etc.)
        /// </summary>
        EntityTypesType,

        /// <summary>
        /// Entidades a las que se les hace auditoria
        /// </summary>
        AuditableTypes
    }
}
