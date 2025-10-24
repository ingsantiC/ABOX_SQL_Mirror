namespace Adapting.Common.Lucene
{
    using System.Diagnostics.CodeAnalysis;
    using System.Globalization;
    using Culture;
    using global::Lucene.Net.Documents;
    using NHibernate.Search.Bridge;
    using Util;

    /// <summary>
    /// Bridge de Lucene para almacenar <see cref="CultureString" /> en el índice.
    /// </summary>
    public class CultureStringBridge : IFieldBridge
    {
        /// <summary>
        /// Establece el valor del objeto en la entidad.
        /// </summary>
        /// <param name="name">Nombre del campo</param>
        /// <param name="value">Valor del objeto a almacenar</param>
        /// <param name="document">Documento de Lucene</param>
        /// <param name="store">Modo de almacenamiento</param>
        /// <param name="index">Modo de indexación</param>
        /// <param name="boost">Boost del índice</param>
        [SuppressMessage("Microsoft.Globalization", "CA1308:NormalizeStringsToUppercase")]
        public void Set(string name, object value, Document document, Field.Store store, Field.Index index, float? boost)
        {
            const string nameTemplate = "{0}_{1}";
            CultureString cs = value as CultureString;
            if (cs == null) return;
            foreach (var s in cs)
            {
                // TODO :: Se indexa pero no se guarda en la entrada del índice, a mejorar
                Field field = new Field(string.Format(CultureInfo.InvariantCulture, nameTemplate, name, s.Key.ToLowerInvariant()), s.Value.StripHtml(), store, index);
                document.Add(field);
            }

            // Además, ponemos un campo simple con el valor por defecto
            Field defaultField = new Field(name, cs.ToString().StripHtml(), store, index);
            document.Add(defaultField);
        }
    }
}
