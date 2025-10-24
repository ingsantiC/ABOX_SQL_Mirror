namespace Adapting.Common.Tests.Util
{
    using System;
    using System.Drawing;
    using System.Drawing.Imaging;
    using System.IO;
    using Common.Util;
    using NUnit.Framework;

    [TestFixture]
    public class ImageResizerTests
    {
        [Test]
        [Sequential]
        public void CalculateDimensions_WithExpected_GetsConsistentDimensions(
            [Values(100, 10, 0, 513, 513)] int currentWidth,
            [Values(100, 50, 100, 849, 842)] int currentHeight,
            [Values(100, 100, 100, 100, 100)] int maxWidth,
            [Values(100, 100, 100, 100, 100)] int maxHeight,
            [Values(100, 10, 0, 60, 60)] int expectedWidth,
            [Values(100, 50, 100, 100, 100)] int expectedHeight)
        {
            var resizer = new ImageResizer(maxWidth, maxHeight);

            var result = resizer.CalculateDimensions(currentWidth, currentHeight);

            Assert.That(result[0], Is.EqualTo(expectedWidth));
            Assert.That(result[1], Is.EqualTo(expectedHeight));
        }

        [Test]
        public void Resize_WithImage_ReturnsNewImage([Values("logo.gif", "logo.jpg", "logo_8.png", "logo_24.png", "logo_32.png")] string imageName)
        {
            var image = Image.FromFile(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "TestItems\\" + imageName));
            var resizer = new ImageResizer(30, 30);

            var resized = resizer.Resize(image);

            Assert.That(resized.RawFormat, Is.EqualTo(ImageFormat.Png));
            Assert.That(image.Width, Is.GreaterThanOrEqualTo(resized.Width));
            Assert.That(image.Height, Is.GreaterThanOrEqualTo(resized.Height));

            image.Dispose();
            resized.Dispose();
        }

        [Test]
        public void Resize_WithStream_ReturnsNewImageStream([Values("logo.gif", "logo.jpg", "logo_8.png", "logo_24.png", "logo_32.png")] string imageName)
        {
            var fileName = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "TestItems\\" + imageName);

            var image = Image.FromFile(fileName);

            var fileStream = File.OpenRead(fileName);

            var resizer = new ImageResizer(30, 30);

            var resizedStream = resizer.Resize(fileStream);

            var resized = Image.FromStream(resizedStream);

            Assert.That(resized.RawFormat, Is.EqualTo(ImageFormat.Png));
            Assert.That(image.Width, Is.GreaterThanOrEqualTo(resized.Width));
            Assert.That(image.Height, Is.GreaterThanOrEqualTo(resized.Height));

            fileStream.Dispose();
            resizedStream.Dispose();
            image.Dispose();
            resized.Dispose();
        }
    }
}
