namespace Adapting.Common.Tests.Util
{
    using Common.Util;
    using NUnit.Framework;

    [TestFixture]
    public class MimeHelperTests
    {
        private const string KnownFileName = "image.jpg";
        private const string UnknownFileName = "unknown.zzz";

        [Test]
        public void MimeType_ForKnownFile_GetsType()
        {
            Assert.That(MimeHelper.MimeType(KnownFileName), Is.EqualTo("image/jpeg"));
        }

        [Test]
        public void MimeType_ForUnknownFile_GetsBinary()
        {
            Assert.That(MimeHelper.MimeType(UnknownFileName), 
                        Is.EqualTo(MimeHelper.DefaultMimeType));
        }

        [Test]
        public void MimeTypeImageSource_ForKnownType_GetsImage()
        {
            Assert.That(MimeHelper.MimeTypeImageSource(MimeHelper.MimeType(KnownFileName)),
                        Is.EqualTo(string.Format(MimeHelper.DefaultImagePathTemplate, "imagetype.png")));
        }

        [Test]
        public void MimeTypeImageSource_ForKnownTypeNotSmall_GetsImage()
        {
            Assert.That(MimeHelper.MimeTypeImageSource(MimeHelper.MimeType(KnownFileName), false),
                        Is.EqualTo(string.Format(MimeHelper.DefaultImagePathTemplate, "imagetype_logo.png")));
        }

        [Test]
        public void MimeTypeImageSource_ForUnknownType_GetsImage()
        {
            Assert.That(MimeHelper.MimeTypeImageSource(MimeHelper.MimeType(UnknownFileName)),
                        Is.EqualTo(string.Format(MimeHelper.DefaultImagePathTemplate, "format.png")));
        }

        [Test]
        public void MimeTypeImageSource_ForAllKnownFormats_IsNotDefault()
        {
            var defaultImage = string.Format(MimeHelper.DefaultImagePathTemplate, "format.png");
            
            Assert.That(MimeHelper.MimeTypeImageSource(MimeHelper.MimeType("a.doc")), Is.Not.EqualTo(defaultImage));
            Assert.That(MimeHelper.MimeTypeImageSource(MimeHelper.MimeType("a.docx")), Is.Not.EqualTo(defaultImage));
            Assert.That(MimeHelper.MimeTypeImageSource(MimeHelper.MimeType("a.xls")), Is.Not.EqualTo(defaultImage));
            Assert.That(MimeHelper.MimeTypeImageSource(MimeHelper.MimeType("a.xlsx")), Is.Not.EqualTo(defaultImage));
            Assert.That(MimeHelper.MimeTypeImageSource(MimeHelper.MimeType("a.ppt")), Is.Not.EqualTo(defaultImage));
            Assert.That(MimeHelper.MimeTypeImageSource(MimeHelper.MimeType("a.pptx")), Is.Not.EqualTo(defaultImage));

            Assert.That(MimeHelper.MimeTypeImageSource(MimeHelper.MimeType("a.pdf")), Is.Not.EqualTo(defaultImage));

            Assert.That(MimeHelper.MimeTypeImageSource(MimeHelper.MimeType("a.txt")), Is.Not.EqualTo(defaultImage));
            Assert.That(MimeHelper.MimeTypeImageSource(MimeHelper.MimeType("a.csv")), Is.Not.EqualTo(defaultImage));

            Assert.That(MimeHelper.MimeTypeImageSource(MimeHelper.MimeType("a.jpg")), Is.Not.EqualTo(defaultImage));
            Assert.That(MimeHelper.MimeTypeImageSource(MimeHelper.MimeType("a.jpeg")), Is.Not.EqualTo(defaultImage));
            Assert.That(MimeHelper.MimeTypeImageSource(MimeHelper.MimeType("a.png")), Is.Not.EqualTo(defaultImage));
            Assert.That(MimeHelper.MimeTypeImageSource(MimeHelper.MimeType("a.gif")), Is.Not.EqualTo(defaultImage));
            Assert.That(MimeHelper.MimeTypeImageSource(MimeHelper.MimeType("a.tif")), Is.Not.EqualTo(defaultImage));
            Assert.That(MimeHelper.MimeTypeImageSource(MimeHelper.MimeType("a.tiff")), Is.Not.EqualTo(defaultImage));

            Assert.That(MimeHelper.MimeTypeImageSource(MimeHelper.MimeType("a.eml")), Is.Not.EqualTo(defaultImage));

            Assert.That(MimeHelper.MimeTypeImageSource(MimeHelper.MimeType("a.exe")), Is.Not.EqualTo(defaultImage));
            //Assert.That(MimeHelper.MimeTypeImageSource(MimeHelper.MimeType("a.msi")), Is.Not.EqualTo(defaultImage));

            Assert.That(MimeHelper.MimeTypeImageSource(MimeHelper.MimeType("a.html")), Is.Not.EqualTo(defaultImage));
            Assert.That(MimeHelper.MimeTypeImageSource(MimeHelper.MimeType("a.xml")), Is.Not.EqualTo(defaultImage));

            Assert.That(MimeHelper.MimeTypeImageSource(MimeHelper.MimeType("a.zip")), Is.Not.EqualTo(defaultImage));
        }
    }
}
