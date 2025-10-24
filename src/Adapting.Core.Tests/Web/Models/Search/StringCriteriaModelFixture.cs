namespace Adapting.Core.Tests.Web.Models.Search
{
    using Common.Lucene;
    using Core.Web.Models.Search;
    using Core.Web.Search;
    using Lucene.Net.Search;
    using NUnit.Framework;

    [TestFixture]
    public class StringCriteriaModelFixture
    {
        private StringCriteriaModel model;

        [SetUp]
        public void Setup()
        {
            model = new StringCriteriaModel("name");
        }

        [Test]
        public void GetQueryFixture()
        {
            model.SearchString = "Diego Hernandez";
            model.SelectedOperator = OperatorSearchType.Contains;
            var result = model.Query;

            Assert.IsInstanceOf(typeof(BooleanQuery), result);
            Assert.AreEqual(((BooleanQuery)result).Clauses().Count, 2);
            Assert.AreEqual("name:*diego* name:*hernandez*", result.ToString());
        }
        [Test]
        public void Query_OperatorNotEq_ReturnsBoolean()
        {
            model.SearchString = "Diego Hernandez";
            model.SelectedOperator = OperatorSearchType.NotEqual;
            var result = model.Query;

            Assert.IsInstanceOf(typeof(PhraseQuery), result);
            Assert.AreEqual("name:\"diego hernandez\"",result.ToString());
        }
        [Test]
        public void Query_OperatorEq_ReturnsTerm()
        {
            model.SearchString = "Diego Hernandez";
            model.SelectedOperator = OperatorSearchType.Equal;
            var result = model.Query;

            Assert.IsInstanceOf(typeof(PhraseQuery), result);
            Assert.AreEqual("name:\"diego hernandez\"", result.ToString());
        }
        [Test]
        public void GetQueryWithoutSearhString()
        {
            var result = model.Query;

            Assert.AreSame(null, result);
        }
    }
}
