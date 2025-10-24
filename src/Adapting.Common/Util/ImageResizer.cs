#region Copyright Adapting S.L.
// <copyright file="ImageResizer.cs" company="Adapting S.L.">
// Copyright (c) Adapting S.L. All Rights Reserved.
// </copyright>
// <author>Marc Climent</author>
// <email>m.climent@adapting.com</email>
// <date>2010-09-09</date>
// <summary>Redimensiona imágenes usando librerías de .NET</summary>
#endregion

namespace Adapting.Common.Util
{
    using System;
    using System.Drawing;
    using System.Drawing.Drawing2D;
    using System.Drawing.Imaging;
    using System.IO;

    /// <summary>
    /// Clase para redimensionar imágenes usando las librerías internas de .NET
    /// Limitaciones: No es rápido y no es 100% efectivo, pero funciona
    /// </summary>
    public class ImageResizer
    {
        /// <summary>
        /// Ancho máximo de la imagen de salida
        /// </summary>
        private int maxWidth;

        /// <summary>
        /// Alto máximo de la imagen de salida
        /// </summary>
        private int maxHeight;

        /// <summary>
        /// Initializes a new instance of the <see cref="ImageResizer"/> class.
        /// </summary>
        /// <param name="maxWidth">Ancho máximo de la imagen a redimensionar.</param>
        /// <param name="maxHeight">Alto máximo de la imagen a redmiensionar.</param>
        public ImageResizer(int maxWidth, int maxHeight)
        {
            this.maxWidth = maxWidth;
            this.maxHeight = maxHeight;
        }

        /// <summary>
        /// Calcula las dimensiones que tendrá una imagen de un tamaño dado manteniendo la relación de aspecto
        /// ajustándose a las restricciones inicializadas en la clase <see cref="ImageResizer"/>.
        /// </summary>
        /// <param name="width">El ancho de la imagen.</param>
        /// <param name="height">El alto de la imagen.</param>
        /// <returns>Vector con las dimensiones ancho y alto de la imagen.</returns>
        public int[] CalculateDimensions(int width, int height)
        {
            // Si son 0, es como no poner límites
            if (this.maxWidth <= 0)
            {
                this.maxWidth = width;
            }

            if (this.maxHeight <= 0)
            {
                this.maxHeight = height;
            }

            var widthRatio = width > (double)this.maxWidth ? (double)this.maxWidth / width : 1d;
            var heightRatio = height > (double)this.maxHeight ? (double)this.maxHeight / height : 1d;

            var ratio = widthRatio < heightRatio ? widthRatio : heightRatio;

            var newWidth = (int)(width * ratio);
            var newHeight = (int)(height * ratio);

            return new[] { newWidth, newHeight };
        }

        /// <summary>
        /// Redimensiona el <see cref="Stream" /> especificado.
        /// Debe ser una imagen de un formato soportado por .NET
        /// </summary>
        /// <param name="imageStream">Un <see cref="Stream" /> con una imagen.</param>
        /// <returns>Un <see cref="Stream" /> con la imagen redimensionada.</returns>
        public Stream Resize(Stream imageStream)
        {
            try
            {

                var image = Image.FromStream(imageStream);

                var resized = this.Resize(image);

                var stream = new MemoryStream();

                resized.Save(stream, ImageFormat.Png);

                image.Dispose();
                resized.Dispose();

                // Importantisimo, porque el save lo deja al final
                stream.Position = 0;

                return stream;
            }
            catch(Exception)
            {
                return null;
            }
        }

        /// <summary>
        /// Redimensiona una imagen desde una <see cref="Image" />.
        /// </summary>
        /// <param name="image">El <see cref="Image" /> con la imagen original.</param>
        /// <returns>Un <see cref="Image" /> con una imagen redimensionada.</returns>
        public Image Resize(Image image)
        {
            Image result;

            var dimension = this.CalculateDimensions(image.Width, image.Height);

            var resized = new Bitmap(dimension[0], dimension[1], PixelFormat.Format24bppRgb);
            var graphic = Graphics.FromImage(resized);

            graphic.CompositingQuality = CompositingQuality.HighQuality;
            graphic.SmoothingMode = SmoothingMode.HighQuality;
            graphic.InterpolationMode = InterpolationMode.HighQualityBicubic;

            var rectangle = new Rectangle(0, 0, dimension[0], dimension[1]);
            graphic.DrawImage(image, rectangle);

            graphic.Dispose();

            using (var s = new MemoryStream())
            {
                resized.Save(s, ImageFormat.Png);
                result = Image.FromStream(s);
            }
            
            resized.Dispose();

            return result;
        }
    }
}
