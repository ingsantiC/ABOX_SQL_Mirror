namespace Adapting.Common.Util
{
    using Ionic.Zip;

    ///<summary>
    /// http://dotnetzip.codeplex.com/Wikipage
    ///</summary>
    public static class ZipUtils
    {
        ///<summary>
        ///</summary>
        ///<param name="rootPath"></param>
        ///<param name="zipToCreate"></param>
        public static void CreateDirectoryZip(string rootPath, string zipToCreate)
        {
            using (var zipFile = new ZipFile())
            {
                zipFile.AddDirectory(rootPath);

                zipFile.Save(zipToCreate);
            }
        }
    }
}
