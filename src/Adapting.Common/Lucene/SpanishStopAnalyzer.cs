namespace Adapting.Common.Lucene
{
    using System.Collections;
    using System.IO;
    using global::Lucene.Net.Analysis;
    using global::Lucene.Net.Analysis.Standard;

    /// <summary>
    /// Analizador de palabras para el idioma Español de Lucene
    /// </summary>
    public class SpanishStopAnalyzer : Analyzer
    {
        private static readonly string[] SpanishStopWords
            = new[]
                  {
                      "a", "al", "con", "de", "del", "el", "es", "la", "las", "lo", "los", "y"
                  };
                  

        private Hashtable stopWords;

        /// <summary>
        /// Initializes a new instance of the <see cref="SpanishStopAnalyzer"/> class.
        /// </summary>
        public SpanishStopAnalyzer()
        {
            this.stopWords = StopFilter.MakeStopSet(SpanishStopWords);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SpanishStopAnalyzer"/> class.
        /// </summary>
        /// <param name="stopWords">The stop words.</param>
        public SpanishStopAnalyzer(Hashtable stopWords)
        {
            this.stopWords = stopWords;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SpanishStopAnalyzer"/> class.
        /// </summary>
        /// <param name="stopWords">The stop words.</param>
        public SpanishStopAnalyzer(string[] stopWords)
        {
            this.stopWords = StopFilter.MakeStopSet(stopWords);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SpanishStopAnalyzer"/> class.
        /// </summary>
        /// <param name="stopWordsFile">The stop words file.</param>
        public SpanishStopAnalyzer(FileInfo stopWordsFile)
        {
            this.stopWords = WordlistLoader.GetWordSet(stopWordsFile);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SpanishStopAnalyzer"/> class.
        /// </summary>
        /// <param name="stopWords">The stop words reader.</param>
        public SpanishStopAnalyzer(TextReader stopWords)
        {
            this.stopWords = WordlistLoader.GetWordSet(stopWords);
        }

        /// <summary>
        /// Creates a TokenStream which tokenizes all the text in the provided
        /// Reader.  Default implementation forwards to tokenStream(Reader) for
        /// compatibility with older version.  Override to allow Analyzer to choose
        /// strategy based on document and/or field.  Must be able to handle null
        /// field name for backward compatibility.
        /// </summary>
        /// <param name="fieldName">Name of the field.</param>
        /// <param name="reader">Reader stream.</param>
        /// <returns>A new token stream.</returns>
        public override TokenStream TokenStream(string fieldName, TextReader reader)
        {
            string texto = reader.ReadToEnd();
            TokenStream tokenizer;
            if (texto.Contains("?") || texto.Contains("*"))
            {
                tokenizer = new KeywordTokenizer(new StringReader(texto));
            }
            else
            {
                tokenizer = new StandardTokenizer(new StringReader(texto), true);
            }

            TokenStream stream = new StandardFilter(tokenizer);
            
            return new ISOLatin1AccentFilter(new StopFilter(new LowerCaseFilter(stream), this.stopWords));
        }
    }
}