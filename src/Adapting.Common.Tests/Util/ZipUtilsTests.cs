namespace Adapting.Common.Tests.Util
{
    using Common.Util;
    using NUnit.Framework;

    [TestFixture]
    public class ZipUtilsTests
    {
        [Test]
        public void CreateDirectoryZipFixture()
        {
            ZipUtils.CreateDirectoryZip("TestItems", "FolderZip.zip");
        }

    }
}
