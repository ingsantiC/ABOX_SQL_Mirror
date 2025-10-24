namespace Adapting.Core.Tests.Contents
{
    using Core.Contents;
    using NUnit.Framework;

    [TestFixture]
    public class FileTests
    {
        [Test]
        public void Clone_WithCompleteFile_AreNotEqual()
        {
            var file1 = new File()
                            {
                                Name = "File1",
                                Description = "Test file",
                                MimeType = "text/plain",
                                Size = 1234,
                                Path = "/path/to/file"
                            };

            var file2 = (File) file1.Clone();

            Assert.That(file1.Equals(file2), Is.Not.True);
            Assert.That(file1.Reference, Is.EqualTo(file2.Reference));
        }
    }
}
