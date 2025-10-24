namespace Adapting.Core.Tests.Creators
{
    using System;
    using System.IO;
    using Core.Creators;
    using NUnit.Framework;

    [TestFixture]
    public class BarcodeCreatorTests
    {
        [Test]
        [ExpectedException(typeof(ArgumentNullException))]
        public void CreateBarcode_WithEmptyCode_ThrowsException()
        {
            new BarcodeCreator().CreateBarcodePdf("barcode.pdf", "", "");
        }

        [Test]
        [ExpectedException(typeof(ArgumentNullException))]
        public void CreateBarcode_WithEmptyFile_ThrowsException()
        {
            new BarcodeCreator().CreateBarcodePdf("", "code", "");
        }

        [Test]
        public void CreateBarcodePdf_Creates_Stream()
        {
            new BarcodeCreator().CreateBarcodePdf("barcode.pdf", "DOC0001", "");

            Assert.That(File.Exists("barcode.pdf"));
        }
    }
}
