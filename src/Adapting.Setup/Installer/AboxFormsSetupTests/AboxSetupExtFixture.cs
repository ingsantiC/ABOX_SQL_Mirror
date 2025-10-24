namespace AboxFormsSetupTests
{
    using System.IO;
    using System.Security.AccessControl;
    using System.Security.Principal;
    using NUnit.Framework;

    [TestFixture]
    public class AboxSetupExtFixture
    {
        [SetUp]
        public void Init()
        {
            // Do nothing because of X and Y.
        }

        [Test]
        public void AssignPermissionToDirectory_ReadWrite()
        {
            var testPath = Path.Combine("C:\\", "testAbox6");

            var iisIusrs = new NTAccount("IIS_IUSRS");
            var iusr = new NTAccount("IUSR");

            // htdocs debe ser accesible por IIS_IUSRS e IUSR
            if (!Directory.Exists(testPath))
            {
                Directory.CreateDirectory(testPath);                
            }
            
            if (!Directory.Exists(Path.Combine(testPath, "subDirectory")))
            {
                Directory.CreateDirectory(Path.Combine(testPath, "subDirectory"));    
            }

            var tempAcl = File.GetAccessControl(testPath);

            tempAcl.AddAccessRule(new FileSystemAccessRule(iisIusrs, FileSystemRights.Read, InheritanceFlags.None, PropagationFlags.InheritOnly, AccessControlType.Allow));
            tempAcl.AddAccessRule(new FileSystemAccessRule(iisIusrs, FileSystemRights.Write, InheritanceFlags.None, PropagationFlags.InheritOnly, AccessControlType.Allow));
            tempAcl.AddAccessRule(new FileSystemAccessRule(iisIusrs, FileSystemRights.Modify, InheritanceFlags.None, PropagationFlags.InheritOnly, AccessControlType.Allow));           
                     
            File.SetAccessControl(testPath, tempAcl);
        }
    }
}
