namespace Adapting.Core.Web.Extensions
{
    using Web.Helpers.Parsers;

    public static class FileExtensions
    {
        public static string ParseFileSize(this int fileSize)
        {
            return new FileSizeParser().Parse(fileSize);
        }

        public static string ParseFileSize(this long fileSize)
        {
            return new FileSizeParser().Parse(fileSize);
        }
    }
}
