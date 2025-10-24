namespace Adapting.Core.Web.Helpers.Parsers
{
    using Common.Interfaces;

    public class FileSizeParser : IParser<long>
    {
        public string Parse(long data)
        {
            if ((data > 1024) && (data < 1048576))
            {
                return (data / 1024) + " kB";
            }

            if ((data > 1048576) && (data < 1073741824))
            {
                return ((data / 1024) / 1024) + " MB";
            }

            if (data > 1073741824)
            {
                return (((data / 1024) / 1024) / 1024) + " Gb";
            }

            return data + " b";
        }
    }
}
