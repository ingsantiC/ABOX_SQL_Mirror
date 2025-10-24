namespace Adapting.Common.Tests.Licensing
{
    using System;
    using System.IO;
    using Common.Licensing;
    using NUnit.Framework;

    /// <summary>
    /// NOTA IMPORTANTE
    /// El fichero abox.netlicproj que hay en la carpeta del proyecto debe copiarse al servidor de licencias
    /// porque si no fallará la activación de las mismas
    /// </summary>
    [TestFixture]
    public class LicenseTests
    {
        // Esta clave no caduca ni obliga a conectar con el servidor, pero está limitada a 1 usuario
        // NOTA IMPORTANTE
        // Cambiar esta licencia cada vez que cambia la versión mayor o menor de Abox.
        private const string LicenseKey = "lgCIAXoTUIOqKcwB2QBQYXJ0bmVyPUFsZW1zeXMgUy5BLiNDbGllbnRlPVBlcGUgQ29uc3RydWN0b3JlcyNGZWNoYV9lbnRyZWdhPTA4LzAyLzIwMTEgMTA6NTY6NDAjTm9tYnJlX0luc3RhbGFjacOzbj1HZXN0b3IgZG9jdW1lbnRhbCBjb24gcmVnaXN0cm8gZGUgZW50cmFkYSB5IHNhbGlkYSNDaXVkYWRfUGFpcz1CYXJyYW5xdWlsbGEsIENvbG9tYmlhI0NvZGlnb19JbnN0YWxhY2lvbj1DTy0xMS0wMDAxAgIAAAAC/wN2456bFoUgmJRRemUj3cAZWJ/h/Ttou0y1yfZqkLES1Ryr7urMWniqWVTm9si02KQ=";        

        [SetUp]
        public void Setup()
        {
            string fileName = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "license.key");
            if (File.Exists(fileName))
            {
                File.Delete(fileName);
            }
        }

        [Test]
        [ExpectedException(C.ContractException)]
        public void RegisterLicense_WithoutKey_ThrowsException()
        {
            License.Register("", "C:\\Temp");
        }

        [Test]
        [ExpectedException(C.ContractException)]
        public void RegisterLicense_WithoutPath_ThrowsException()
        {
           License.Register("ABCD", "");
        }

        [Test]
        [ExpectedException(C.ContractException)]
        public void RegisterLicense_WithInvalidRoute_ThrowsException()
        {
            License.Register("ABCD", "C:\\I_do_not_exist");
        }

        [Test]
        public void RegisterLicense_WithInvalidKey_Works()
        {
            var license = License.Register("ABCD", AppDomain.CurrentDomain.BaseDirectory);
            Assert.That(license, Is.Not.Null);
            Assert.That(license.IsValid, Is.False);
        }

        [Test]
        public void RegisterLicense_WithValidKey_Works()
        {
            var license = License.Register(LicenseKey, AppDomain.CurrentDomain.BaseDirectory);
            Assert.That(license, Is.Not.Null);
            Assert.That(license.IsValid, Is.True);
        }

        [Test]
        [ExpectedException(C.ContractException)]
        public void Load_WithoutPath_ThrowsException()
        {
            License.Load("");
        }

        [Test]
        [ExpectedException(typeof(LicenseException))]
        public void Load_WithoutLicense_ThrowsException()
        {
            License.Load(AppDomain.CurrentDomain.BaseDirectory);
        }

        [Test]
        public void Save_WithInvalidKey_SavesLicense()
        {
            var license = License.Register("ABCD", AppDomain.CurrentDomain.BaseDirectory);
            var result = license.Save();
            Assert.That(result, Is.True);
        }

        [Test]
        public void IsFeatureEnabled_Configuration1_Ok()
        {
            // Fetaures Activas: 0100010111
            var licenseKey = "lgCIAUJ8FFBlDswB2QBQYXJ0bmVyPUFsZW1zeXMgUy5BLiNDbGllbnRlPVBlcGUgQ29uc3RydWN0b3JlcyNGZWNoYV9lbnRyZWdhPTA4LzAyLzIwMTEgMTA6NTY6NDAjTm9tYnJlX0luc3RhbGFjacOzbj1HZXN0b3IgZG9jdW1lbnRhbCBjb24gcmVnaXN0cm8gZGUgZW50cmFkYSB5IHNhbGlkYSNDaXVkYWRfUGFpcz1CYXJyYW5xdWlsbGEsIENvbG9tYmlhI0NvZGlnb19JbnN0YWxhY2lvbj1DTy0xMS0wMDAxBgIAAAADAAAAAqIDRd8CW/5pfTHohiR7OczJVRnl1q4PFLNMyw5WN+DOaSV8n0akQkr95QR4wQ4BymSu";
            var license = License.Register(licenseKey, AppDomain.CurrentDomain.BaseDirectory);
            Assert.IsFalse(license.IsFeatureEnabled(LicenseFeatures.Document));
            Assert.IsTrue(license.IsFeatureEnabled(LicenseFeatures.WebManager));
            Assert.IsFalse(license.IsFeatureEnabled(LicenseFeatures.NewWorkflows));
            Assert.IsFalse(license.IsFeatureEnabled(LicenseFeatures.Shop));
            Assert.IsFalse(license.IsFeatureEnabled(LicenseFeatures.Campus));
            Assert.IsTrue(license.IsFeatureEnabled(LicenseFeatures.ApiWsCapture));
            Assert.IsFalse(license.IsFeatureEnabled(LicenseFeatures.NewDocumentTypes));
            Assert.IsTrue(license.IsFeatureEnabled(LicenseFeatures.NewPassiveUsers));
            Assert.IsTrue(license.IsFeatureEnabled(LicenseFeatures.NewSites));
            Assert.IsTrue(license.IsFeatureEnabled(LicenseFeatures.MultiLanguage));
        }

        [Test]
        public void IsFeatureEnabled_Configuration2_Ok()
        {
            // Fetaures Activas: 1001111100
            var licenseKey = "lgCIAcrspKFhDswB2QBQYXJ0bmVyPUFsZW1zeXMgUy5BLiNDbGllbnRlPVBlcGUgQ29uc3RydWN0b3JlcyNGZWNoYV9lbnRyZWdhPTA4LzAyLzIwMTEgMTA6NTY6NDAjTm9tYnJlX0luc3RhbGFjacOzbj1HZXN0b3IgZG9jdW1lbnRhbCBjb24gcmVnaXN0cm8gZGUgZW50cmFkYSB5IHNhbGlkYSNDaXVkYWRfUGFpcz1CYXJyYW5xdWlsbGEsIENvbG9tYmlhI0NvZGlnb19JbnN0YWxhY2lvbj1DTy0xMS0wMDAxBgIAAAADAAAAAfmb6t+78SqBT9+UCSL06TchXbdrbB7JQo0Pep0uKQkWbKL2pQ2RUgQyHrdzP19MuD8=";
            var license = License.Register(licenseKey, AppDomain.CurrentDomain.BaseDirectory);
            Assert.IsTrue(license.IsFeatureEnabled(LicenseFeatures.Document));
            Assert.IsFalse(license.IsFeatureEnabled(LicenseFeatures.WebManager));
            Assert.IsFalse(license.IsFeatureEnabled(LicenseFeatures.NewWorkflows));
            Assert.IsTrue(license.IsFeatureEnabled(LicenseFeatures.Shop));
            Assert.IsTrue(license.IsFeatureEnabled(LicenseFeatures.Campus));
            Assert.IsTrue(license.IsFeatureEnabled(LicenseFeatures.ApiWsCapture));
            Assert.IsTrue(license.IsFeatureEnabled(LicenseFeatures.NewDocumentTypes));
            Assert.IsTrue(license.IsFeatureEnabled(LicenseFeatures.NewPassiveUsers));
            Assert.IsFalse(license.IsFeatureEnabled(LicenseFeatures.NewSites));
            Assert.IsFalse(license.IsFeatureEnabled(LicenseFeatures.MultiLanguage));
        }

        [Test]
        public void IsFeatureEnabled_Configuration3_Ok()
        {
            // Fetaures Activas: 1111111111
            var licenseKey = "lgCIARLDRdBkDswB2QBQYXJ0bmVyPUFsZW1zeXMgUy5BLiNDbGllbnRlPVBlcGUgQ29uc3RydWN0b3JlcyNGZWNoYV9lbnRyZWdhPTA4LzAyLzIwMTEgMTA6NTY6NDAjTm9tYnJlX0luc3RhbGFjacOzbj1HZXN0b3IgZG9jdW1lbnRhbCBjb24gcmVnaXN0cm8gZGUgZW50cmFkYSB5IHNhbGlkYSNDaXVkYWRfUGFpcz1CYXJyYW5xdWlsbGEsIENvbG9tYmlhI0NvZGlnb19JbnN0YWxhY2lvbj1DTy0xMS0wMDAxBgIAAAADAAAAAv8DDWTGqwEHsXuMFZm6sdKmfZX3e2QYYI+K/U7RJp4Qc+FBqLLkGan3/IIUBF7s7hP/";
            var license = License.Register(licenseKey, AppDomain.CurrentDomain.BaseDirectory);
            Assert.IsTrue(license.IsFeatureEnabled(LicenseFeatures.Document));
            Assert.IsTrue(license.IsFeatureEnabled(LicenseFeatures.WebManager));
            Assert.IsTrue(license.IsFeatureEnabled(LicenseFeatures.NewWorkflows));
            Assert.IsTrue(license.IsFeatureEnabled(LicenseFeatures.Shop));
            Assert.IsTrue(license.IsFeatureEnabled(LicenseFeatures.Campus));
            Assert.IsTrue(license.IsFeatureEnabled(LicenseFeatures.ApiWsCapture));
            Assert.IsTrue(license.IsFeatureEnabled(LicenseFeatures.NewDocumentTypes));
            Assert.IsTrue(license.IsFeatureEnabled(LicenseFeatures.NewPassiveUsers));
            Assert.IsTrue(license.IsFeatureEnabled(LicenseFeatures.NewSites));
            Assert.IsTrue(license.IsFeatureEnabled(LicenseFeatures.MultiLanguage));
        }               

        [Test]
        public void IsFeatureEnabled_Configuration4_Ok()
        {
            // Fetaures Activas: 0000000000
            var licenseKey = "lgAIATUdPCBlDswB2QBQYXJ0bmVyPUFsZW1zeXMgUy5BLiNDbGllbnRlPVBlcGUgQ29uc3RydWN0b3JlcyNGZWNoYV9lbnRyZWdhPTA4LzAyLzIwMTEgMTA6NTY6NDAjTm9tYnJlX0luc3RhbGFjacOzbj1HZXN0b3IgZG9jdW1lbnRhbCBjb24gcmVnaXN0cm8gZGUgZW50cmFkYSB5IHNhbGlkYSNDaXVkYWRfUGFpcz1CYXJyYW5xdWlsbGEsIENvbG9tYmlhI0NvZGlnb19JbnN0YWxhY2lvbj1DTy0xMS0wMDAxBgIAAAADAAAAfIyq0ls9Y2Gsyhz6fLoTo11R5MM52rf9xafSlL9f4ntCs3jYBp6BAs/fIEqYKgcM";
            var license = License.Register(licenseKey, AppDomain.CurrentDomain.BaseDirectory);
            Assert.IsFalse(license.IsFeatureEnabled(LicenseFeatures.Document));
            Assert.IsFalse(license.IsFeatureEnabled(LicenseFeatures.WebManager));
            Assert.IsFalse(license.IsFeatureEnabled(LicenseFeatures.NewWorkflows));
            Assert.IsFalse(license.IsFeatureEnabled(LicenseFeatures.Shop));
            Assert.IsFalse(license.IsFeatureEnabled(LicenseFeatures.Campus));
            Assert.IsFalse(license.IsFeatureEnabled(LicenseFeatures.ApiWsCapture));
            Assert.IsFalse(license.IsFeatureEnabled(LicenseFeatures.NewDocumentTypes));
            Assert.IsFalse(license.IsFeatureEnabled(LicenseFeatures.NewPassiveUsers));
            Assert.IsFalse(license.IsFeatureEnabled(LicenseFeatures.NewSites));
            Assert.IsFalse(license.IsFeatureEnabled(LicenseFeatures.MultiLanguage));
        }

        [Test]
        public void IsFeatureEnabled_OnlyWebManagerModule_Ok()
        {
            // Fetaures Activas: Feature2           
            var licenseKey = "lgCJAV1BfNiFH8wBGQDZAFBhcnRuZXI9QWxlbXN5cyBTLkEuI0NsaWVudGU9UGVwZSBDb25zdHJ1Y3RvcmVzI0ZlY2hhX2VudHJlZ2E9MDgvMDIvMjAxMSAxMDo1Njo0MCNOb21icmVfSW5zdGFsYWNpw7NuPUdlc3RvciBkb2N1bWVudGFsIGNvbiByZWdpc3RybyBkZSBlbnRyYWRhIHkgc2FsaWRhI0NpdWRhZF9QYWlzPUJhcnJhbnF1aWxsYSwgQ29sb21iaWEjQ29kaWdvX0luc3RhbGFjaW9uPUNPLTExLTAwMDEGAgAAAAQAAAABAlYwTaFFGLrapxGPnQP6dU2tOK+DuFAZukE3Zstx9JAqmwj3znt1yhd+CpwTDTSExA==";
            var license = License.Register(licenseKey, AppDomain.CurrentDomain.BaseDirectory);
            Assert.IsFalse(license.IsFeatureEnabled(LicenseFeatures.Document));
            Assert.IsTrue(license.IsFeatureEnabled(LicenseFeatures.WebManager));
            Assert.IsFalse(license.IsFeatureEnabled(LicenseFeatures.NewWorkflows));
            Assert.IsFalse(license.IsFeatureEnabled(LicenseFeatures.Shop));
            Assert.IsFalse(license.IsFeatureEnabled(LicenseFeatures.Campus));
            Assert.IsFalse(license.IsFeatureEnabled(LicenseFeatures.ApiWsCapture));
            Assert.IsFalse(license.IsFeatureEnabled(LicenseFeatures.NewDocumentTypes));
            Assert.IsFalse(license.IsFeatureEnabled(LicenseFeatures.NewPassiveUsers));
            Assert.IsFalse(license.IsFeatureEnabled(LicenseFeatures.NewSites));
            Assert.IsFalse(license.IsFeatureEnabled(LicenseFeatures.MultiLanguage));
        }

        [Test]
        public void IsFeatureEnabled_OnlyDocumentModule_Ok()
        {
            // Fetaures Activas: Feature1
            var licenseKey = "lgCJAQVIop6EH8wBGQDZAFBhcnRuZXI9QWxlbXN5cyBTLkEuI0NsaWVudGU9UGVwZSBDb25zdHJ1Y3RvcmVzI0ZlY2hhX2VudHJlZ2E9MDgvMDIvMjAxMSAxMDo1Njo0MCNOb21icmVfSW5zdGFsYWNpw7NuPUdlc3RvciBkb2N1bWVudGFsIGNvbiByZWdpc3RybyBkZSBlbnRyYWRhIHkgc2FsaWRhI0NpdWRhZF9QYWlzPUJhcnJhbnF1aWxsYSwgQ29sb21iaWEjQ29kaWdvX0luc3RhbGFjaW9uPUNPLTExLTAwMDEGAgAAAAQAAAABAa69ISMT/Z4CQqtd1+sKnlDB/bPKCUEvh10bx0ObWuKgPgl30kROiTlxCKvN5LN8dQ==";            
            var license = License.Register(licenseKey, AppDomain.CurrentDomain.BaseDirectory);
            Assert.IsTrue(license.IsFeatureEnabled(LicenseFeatures.Document));
            Assert.IsFalse(license.IsFeatureEnabled(LicenseFeatures.WebManager));
            Assert.IsFalse(license.IsFeatureEnabled(LicenseFeatures.NewWorkflows));
            Assert.IsFalse(license.IsFeatureEnabled(LicenseFeatures.Shop));
            Assert.IsFalse(license.IsFeatureEnabled(LicenseFeatures.Campus));
            Assert.IsFalse(license.IsFeatureEnabled(LicenseFeatures.ApiWsCapture));
            Assert.IsFalse(license.IsFeatureEnabled(LicenseFeatures.NewDocumentTypes));
            Assert.IsFalse(license.IsFeatureEnabled(LicenseFeatures.NewPassiveUsers));
            Assert.IsFalse(license.IsFeatureEnabled(LicenseFeatures.NewSites));
            Assert.IsFalse(license.IsFeatureEnabled(LicenseFeatures.MultiLanguage));
        }       
    }
}
