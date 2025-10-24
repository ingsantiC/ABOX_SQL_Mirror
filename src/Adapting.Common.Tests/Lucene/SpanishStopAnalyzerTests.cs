namespace Adapting.Common.Tests.Lucene
{
    using System.IO;
    using Common.Lucene;
    using NUnit.Framework;

    [TestFixture]
    public class SpanishStopAnalyzerTests
    {
        [Test]
        public void TokenStream_WithSpanishString_RemovesCommonWords()
        {
            var analyzer = new SpanishStopAnalyzer();

            var s = "La casa es de Juan y el perro de José";

            var tokens = analyzer.TokenStream("test", new StringReader(s));

            Assert.That(tokens.Next().TermText(), Is.EqualTo("casa"));
            Assert.That(tokens.Next().TermText(), Is.EqualTo("juan"));
            Assert.That(tokens.Next().TermText(), Is.EqualTo("perro"));
            Assert.That(tokens.Next().TermText(), Is.EqualTo("jose"));
        }

        [Test]
        public void TokenStream_WithNumbersString_NotRemovesNumbers()
        {
            var analyzer = new SpanishStopAnalyzer();

            var s = "Código EG-100 del 05 de abril";

            var tokens = analyzer.TokenStream("test", new StringReader(s));

            Assert.That(tokens.Next().TermText(), Is.EqualTo("codigo"));
            Assert.That(tokens.Next().TermText(), Is.EqualTo("eg-100"));
            Assert.That(tokens.Next().TermText(), Is.EqualTo("05"));
            Assert.That(tokens.Next().TermText(), Is.EqualTo("abril")); 
        }
    }
}   
    