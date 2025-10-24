#region Copyright Adapting, S.L.
// <copyright file="License.cs" company="Adapting, S.L.">
// Copyright (c) Adapting, S.L. All Rights Reserved.
// </copyright>
// <author>Marc Climent</author>
// <email>m.climent@adapting.com</email>
// <date>2011-01-31</date>
// <summary>Objeto que encapsula una licencia de Abox. Contiene la clave pública.</summary>
#endregion

namespace Adapting.Common.Licensing
{
    using System;
    using System.Collections;
    using System.Diagnostics.Contracts;
    using System.IO;
    using System.Reflection;
    using LogicNP.CryptoLicensing;
    using Providers;

    /// <summary>
    /// Objeto que encapsula una licencia de Abox. Contiene la clave pública.
    /// </summary>
    public class License : IDisposable
    {
        private const string FileName = "license.key";

        // Config demos.adapting.com       
        private const string ValidationKey = "AMAAMADCpfgMhMAihrxHjdnDItQ//MgSP0yNSKRtoD+vgNijKzVEKQmgGRfDVimwntaKUCkDAAEAAQ==";        
        private const string LicenseService = "http://licensing.adapting.com/web/service.asmx";

        private readonly CryptoLicense license;

        /// <summary>
        /// Devuelve true si la licencia es válida. False en cualquier otro caso.
        /// </summary>
        public bool IsValid {
            
                get { return this.license.Status == LicenseStatus.Valid; }
            
        }
        

        /// <summary>
        /// Devuelve una cadena con el estado de la licencia. Puede ser uno solo o varios concatenados.
        /// </summary>
        public string Status
        {
            get { return this.license.Status.ToString(); }
        }        

        /// <summary>
        /// Nombre del cliente que se ha puesto en la licencia. Debe crearse con el campo personalizado "Customer"
        /// o devolverá una cadena vacía.
        /// </summary>
        public string Customer
        {
            get
            {
                return this.UserData.ContainsKey("Cliente") ? this.UserData["Cliente"].ToString() : string.Empty;
            }
        }

