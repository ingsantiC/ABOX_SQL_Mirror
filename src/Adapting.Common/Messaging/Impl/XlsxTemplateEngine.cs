namespace Adapting.Common.Messaging.Impl
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.Linq;
    using DocumentFormat.OpenXml;
    using DocumentFormat.OpenXml.Packaging;
    using DocumentFormat.OpenXml.Spreadsheet;
    using System.IO;
    using A = DocumentFormat.OpenXml.Drawing;
    using Xdr = DocumentFormat.OpenXml.Drawing.Spreadsheet;
	using System.Drawing;
	using System.Text.RegularExpressions;
    using Syncfusion.Pdf.Barcode;
    using Microsoft.Practices.ServiceLocation;
    using System.Drawing.Imaging;

    /// <summary>
    /// Motod de plantillas para ficheros de tipo xlsx de Excel 2007
    /// </summary>
    public class XlsxTemplateEngine : OpenXmlTemplateEngineBase
    {

        private static readonly Dictionary<string,int> LettersValues = new Dictionary<string, int>() 
                                                              { { "A", 1 }, { "B", 2 }, { "C", 3 }, { "D", 4 }, { "E", 5 }, { "F", 6 }, { "G", 7 }, { "H", 8 }, 
                                                              { "I", 9 }, { "J", 10 }, { "K", 11 }, { "L", 12 }, { "M", 13 }, { "N", 14 }, { "O", 15 }, { "P", 16 },
                                                              { "Q", 17 }, { "R", 18 }, { "S", 19 }, { "T", 20 }, { "U", 21 }, { "V", 22 }, { "W", 23 }, { "X", 24 },
                                                              { "Y", 25 }, { "Z", 26 } };

        /// <summary>
        /// 
        /// </summary>
        public override string InputExtension
        {
            get { return "xlsx"; }
        }

        /// <summary>
        /// 
        /// </summary>
        public override string OutputExtension
        {
            get { return "xlsx"; }
        }

        /// <summary>
        /// Trae la lista de codigos de metadatos insertados en la plantilla.
        /// </summary>
        public override string[] GetMetadataCodes(string templateFile)
        {
            SpreadsheetDocument xlsxDoc = SpreadsheetDocument.Open(templateFile, true);
            SharedStringTablePart shareStringPart = xlsxDoc.WorkbookPart.GetPartsOfType<SharedStringTablePart>().First();
            var listElements = shareStringPart.SharedStringTable.Elements<SharedStringItem>().ToList();
            string[] codeList = new string[] { };
            foreach (var elem in listElements)
            {
                if (Regex.IsMatch(elem.InnerText, @"\{.*\}"))
                {
                    string code = Regex.Replace(elem.InnerText, @".*\{|\}.*", "");
                    codeList = codeList.Union(new string[] { code }).ToArray();
                }
            }
            xlsxDoc.Close();
            return codeList;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="templateFile"></param>
        /// <param name="outputFile"></param>
        /// <param name="fieldValues"></param>
        public override void ApplyTemplate(string templateFile, string outputFile, IList<TemplateFieldValue> fieldValues)
        {
            CopyTemplate(templateFile, outputFile);

            SpreadsheetDocument xlsxDoc = SpreadsheetDocument.Open(outputFile, true);
            SharedStringTablePart shareStringPart = xlsxDoc.WorkbookPart.GetPartsOfType<SharedStringTablePart>().First();

            var listElements = shareStringPart.SharedStringTable.Elements<SharedStringItem>().ToList();
            Workbook workBook = xlsxDoc.WorkbookPart.Workbook;
            workBook.CalculationProperties.ForceFullCalculation = true;
            workBook.CalculationProperties.FullCalculationOnLoad = true;

            foreach (WorksheetPart worksheetPart in workBook.WorkbookPart.WorksheetParts)
            {
                Worksheet worksheet = worksheetPart.Worksheet;
                foreach (SheetData sheetData in worksheet.Elements<SheetData>())
                {
                    foreach (Row row in sheetData.Elements())
                    {
                        ChangeCellValues(shareStringPart, row, listElements, fieldValues, worksheet.WorksheetPart);
                    }
                }
                worksheet.Save();
            }
            workBook.Save();
            xlsxDoc.Close();
        }

        /// <summary>
        /// Aplica la plantilla
        /// </summary>
        /// <param name="templateFile"></param>
        /// <param name="outputFile"></param>
        /// <param name="fieldValues"></param>
        public override void ApplyTemplate(string templateFile, string outputFile, IDictionary<Guid, TemplateFieldValue> fieldValues)
        {
            List<TemplateFieldValue> values = fieldValues.Select(value => value.Value).ToList();
            ApplyTemplate(templateFile, outputFile, values);
        }

        /// <summary>
        /// Recorre todas las celdas y le pone el valor correcto, si corresponde
        /// </summary>
        private static void ChangeCellValues(SharedStringTablePart shareStringPart, Row row, IList<SharedStringItem> listElements, IList<TemplateFieldValue> fieldValues, WorksheetPart wsp)
        {
            foreach (Cell cell in row.Elements())
            {
                if (cell.CellValue != null && cell.DataType != null && cell.DataType == CellValues.SharedString)
                {
                    SharedStringItem item = listElements[int.Parse(cell.CellValue.Text, CultureInfo.InvariantCulture)];
                    CalculateCellValue(shareStringPart, cell, fieldValues, item, int.Parse(row.RowIndex.InnerText), wsp);
                }

                if (cell.DataType != null && cell.DataType == CellValues.Error && cell.CellValue != null)
                {
                    cell.CellValue.Remove();
                }

                if (cell.CellFormula != null && cell.CellValue != null)
                    cell.CellValue.Remove();
            }
        }

        /// <summary>
        /// Sustituye el valor de una celda de una excel, cuyo valor sea {codigo de un valor del Formulario}
        /// </summary>
        private static void CalculateCellValue(SharedStringTablePart shareStringPart, Cell cell, IList<TemplateFieldValue> fieldValues, SharedStringItem item, int rowIndex, WorksheetPart wsp)
        {
            foreach (TemplateFieldValue field in fieldValues)
            {
                if (item.InnerText.Contains(string.Format(CultureInfo.InvariantCulture, "{{{0}}}", field.Code)))
                {
                    if (field.Type == TemplateFieldType.Image)
                    {
                        if (!string.IsNullOrEmpty(field.Value))
                        {
                            int columnIndex = GetColumnIndex(cell);
                            string[] datos = item.InnerText.Split(',');
                            int width = int.Parse((datos.ElementAtOrDefault(1) ?? "200").Replace("}", ""));
                            int height = int.Parse((datos.ElementAtOrDefault(2) ?? "200").Replace("}", ""));
                            int offsetX = int.Parse((datos.ElementAtOrDefault(3) ?? "20").Replace("}", ""));
                            int offsetY = int.Parse((datos.ElementAtOrDefault(4) ?? "10").Replace("}", ""));

                            offsetX = offsetX == 0 ? 1 : offsetX;
                            offsetY = offsetY == 0 ? 1 : offsetY;

                            if (field.Code == "barcode[this.code]")
                            {
                                PdfCode128BBarcode barcode = new PdfCode128BBarcode();
                                //Set the height and text for barcode
                                barcode.BarHeight = 40f;
                                barcode.Text = field.Value;
                                //Convert the barcode to image
                                Image barcodeImage = barcode.ToImage();
                                //Save the image
                                var barcodePath = System.IO.Path.GetTempPath() + "barcode" + field.Value + ".png";
                                if (!string.IsNullOrEmpty(barcodePath))
                                {
                                    barcodeImage.Save(barcodePath, ImageFormat.Png);
                                    InsertImage(wsp, barcodePath, columnIndex, rowIndex, width, height, offsetX, offsetY);
                                }
                            }
                            else
                            {
                                if (System.IO.File.Exists(field.Value))
                                {
                                    InsertImage(wsp, field.Value, columnIndex, rowIndex, width, height, offsetX, offsetY);
                                }
                            }
                        }
                        cell.CellValue = new CellValue("");
                    } else if (field.Type == TemplateFieldType.Int || field.Type == TemplateFieldType.Decimal || field.Type == TemplateFieldType.Coin)
                    {
                        cell.CellValue = new CellValue(field.Value);
                        cell.DataType = new EnumValue<CellValues>(CellValues.Number);
                    }
                    else
                    {
                        int index =  InsertSharedStringItem(SetValue(field.Type, field.Value),shareStringPart);
                        cell.CellValue = new CellValue(index.ToString(CultureInfo.InvariantCulture));
                        cell.DataType = new EnumValue<CellValues>(CellValues.SharedString);
                    }
                }
            }
        }

        private static void InsertImage(WorksheetPart worksheetPart, string imageFileName, int colNumber, int rowNumber, int maxWidth, int maxHeight, int offsetX, int offsetY)
        {
            DrawingsPart drawingsPart = worksheetPart.DrawingsPart ?? worksheetPart.AddNewPart<DrawingsPart>();
            if (!worksheetPart.Worksheet.ChildElements.OfType<Drawing>().Any())
            {
                worksheetPart.Worksheet.Append(new Drawing { Id = worksheetPart.GetIdOfPart(drawingsPart) });
            }

            if (drawingsPart.WorksheetDrawing == null)
            {
                drawingsPart.WorksheetDrawing = new Xdr.WorksheetDrawing();
            }

            var worksheetDrawing = drawingsPart.WorksheetDrawing;
            ImagePart imagePart = drawingsPart.AddImagePart(ImagePartType.Jpeg);

            using (var stream = new FileStream(imageFileName, FileMode.Open))
            {
                imagePart.FeedData(stream);
            }

            ImagePositioningEMU positioningEMU = new ImagePositioningEMU(imageFileName, maxWidth, maxHeight, offsetX, offsetY);
            int extentsCx = positioningEMU.Width;
            long extentsCy = positioningEMU.Height;

            if (extentsCy > positioningEMU.MaxHeight || extentsCx > positioningEMU.MaxWidth)
            {
                double scaleX = (double)extentsCx / (double)positioningEMU.MaxWidth;
                double scaleY = (double)extentsCy / (double)positioningEMU.MaxHeight;
                double scale = Math.Max(scaleX, scaleY);
                extentsCx = (int)((double)extentsCx / scale);
                extentsCy = (int)((double)extentsCy / scale);
            }

            int colOffset = positioningEMU.OffsetX;
            int rowOffset = positioningEMU.OffsetY;
            var nvps = worksheetDrawing.Descendants<Xdr.NonVisualDrawingProperties>();
            uint nvpId = nvps.Count() > 0 ? (UInt32Value)worksheetDrawing.Descendants<Xdr.NonVisualDrawingProperties>().Max(p => p.Id.Value) + 1 : 1U;
            var oneCellAnchor = new Xdr.OneCellAnchor(
                new Xdr.FromMarker
                {
                    ColumnId = new Xdr.ColumnId((colNumber - 1).ToString()),
                    RowId = new Xdr.RowId((rowNumber - 1).ToString()),
                    ColumnOffset = new Xdr.ColumnOffset(colOffset.ToString()),
                    RowOffset = new Xdr.RowOffset(rowOffset.ToString())
                },
                new Xdr.Extent { Cx = extentsCx, Cy = extentsCy },
                new Xdr.Picture(
                    new Xdr.NonVisualPictureProperties(
                        new Xdr.NonVisualDrawingProperties { Id = nvpId, Name = "Picture " + nvpId, Description = imageFileName },
                        new Xdr.NonVisualPictureDrawingProperties(new A.PictureLocks { NoChangeAspect = true })
                    ),
                    new Xdr.BlipFill(
                        new A.Blip { Embed = drawingsPart.GetIdOfPart(imagePart), CompressionState = A.BlipCompressionValues.Print },
                        new A.Stretch(new A.FillRectangle())
                    ),
                    new Xdr.ShapeProperties(
                        new A.Transform2D(
                            new A.Offset { X = 0, Y = 0 },
                            new A.Extents { Cx = extentsCx, Cy = extentsCy }
                        ),
                        new A.PresetGeometry { Preset = A.ShapeTypeValues.Rectangle }
                    )
                ),
                new Xdr.ClientData()
            );
            worksheetDrawing.Append(oneCellAnchor);
        }

        private static int GetColumnIndex(CellType cell)
        {
            string columnLetter = Regex.Replace(cell.CellReference.Value,@"[\d]",string.Empty);
            int position = 0;
            int result = 0;
            for (int i = columnLetter.Length-1; i >= 0; i--)
            {
                position++;
                string letter = columnLetter.ToCharArray()[i].ToString();
                result += GetNumberOfLetterExcel(letter, position);
            }
            return result;
        }

        private static int GetNumberOfLetterExcel(string letter, int position)
        {
            switch (position)
            {
                case 1 :
                    return LettersValues[letter.ToUpper()];
                case 2 :
                    return LettersValues[letter.ToUpper()] * 26;
                case 3:
                    return LettersValues[letter.ToUpper()] * 26 * 26;
                default :
                    return 0;
            }
        }
    }

    class ImagePositioningEMU
    {
        private readonly int _maxWidth;
        private readonly int _maxHeight;
        private readonly int _width;
        private readonly int _height;
        private readonly int _offsetX;
        private readonly int _offsetY;
        private readonly float _verticalResolution;
        private readonly float _horizontalResolution;

        public int MaxWidth
        {
            get { return ConvertToEmu(_maxWidth, _horizontalResolution); }
        }

        public int MaxHeight
        {
            get { return ConvertToEmu(_maxHeight, _verticalResolution); }
        }

        public int Width
        {
            get { return ConvertToEmu(_width, _horizontalResolution); }
        }

        public int Height
        {
            get { return ConvertToEmu(_height, _verticalResolution); }
        }

        public int OffsetX
        {
            get { return ConvertToEmu(_offsetX, _horizontalResolution); }
        }

        public int OffsetY
        {
            get { return ConvertToEmu(_offsetY, _verticalResolution); }
        }

        private int ConvertToEmu(int pixels, float resolution)
        {
            return (int)(914400 * pixels / resolution);
        }

        public ImagePositioningEMU(string fileName, int maxWidth, int maxHeight, int offsetX, int offsetY)
        {
            _maxWidth = maxWidth;
            _maxHeight = maxHeight;
            _offsetX = offsetX;
            _offsetY = offsetY;

            using (var bitmap = new Bitmap(fileName))
            {
                _width = bitmap.Width;
                _height = bitmap.Height;
                _horizontalResolution = bitmap.HorizontalResolution;
                _verticalResolution = bitmap.VerticalResolution;
            }
        }
    }

}
