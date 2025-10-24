namespace Adapting.Core.Tests.Web.Models.Search
{
    using System.Threading;
    using Common.Lucene;
    using Common.Util;
    using Core.Web.Models.Search;
    using Core.Web.Search;
    using Lucene.Net.Index;
    using Lucene.Net.QueryParsers;
    using Lucene.Net.Search;
    using NUnit.Framework;
    using System.Linq;

    [TestFixture]
    public class CultureStringCriteriaModelFixture
    {
        private CultureStringCriteriaModel model;

        [SetUp]
        public void Setup()
        {
            model = new CultureStringCriteriaModel("name");
        }

        [Test]
        public void GetQueryFixture()
        {
            model.SearchString = "Expresión Expresión";
            model.SelectedOperator = OperatorSearchType.Contains;


            var clause1Expected = "name:*expresion*";
            var clause2Expected = string.Format("name_{0}:*{1}*", Thread.CurrentThread.CurrentCulture.Name.ToLower(),
                                                "expresion");

            var result = model.Query;

            Assert.IsInstanceOf(typeof(BooleanQuery), result);
            Assert.AreEqual(((BooleanQuery)result).Clauses().Count, 4);
            var clause1 = ((BooleanQuery)result).Clauses()[0];
            var clause2 = ((BooleanQuery)result).Clauses()[1];
            Assert.AreEqual(clause1Expected, clause1.ToString());
            Assert.AreEqual(clause2Expected, clause2.ToString());
        }

        [Test]
        public void Query_OperatorEq_ReturnsBoolean()
        {

            model.SearchString = "Expresión Expresión";
            model.SelectedOperator = OperatorSearchType.Equal;

            var clause1Expected = string.Format("name:\"{0}\"", "expresion expresion");

            var clause2Expected = string.Format("name_{0}:\"{1}\"", Thread.CurrentThread.CurrentCulture.Name.ToLower(),
                                                "expresion expresion");

            var result = model.Query;

            Assert.IsInstanceOf(typeof(BooleanQuery), result);
            Assert.AreEqual(((BooleanQuery)result).Clauses().Count, 2);
            var clause1 = ((BooleanQuery)result).Clauses()[0];
            var clause2 = ((BooleanQuery)result).Clauses()[1];
            Assert.AreEqual(clause1Expected, clause1.ToString());
            Assert.AreEqual(clause2Expected, clause2.ToString());
        }
        [Test]
        public void Query_OperatorNotEq_ReturnsBoolean()
        {
            model.SearchString = "Expresión Expresión";
            model.SelectedOperator = OperatorSearchType.NotEqual;


            var clause1Expected = string.Format("name:\"{0}\"", "expresion expresion");

            var clause2Expected = string.Format("name_{0}:\"{1}\"", Thread.CurrentThread.CurrentCulture.Name.ToLower(),
                                                "expresion expresion");

            var result = model.Query;

            Assert.IsInstanceOf(typeof(BooleanQuery), result);
            Assert.AreEqual(((BooleanQuery)result).Clauses().Count, 2);
            var clause1 = ((BooleanQuery)result).Clauses()[0];
            var clause2 = ((BooleanQuery)result).Clauses()[1];
            Assert.AreEqual(clause1Expected, clause1.ToString());
            Assert.AreEqual(clause2Expected, clause2.ToString());
        }



        [Test]
        public void GetQueryWithoutParameters()
        {
            var result = model.Query;

            Assert.IsNull(result);
        }
    }
}
