namespace Adapting.Core.Web.Search
{
    using System;
    using System.IO;
    using System.Text;
    using IFilter;

    public abstract class CommonIFilterParser : IDocumentParser
    {
        private readonly string fileName;

        protected CommonIFilterParser(string fileName)
        {
            this.fileName = fileName;
        }
        
        public virtual void Dispose()
        {
        }

        public virtual bool ExtractText(string outFileName)
        {
            using (var reader = new FilterReader(fileName) as TextReader)
            {
                using (var writer = new FileStream(outFileName, FileMode.CreateNew))
                {
                    var buffer = new char[1024];

                    var read = reader.Read(buffer, 0, buffer.Length);

                    while (read > 0)
                    {
                        var byteBuffer = Encoding.UTF8.GetBytes(buffer, 0, read);

                        writer.Write(byteBuffer, 0, read);

                        read = reader.Read(buffer, 0, buffer.Length);
                    }
                }
            }

            return true;
        }

        public virtual bool ExtractText(Stream outputStream)
        {
            using (var reader = new FilterReader(fileName) as TextReader)
            {

                var buffer = new char[1024];

                var read = reader.Read(buffer, 0, buffer.Length);

                while (read > 0)
                {
                    var byteBuffer = Encoding.UTF8.GetBytes(buffer, 0, read);

                    outputStream.Write(byteBuffer, 0, read);

                    read = reader.Read(buffer, 0, buffer.Length);
                }
            }

            return true;
        }

        public virtual bool ExtractText(out string text)
        {
            text = string.Empty;
            return false;
        }

        public virtual string GetAuthor()
        {
            return string.Empty;
        }

        public virtual DateTime? GetCreationDate()
        {
            return null;
        }

        public virtual string GetCreator()
        {
            return string.Empty;
        }

        public virtual string GetKeywords()
        {
            return string.Empty;
        }

        public virtual DateTime? GetModificationDate()
        {
            return null;
        }

        public virtual string GetProducer()
        {
            return string.Empty;
        }

        public virtual string GetSubject()
        {
            return string.Empty;
        }

        public virtual string GetTitle()
        {
            return string.Empty;
        }

        public virtual void Close()
        {
            
        }
    }
}
