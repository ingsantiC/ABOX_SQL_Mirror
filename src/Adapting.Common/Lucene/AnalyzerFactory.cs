namespace Adapting.Common.Lucene
{
    using System.Collections.Generic;
    using System.Diagnostics.CodeAnalysis;
    using System.Globalization;
    using global::Lucene.Net.Analysis;
    using global::Lucene.Net.Analysis.Standard;

    /// <summary>
    /// Crea un analizer dependiendo del idioma de la aplicación
    /// </summary>
    public static class AnalyzerFactory
    {
        private static readonly IDictionary<string, Analyzer> RegisteredAnalyzers = new Dictionary<string, Analyzer>()
                                                                                        {
                                                                                            {
                                                                                                "es",
                                                                                                new SpanishStopAnalyzer()
                                                                                                }
                                                                                        };

        private static Analyzer analyzer;

        /// <summary>
        /// Resetea el analizador establecido
        /// </summary>
        public static void ResetAnalyzer()
        {
            analyzer = null;
        }

        /// <summary>
        /// Establece el analyzer a utilizar a partir de un <see cref="CultureInfo" />.
        /// </summary>
        /// <param name="culture">Culture a utilizar.</param>
        [SuppressMessage("Microsoft.Globalization", "CA1308:NormalizeStringsToUppercase")]
        public static void SetAnalyzer(CultureInfo culture)
        {
            if (RegisteredAnalyzers.ContainsKey(culture.Name.ToLowerInvariant()))
            {
                analyzer = RegisteredAnalyzers[culture.Name.ToLowerInvariant()];
            }
            else
            {
                if (RegisteredAnalyzers.ContainsKey(culture.TwoLetterISOLanguageName.ToLowerInvariant()))
                {
                    analyzer = RegisteredAnalyzers[culture.TwoLetterISOLanguageName.ToLowerInvariant()];
                }
            }
        }

        /// <summary>
        /// Obtiene el <see cref="Analyzer" /> actual o por defecto el <see cref="StandardAnalyzer" />.
        /// </summary>
        /// <returns>El <see cref="Analyzer" /> actual.</returns>
        [SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        public static Analyzer GetCurrentAnalyzer()
        {
            if(analyzer == null)
            {
                SetAnalyzer(new CultureInfo("es"));
            }
            return analyzer ?? new StandardAnalyzer();
        }
    }
}
