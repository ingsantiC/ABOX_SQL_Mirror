namespace Adapting.Common.Test
{
    using Adapting.Common;    
    using NUnit.Framework;

    [TestFixture]
    public class QueryStringParserFixture
    {
        private QueryStringParser parser;

        [SetUp]
        public void Setup()
        {
            parser = new QueryStringParser();
        }

        [Test]
        public void TestQueryStringParser()
        {
            string uno = "Lote 2";
            string dos = "Lote A.23";
            string tres = "\"Lote A.23\"";
            string cuatro = "\"Lote 2\"";
            string cinco = "Lote 2 grande";

            var resultUno = parser.Parse(uno);
            var resultDos = parser.Parse(dos);
            var resultTres = parser.Parse(tres);
            var resultCuatro = parser.Parse(cuatro);
            var resultCinco = parser.Parse(cinco);

            Assert.That(resultUno.Count == 1);
            Assert.That(resultUno[0], Is.EqualTo("Lote"));

            Assert.That(resultDos.Count == 2);
            Assert.That(resultDos[0], Is.EqualTo("Lote"));
            Assert.That(resultDos[1], Is.EqualTo("A.23"));

            Assert.That(resultTres.Count == 1);
            Assert.That(resultTres[0], Is.EqualTo("Lote A.23"));

            Assert.That(resultCuatro.Count == 1);
            Assert.That(resultCuatro[0], Is.EqualTo("Lote 2"));

            Assert.That(resultCinco.Count == 2);
            Assert.That(resultCinco[0], Is.EqualTo("Lote"));
            Assert.That(resultCinco[1], Is.EqualTo("grande"));
        }

        [Test]
        public void TestSingleSearchParse()
        {
           var text = "10pt \"Times Roman\" Helvetica Arial sans-serif";

            var splitText = parser.SingleSearchParse(text);

            Assert.AreEqual(splitText[1],"10pt");
            Assert.AreEqual(splitText[3], "\"Times Roman\"");

        }

    }
}