        /// <summary>
        /// Nombre del Partner
        /// </summary>
        public string Partner
        {
            get
            {
                return this.UserData.ContainsKey("Partner") ? this.UserData["Partner"].ToString() : string.Empty;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public string DeliveryDate
        {
            get
            {
                return this.UserData.ContainsKey("Fecha_entrega") ? this.UserData["Fecha_entrega"].ToString() : string.Empty;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public string InstallationName
        {
            get
            {
                return this.UserData.ContainsKey("Nombre_Instalación") ? this.UserData["Nombre_Instalación"].ToString() : string.Empty;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public string Location
        {
            get
            {
                return this.UserData.ContainsKey("Ciudad_Pais") ? this.UserData["Ciudad_Pais"].ToString() : string.Empty;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public string InstallationCode
        {
            get
            {
                return this.UserData.ContainsKey("Codigo_Instalacion") ? this.UserData["Codigo_Instalacion"].ToString() : string.Empty;
            }
        }

        /// <summary>
        /// Obtiene el número máximo de usuarios pasivos permitidos (-1 indicará sin límites)
        /// </summary>
        public int MaxPassiveUsers
        {
            get
            {
                return this.UserData.ContainsKey("Usuarios_Pasivos_Max") && int.TryParse(this.UserData["Usuarios_Pasivos_Max"].ToString(), out int maxPassiveUsers) ? maxPassiveUsers : -1;
            }
        }

        /// <summary>
        /// Obtiene el número máximo sitios web permitidos (-1 indicará sin límites)
        /// </summary>
        public int MaxWebSites
        {
            get
            {
                return this.UserData.ContainsKey("Sitios_Web_Max") && int.TryParse(this.UserData["Sitios_Web_Max"].ToString(), out int maxWebSites) ? maxWebSites : -1;
            }
        }

        /// <summary>
        /// Número máximo de usuarios licenciados.
        /// </summary>
        public int MaxActiveUsers
        {
            get { return !this.license.HasNumberOfUsers ? -1 : this.license.NumberOfUsers; }
        }

        /// <summary>
        /// Fecha de caducidad de la licencia.
        /// </summary>
        public DateTime ExpirationDate
        {
            get { return this.license.DateExpires; }
        }

        /// <summary>
        /// Indica el número de días en que caducará la licencia a partir de su activación
        /// </summary>
        public int LimitUsageDays
        {
            get { return this.license.HasMaxUsageDays ? this.license.MaxUsageDays : -1; }
        }

        /// <summary>
        /// Indica si tiene un límite de días de uso
        /// </summary>
        public bool HasLimitUsageDays { get { return this.license.HasMaxUsageDays; } }

        /// <summary>
        /// Número de días que faltan para que expire la licencia
        /// </summary>
        public int RemainingUsageDays { get { return this.license.RemainingUsageDays; } }

        /// <summary>
        /// Indica si el periodo de evaluación de la licencia a expirado (expirationDate, limitUsageDays...)
        /// </summary>
        public bool IsEvaluationExpired
        {
            get { return this.license.IsEvaluationExpired(); }
        }

        /// <summary>
        /// Devuelve el código asignado a la máquina. Por si hace falta generar una licencia manual ligada la misma.
        /// </summary>
        public string LocalMachineCode
        {
            get { return this.license.GetLocalMachineCodeAsString(); }
        }

        /// <summary>
        /// Número de activaciones en diferentes máquinas que se permiten, -1 si no hay límite
        /// </summary>
        public int MaxActivations
        {
            get
            {
                var activations =  GetInfoLicense("MaxActivations");
                if (int.TryParse(activations, out int numActivations))
                {
                    return numActivations;
                }
                return 0;
            }
        }

        /// <summary>
        /// Indica el código de la máquina al que está limitada la licencia
        /// </summary>
        public string LockedToMachineCode { get { return GetInfoLicense("LockToMachineCode"); } }    

        /// <summary>
        /// Indica la versión a la que está limitada la licencia
        /// </summary>
        public string Version
        {
            get
            {
                var version = string.Empty;

                if (license.HasHostAssemblyName)
                {

                    version = string.Format("{0}.{1}", this.license.HostAssemblyName.Version.Major,
                                          this.license.HostAssemblyName.Version.Minor);
                }
                return string.IsNullOrEmpty(version) || version == "0.0" ? "Ilimitado" : version;
            }
        }

        /// <summary>
        /// Set the HostAssembly property before validating the license. 
        /// </summary>
        public Assembly HostAssembly
        {
            get { return license.HostAssembly; }
            set { license.HostAssembly = value; }
        }

        /// <summary>
        /// Crea una nueva instancia de la clase <ser cref="License" />.
        /// </summary>
        /// <param name="license">Licencia a encapsular.</param>
        /// <param name="dataPath">Ruta donde se encuentra el fichero de licencia.</param>
        private License(CryptoLicense license, string dataPath)
        {
            Contract.Requires(license != null);
            Contract.Requires(!string.IsNullOrEmpty(dataPath));
            this.license = license;            
            license.StorageMode = LicenseStorageMode.ToFile;
            license.FileStoragePath = Path.Combine(dataPath, FileName);
            license.LicenseServiceURL = LicenseService;
        }

        /// <summary>
        /// Almacena la licencia en el sistema para su uso posterior. Solamente se usa para cambiar la 
        /// licencia por otra.
        /// </summary>
        /// <returns>Devuelve true si ha podido guardar la licencia.</returns>
        /// <exception cref="ApplicationException">Lanza esta excepción si no ha podido guardar la licencia.</exception>
        public bool Save()
        {
            var result = license.Save();

            if (!result)
            {
                throw new LicenseException("No se puede guardar la licencia.");
            }
            return true;
        }           

        /// <summary>
        /// Método estático que permite cargar la licencia desde la ruta especificada para validar que es correcta.
        /// Para que se pueda cargar, previamente habrá que haber usado Register y Save.
        /// </summary>
        /// <param name="dataPath">Ruta donde debe almacenarse la licencia.</param>
        /// <returns>Devuelve un objeto <see cref="License" /> con la licencia.</returns>
        /// <exception cref="ApplicationException">Lanza esta excepción si no se puede cargar la licencia.</exception>
        public static License Load(string dataPath)
        {
            Contract.Requires(!string.IsNullOrEmpty(dataPath), "Debe especificarse una ruta.");
            var cl = new CryptoLicense(LicenseStorageMode.ToFile, Path.Combine(dataPath, FileName), ValidationKey);
            if (!cl.Load())
            {
                throw new LicenseException("No se puede cargar la licencia.");
            }
            return new License(cl, dataPath);
        }

        /// <summary>
        /// Registra la licencia con el código especificado. Siempre devuelve un objecto <see cref="License" /> por
        /// lo que hay que llamar a IsValid para comprobar que es correcto el registro.
        /// Posteriormente debe llamarse a Save() para persistir la licencia.
        /// </summary>
        /// <param name="licenseKey">Código de registro provisto por el fabricante.</param>
        /// <param name="dataPath">Ruta donde se almacenará la licencia</param>
        /// <returns></returns>
        public static License Register(string licenseKey, string dataPath)
        {
            Contract.Requires(!string.IsNullOrEmpty(licenseKey), "Debe especificarse una licencia.");
            Contract.Requires(!string.IsNullOrEmpty(dataPath), "Debe especificarse una ruta.");
            Contract.Requires(Directory.Exists(dataPath), "La ruta de la licencia no existe.");
            var license = new CryptoLicense(licenseKey, ValidationKey);
            // Estos campos son necesarios almacenarlos antes de llamar a .Status, según nos comentan desde soporte de Cryptolicensing (en caso contrario no obtienen el valor, supongo porque no se almacenan en la key)
            // "You need to qeury the MaxActivations property before validateing it using .Status. Becuase when .Status is called, the license service returns a machine locked license." Atul Godbole, LogicNP Software - 12/05/2011
#if !DEBUG
            var licensePath = FileRepositoryRegistry.GetFullRepositoryPath("Data");
            var info = string.Format("MaxActivations:{0}\nLockToMachineCode:{1}", license.MaxActivations, license.MachineCodeAsString);
            File.WriteAllText(Path.Combine(licensePath, "license.info"), info);            
#endif
            return new License(license, dataPath);
        }

        private Hashtable UserData
        {
            get { return license.ParseUserData("#"); }
        }        

        /// <summary>
        /// Obtienen información del fichero lincense.info, que se utiliza para guardar la información que no podemos obtener de la key en license.key
        /// </summary>
        /// <param name="key">Palabra clave de la que se quiere consulta el valor</param>
        /// <returns>Valor de la key</returns>
        private string GetInfoLicense(string key)
        {
            var licenseInfoPath = Path.Combine(FileRepositoryRegistry.GetFullRepositoryPath("Data"), "license.info");
            if (File.Exists(licenseInfoPath))
            {
                string line;
                using(var reader = new StreamReader(licenseInfoPath))
                {
                    while((line = reader.ReadLine()) != null)
                    {
                        var lineElements = line.Split(':');

                        if (lineElements.Length > 1 && lineElements[0] == key)
                        {
                            return lineElements[1];
                        }
                    }
                }                                              
            }
            return string.Empty;
        }

        /// <summary>
        /// Document (Feature 1) 
        /// WebManager (Feature 2)
        /// New_Workflows (Feature 3)
        /// Shop (Feature 4)
        /// Campus (Feature 5)
        /// API_WS_Capture (Feature 6)
        /// New_Document_Types (Feature 7)
        /// New_Passive_Users (Feature 8)
        /// New_Sites (Feature 9)
        /// MultiLanguage (Feature 10)
        /// </summary>
        /// <param name="featureName"></param>
        /// <returns></returns>
        public bool IsFeatureEnabled(string featureName)
        {
            if(Int64.TryParse(license.Features.ToString(), out Int64 decimalFeatures))
            {
                var binaryFeatures = ToBinary(decimalFeatures);

                // Completamos hasta 10
                while (binaryFeatures.Length < 10)
                {
                    binaryFeatures = "0" + binaryFeatures;
                }

                var features = binaryFeatures.ToCharArray();

                if (featureName.ToLower() == LicenseFeatures.Document)
                {
                    return features[9] == '1';
                }
                else if(featureName.ToLower() == LicenseFeatures.WebManager)
                {
                    return features[8] == '1';
                }
                else if (featureName.ToLower() == LicenseFeatures.NewWorkflows)
                {
                    return features[7] == '1';
                }
                else if (featureName.ToLower() == LicenseFeatures.Shop)
                {
                    return features[6] == '1';
                }
                else if (featureName.ToLower() == LicenseFeatures.Campus)
                {
                    return features[5] == '1';
                }
                else if (featureName.ToLower() == LicenseFeatures.ApiWsCapture)
                {
                    return features[4] == '1';
                }
                else if (featureName.ToLower() == LicenseFeatures.NewDocumentTypes)
                {
                    return features[3] == '1';
                }
                else if (featureName.ToLower() == LicenseFeatures.NewPassiveUsers)
                {
                    return features[2] == '1';
                }
                else if (featureName.ToLower() == LicenseFeatures.NewSites)
                {
                    return features[1] == '1';
                }
                else if (featureName.ToLower() == LicenseFeatures.MultiLanguage)
                {
                    return features[0] == '1';
                }
                else
                {
                    //Para ningun caso
                }
            }
            else
            {
                // Puede que solo haya una característica habilitada, en ese caso no es decimal
                if (featureName.ToLower() == LicenseFeatures.Document)
                {
                    return license.Features.ToString() == "Feature1";
                }
                else if (featureName.ToLower() == LicenseFeatures.WebManager)
                {
                    return license.Features.ToString() == "Feature2";
                }
                else if (featureName.ToLower() == LicenseFeatures.NewWorkflows)
                {
                    return license.Features.ToString() == "Feature3";
                }
                else if (featureName.ToLower() == LicenseFeatures.Shop)
                {
                    return license.Features.ToString() == "Feature4";
                }
                else if (featureName.ToLower() == LicenseFeatures.Campus)
                {
                    return license.Features.ToString() == "Feature5";
                }
                else if (featureName.ToLower() == LicenseFeatures.ApiWsCapture)
                {
                    return license.Features.ToString() == "Feature6";
                }
                else if (featureName.ToLower() == LicenseFeatures.NewDocumentTypes)
                {
                    return license.Features.ToString() == "Feature7";
                }
                else if (featureName.ToLower() == LicenseFeatures.NewPassiveUsers)
                {
                    return license.Features.ToString() == "Feature8";
                }
                else if (featureName.ToLower() == LicenseFeatures.NewSites)
                {
                    return license.Features.ToString() == "Feature9";
                }
                else if (featureName.ToLower() == LicenseFeatures.MultiLanguage)
                {
                    return license.Features.ToString() == "Feature10";
                }
                else
                {
                    //Para nigun caso
                }
            }            
           
            return false;
        }
       
        /// <summary>
        /// Convierte un número decimal a binario (utilizado para saber que caracteristicas estan habilitadas en la licencia)
        /// </summary>
        /// <param name="myDecimal"></param>
        /// <returns></returns>
        private string ToBinary(Int64 myDecimal)
        {
            Int64 binaryHolder;
            char[] binaryArray;
            string binaryResult = "";

            while (myDecimal > 0)
            {
                binaryHolder = myDecimal % 2;
                binaryResult += binaryHolder;
                myDecimal = myDecimal/2;
            }

            // The algoritm gives us the binary number in reverse order (mirrored)
            // We store it in an array so that we can reverse it back to normal
            binaryArray = binaryResult.ToCharArray();
            Array.Reverse(binaryArray);
            binaryResult = new string(binaryArray);
            return binaryResult;
        }

        /// <summary>
        /// 
        /// </summary>
        public virtual void Dispose()
        {
            license.Dispose();
            GC.SuppressFinalize(this);
        }   
    }    
}
