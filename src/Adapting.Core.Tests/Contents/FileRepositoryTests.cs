namespace Adapting.Core.Tests.Contents
{
    using System;
    using System.IO;
    using Core.Contents;
    using NUnit.Framework;
    using File=Adapting.Core.Contents.File;

    [TestFixture]
    public class FileRepositoryTests
    {
        private FileRepository fr;
        private readonly string path = AppDomain.CurrentDomain.BaseDirectory;
        private const string testFileName = "textfile.txt";
        private const string testFileName2 = "textfile2.txt";
        private string testFile; 

        [SetUp]
        public void Init()
        {
            testFile = path + "\\" + testFileName;

            fr = new FileRepository("Test", path);

            using (var w = System.IO.File.CreateText(testFile))
            {
                w.WriteLine("Test content.");
                w.Close();
            }
        }

        [TearDown]
        public void CleanUp()
        {
            if (System.IO.File.Exists(testFile))
            {
                System.IO.File.Delete(testFile);
            }

            if (System.IO.File.Exists(path + "\\" + testFileName))
            {
                System.IO.File.Delete(path + "\\" + testFileName);
            }
        }
        
        [Test]
        public void Constructor_WithoutConfiguration_CreatesObject()
        {
            Assert.That(fr.Name, Is.EqualTo("Test"));
            Assert.That(fr.RootPath, Is.EqualTo(path + "\\"));
            Assert.That(fr.Configuration, Is.Empty);
        }

        [Test]
        public void GetContent_WithExisting_GetsContent()
        {
            var stream = fr.GetContent(testFileName);

            var buffer = new byte[128];
            var readBytes = stream.Read(buffer, 0, buffer.Length);

            stream.Close();

            Assert.That(readBytes, Is.GreaterThan(0));
        }

        [Test]
        public void GetContent_WithUnexisting_ThrowsException()
        {
            var result = fr.GetContent(testFileName + "XXX");

            Assert.IsNull(result);
        }

        [Test]
        public void RemoveContent_WithExisting_IsTrueAndDeletesFile()
        {
            var result = fr.RemoveContent(testFileName);

            Assert.That(result, Is.True);
            Assert.That(System.IO.File.Exists(testFile), Is.False);
        }

        [Test]
        public void RemoveContent_WithUnexisting_IsFalse()
        {
            var result = fr.RemoveContent(testFileName + "XXX");

            Assert.That(result, Is.False);
        }

        [Test]
        public void SaveContent_CreatesFile()
        {
            var file = new File()
                           {
                               Path = testFileName2
                           };

            using (var stream = new StreamReader(testFile))
            {
                fr.SaveContent(stream.BaseStream, file);
            }

            Assert.That(System.IO.File.Exists(path + "\\" + testFileName2), Is.True);
        }

        [Test]
        public void CheckRepositoryPermissions_WithExistingRoot_IsTrueAndCleansUp()
        {
            var result = fr.CheckRepositoryPermissions();

            Assert.That(result.Key, Is.True);
            Assert.That(System.IO.File.Exists(path + "\\Test.txt"), Is.False);
        }
    }
}
