namespace Adapting.Core.Web.Search
{
    using System;
    using System.Collections;
    using Common.Logging;
    using iTextSharp.text.pdf;

    public class PdfFilterParser : CommonIFilterParser
    {
        private const string Author = "Author";
        private const string Producer = "Producer";
        private const string Creator = "Creator";
        private const string CreationDate = "CreationDate";
        private const string LastModificationDate = "ModDate";
        private const string Keywords = "Keywords";
        private const string Subject = "Subject";
        private const string Title = "Title";

        private readonly Hashtable info;

        public PdfFilterParser(string fileName)
            : base(fileName)
        {
            var reader = new PdfReader(fileName);
            //ajuste por nueva libreria
            info = new Hashtable(reader.Info);

            reader.Close();
        }

        public override string GetAuthor()
        {
            return GetString(Author);
        }

        public override DateTime? GetCreationDate()
        {
            return GetDate(CreationDate);
        }

        public override string GetCreator()
        {
            return GetString(Creator);
        }

        public override string GetKeywords()
        {
            return GetString(Keywords);
        }

        public override DateTime? GetModificationDate()
        {
            return GetDate(LastModificationDate);
        }

        public override string GetProducer()
        {
            return GetString(Producer);
        }

        public override string GetSubject()
        {
            return GetString(Subject);
        }

        public override string GetTitle()
        {
            return GetString(Title);
        }

        private string GetString(string key)
        {
            if (info.ContainsKey(key))
            {
                return info[key].ToString();
            }

            return string.Empty;
        }

        private DateTime GetDate(string key)
        {
            if (!info.ContainsKey(key))
            {   
                // TODO -- Debería devolver null pero no es Nullable de momento
                return DateTime.MinValue;
                throw new NullReferenceException("El PDF contiene metadatos inválidos.");
            }

            var stringDate = info[key] as string;

            try
            {
                return PdfDate.Decode(stringDate);
            }
            catch (Exception)
            {
                var logger = LogService.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

                if (logger != null)
                {
                    logger.Error("Error al intentar convertir la fecha :" + stringDate);
                }

                return DateTime.Now;
            }
        }
    }
}
