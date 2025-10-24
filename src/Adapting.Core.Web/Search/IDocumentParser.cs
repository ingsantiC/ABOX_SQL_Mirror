namespace Adapting.Core.Web.Search
{
    using System;
    using System.IO;

    public interface IDocumentParser : IDisposable
    {
        bool ExtractText(string outFileName);
        bool ExtractText(Stream outputStream);
        bool ExtractText(out string text);
        string GetAuthor();
        DateTime? GetCreationDate();
        string GetCreator();
        string GetKeywords();
        DateTime? GetModificationDate();
        string GetProducer();
        string GetSubject();
        string GetTitle();
        void Close();
    }
}