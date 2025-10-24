namespace Adapting.Core.Tests.Web.Assets
{
    using System.IO;
    using Core.Web.Assets;
    using NUnit.Framework;

    [TestFixture]
    public class AssetRepositoryTests
    {
        [Test]
        public void StoreContents()
        {
            var repos = new AssetRepository();

            File.WriteAllText("file1.js", "1234567890");
            File.WriteAllText("file2.js", "1234567890");

            var f1 = Path.GetFullPath("file1.js");
            var f2 = Path.GetFullPath("file2.js");

            var id1 = repos.Store(new Asset("text/javascript", new[] {f1, f2}));
            var id2 = repos.Store(new Asset("text/javascript", new[] {f2, f1}));
            
            Assert.That(id1, Is.Not.EqualTo(id2));
        }
    }
}
