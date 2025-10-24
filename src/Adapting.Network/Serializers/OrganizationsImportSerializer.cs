using System.Diagnostics;
using Adapting.Common.Serializers;

namespace Adapting.Network.Serializers
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Xml;
    using System.Xml.Serialization;
    using Adapting.Common.Interfaces;
    using Adapting.Common.Util;
    using Adapting.Core.Contents;
    using Common.Attributes;
    using Common.Interfaces;
    using Core.Membership;
    using Core.Metadata;
    using Core.Serializers;
    using Microsoft.Practices.ServiceLocation;
    using NHibernate;
    using NHibernate.Burrow;

    [Importable(typeof(Organization))]
    public class OrganizationsImportSerializer : HubImportSerializer, IImportSerializer
    {
        private IContentService _contentService;

        private IContentService ContentService
        {
            get
            {
                return _contentService
                       ?? (_contentService = ServiceLocator.Current.GetInstance<IContentService>());
            }
        }
        private IUserService userService;

        private IUserService UserService
        {
            get
            {
                if (this.userService == null)
                {
                    this.userService = ServiceLocator.Current.GetInstance<IUserService>();
                }

                return this.userService;
            }
        }

        private ICustomFieldService customFieldService;

        private ICustomFieldService CustomFieldService
        {
            get
            {
                if (this.customFieldService == null)
                {
                    this.customFieldService = ServiceLocator.Current.GetInstance<ICustomFieldService>();
                }

                return this.customFieldService;
            }
        }

        private IList<string> WarningMessages { get; set; }

        private IList<string> Summary { get; set; }

        private IList<string> ImportMessages { get; set; }

        /// <summary>
        /// Indica si el usuario actual que se esta importando es válido
        /// </summary>
        private bool IsValid { get; set; }

        /// <summary>
        /// Indica si la importación actual es solo una prueba. No ha de persistir en bd.
        /// </summary>
        private bool IsTest { get; set; }

        private int _init = 0;

        private int _fin = 0;

        private int _batchSize = 0;
        
        private bool final;

        private int importTotal = 1;

        private int importCount = 0;

        public OrganizationsImportSerializer()
        {
            WarningMessages = new List<string>();
            Summary = new List<string>();
            ImportMessages = new List<string>();
        }

        public ImportResult ValidateDeserialization(Stream stream, bool overwrite, string importCode, int init, int batchSize, bool updateClosed = false)
        {
            _init = init;
            _fin = init + batchSize - 1;
            _batchSize = batchSize;

            WarningMessages = new List<string>();
            Summary = new List<string>();
            ImportMessages = new List<string>();

            return ImportOrganizations(stream, overwrite, true, string.Empty);
        }

        public ImportResult Deserialize(Stream stream, bool overwrite, string importCode, int init, int batchSize, bool updateClosed = false)
        {
            WarningMessages = new List<string>();
            Summary = new List<string>();
            ImportMessages = new List<string>();

            _init = init;

            _fin = init + batchSize - 1;

            _batchSize = batchSize;

            return ImportOrganizations(stream, overwrite, updateClosed, string.Empty);
        }

        public ImportResult ImportOrganizations(Stream stream, bool overwrite, bool isTest, string importCode)
        {
            this.IsTest = isTest;

            var timer = Stopwatch.StartNew();

            importCount = 0;

            WarningMessages.Clear();
            Summary.Clear();
            ImportMessages.Clear();

            var serializer = new XmlSerializer(typeof(XmlOrganizationsSerializer));

            var reader = XmlReader.Create(stream);

            XmlOrganizationsSerializer organizationsSerialized = null;
            try
            {
                organizationsSerialized = serializer.Deserialize(reader) as XmlOrganizationsSerializer;                
            }
            catch (FormatException ex)
            {
                WarningMessages.Add(string.Format("Error en el formato de los datos: {0}", ex.Message));
            }
            catch (XmlException ex)
            {
                WarningMessages.Add(string.Format("Error procesando el fichero xml: {0} {1}", ex.Message, ex.InnerException.Message));
            }
            catch (InvalidOperationException ex)
            {
                var innerExceptionMessage = ex.InnerException.Message;

                if (innerExceptionMessage.StartsWith("Carácter no válido"))
                {
                    innerExceptionMessage += " Asegúrese que el xml está codificado como UTF-8 y no ANSI.";
                }
                WarningMessages.Add(string.Format("Error procesando el fichero xml: {0} {1}", ex.Message, innerExceptionMessage));
            }
            finally
            {
                reader.Close();
            }

            int usersCount = 0;

            if (organizationsSerialized != null)
            {
                bool importItem = false;
                importTotal = organizationsSerialized.Organizations.Count;
                this.SetMessage("(" + _init + "-" + (_fin <= importTotal ? _fin : importTotal) + " / " + importTotal + ") Iniciando...", true);
                foreach (var serialized in organizationsSerialized.Organizations)
                {
                    importCount++;
                    //if (importItem)
                    //     break;
                    if (_fin != 0 && (_init > importCount || importCount > _fin)) continue;
                    if (_fin != 0 && importCount > _fin) break;

                    importItem = true;

                    var totalWarningMessages = WarningMessages.Count;
                    IsValid = true;

                    string dateMessageImport = "(" + _init + "-" + (_fin <= importTotal ? _fin : importTotal) + " / " + importTotal + ")";
                    this.SetMessage(string.Format("<p><strong>{0} - Entidad con codigo: {1}</strong></p>", dateMessageImport, serialized.Code), true);

                    var organization = UserService.GetOrganization(serialized.Code);

                    bool isNew = organization == null;

                    if (isNew)
                    {
                        // La organización no existe, se trata de un alta
                        organization = GetNewOrganizationValidated(serialized, organizationsSerialized.Organizations);
                    }
                    else
                    {
                        // La organización ya existe, comprobamos si se ha indicado actualizar sus datos
                        if (overwrite)
                        {                            
                            // Actualización
                            GetUpdatedOrganizationValidated(serialized, organization);
                        }
                        else
                        {
                            IsValid = false;
                            WarningMessages.Add(string.Format("Ya existe una organización con código {0}.", serialized.Code));
                        }
                    }

                    // Validamos y actualizamos Roles, Usuarios y Metadatos
                    if (IsValid && (isNew || overwrite))
                    {
                        // Usuarios
                        SetOrganizationUsers(serialized, organization, isNew);

                        // Grupos de usuarios
                        SetOrganizationOrgaizationGroups(serialized, organization);

                        var organizationType = UserService.GetOrganizationType(serialized.OrganizationType);

                        // Metadatos
                        var resultMetadata = CustomFieldService.SetSerializedMetadata(serialized.Metadata, organization.Content, organizationType, IsTest);

                        if (resultMetadata != null)
                        {
                            if (!resultMetadata.IsValid)
                            {
                                IsValid = false;
                            }

                            foreach (var message in resultMetadata.WarningMessages)
                            {
                                WarningMessages.Add(message);
                            }
                        }
                    }

                    //Antes de guardar, comprobamos si se va a cambiar el código
                    if (IsValid && !isNew && !IsTest && overwrite && !organization.Code.Equals(serialized.NewCode) && !string.IsNullOrEmpty(serialized.NewCode))
                    {
                        var organizationWithCode = userService.GetOrganization(serialized.NewCode);
                        if (organizationWithCode == null)
                        {
                            organization.Code = serialized.NewCode;
                        }
                        else
                        {
                            WarningMessages.Add(string.Format("{0}: Ya existe una organización con código {1}.", organization.Code, serialized.NewCode));
                            IsValid = false;
                        }
                    }

                   
                    // Finalmente actualizamos el usuario en BD
                    if (IsValid)
                    {
                        usersCount++;

                        if (!isTest)
                        {
                            if (isNew)
                            {
                                organization.Content.Parent = organization.Parent.Content;                              

                                organization.Content.Code = organization.Code + "_content";
                            }

                            if (organization.Parent != null)
                            {
                                organization.Parent.AddChildren(organization);
                            }

                            UserService.SaveOrganization(organization);                           
                        }
                    }
                    if (totalWarningMessages != WarningMessages.Count)
                    {
                        this.SetMessage("Error = Organización " + organization.Code + ". " + WarningMessages.LastOrDefault());
                    }
                }
                final = (importTotal <= _fin || _fin == 0);
            }
            else
            {
                final = true;
                this.SetMessage("Error = " + WarningMessages.LastOrDefault());
            }

            timer.Stop();

            var totalTime = GetTotalTime(timer.ElapsedMilliseconds);
            this.SetMessage("Tiempo total: (" + totalTime + ")", true);

            if (importTotal == _init)
            {
                if (!isTest)
                {
                    WarningMessages.Add(string.Format("Se han {0} {1} de {2} organizaciones", overwrite ? "importado/actualizado" : "importado", usersCount, organizationsSerialized != null ? organizationsSerialized.Organizations.Count.ToString() : "?"));
                    ImportMessages.Add(string.Format("Se han {0} {1} de {2} organizaciones", overwrite ? "importado/actualizado" : "importado", usersCount, organizationsSerialized != null ? organizationsSerialized.Organizations.Count.ToString() : "?"));
                }
                else
                {
                    WarningMessages.Add(string.Format("Fin de la prueba. Se habrían {0} {1} de {2} organizaciones", overwrite ? "importado/actualizado" : "importado", usersCount, organizationsSerialized != null ? organizationsSerialized.Organizations.Count.ToString() : "?"));
                    ImportMessages.Add(string.Format("Fin de la prueba. Se habrían {0} {1} de {2} organizaciones", overwrite ? "importado/actualizado" : "importado", usersCount, organizationsSerialized != null ? organizationsSerialized.Organizations.Count.ToString() : "?"));
                }
            }
            bool succesImport = false;
            if (IsValid)
            {
                succesImport = true;
            }


            var result = new ImportResult()
            {
                Summary = Summary,
                WarningMessages = WarningMessages,
                ImportMessages = ImportMessages,
                IsValid = true,
                final = final
            };

            if (succesImport)
            {
                result.IsSuccess = true;
            }

            return result;
        }        

        private void SetOrganizationOrgaizationGroups(XmlOrganizationSerializer organizationSerializer, Organization organization)
        {
            if (!string.IsNullOrEmpty(organizationSerializer.OrganizationGroups))
            {
                foreach (var organizationGroupCode in organizationSerializer.OrganizationGroups.TrimEnd(',').Split(','))
                {
                    // Si ya pertenece a la organización, pasamos al siguiente
                    if (organization.OrganizationGroups.Any(x => x.Code == organizationGroupCode.Trim(' '))) continue;

                    var organizationGroup = UserService.GetOrganizationGroup(organizationGroupCode.Trim(' '));
                    
                    if (organizationGroup != null)
                    {
                        if (!IsTest)
                        {
                            organization.OrganizationGroups.Add(organizationGroup);
                        }
                    }
                    else
                    {
                        if (!string.IsNullOrEmpty(organizationGroupCode))
                        {
                            IsValid = false;
                            WarningMessages.Add(string.Format("A la organización {0} se le ha asignado un grupo {1} que no existe en el sistema.", organization.Code, organizationGroupCode));
                        }
                    }
                }
            }
        }

        private void SetOrganizationUsers(XmlOrganizationSerializer organizationSerializer, Organization organization, bool isNew)
        {
            if (!string.IsNullOrEmpty(organizationSerializer.Users))
            {
                var usersToAdd = new List<User>();

                // FIXME :: en el caso de haber muchos usuararios por organización, este método habría que optimizarlo. De momento no se han dado implantaciones con estas características
                // A partir del código, obtengo todos los usuarios
                foreach (var userName in organizationSerializer.Users.TrimEnd(',').Split(','))
                {
                    var user = UserService.GetUser(userName.Trim(' '));
                    if (user != null)
                    {
                        usersToAdd.Add(user);
                    }
                    else
                    {
                        if (!string.IsNullOrEmpty(userName))
                        {
                            IsValid = false;
                            WarningMessages.Add(string.Format("A la organización {0} se le ha asignado un usuario {1} que no existe en el sistema.", organization.Code, userName));
                        }
                    }
                }

                if (IsValid && !IsTest)
                {
                    UserService.UpdateOrganizationUsers(organization, usersToAdd, isNew);
                }
            }
        }

        private Organization GetNewOrganizationValidated(XmlOrganizationSerializer organizationSerialized, List<XmlOrganizationSerializer> listOrg)
        {
            bool isValid = false;
            var organization = organizationSerialized.GetOrganization();

            var parentOrganization = UserService.GetOrganization(string.IsNullOrEmpty(organizationSerialized.Parent) ? Organization.RootCode : organizationSerialized.Parent);

            if (parentOrganization == null)
            {
                if (!string.IsNullOrEmpty(organizationSerialized.Parent))
                {
                    if (listOrg.Where(x=> x.Code.ToLower() == organizationSerialized.Parent.ToLower()).Any())
                    {
                        isValid = true;
                    }
                }

                if (!isValid)
                {
                    IsValid = false;
                    WarningMessages.Add(string.Format("No se ha indicado una organización padre válida para la organización {0}", organization.Code));
                }

            }
            else
            {
                organization.Parent = parentOrganization;               
            }                        

            CommonOperations(organizationSerialized, organization);
            if(IsValid && !IsTest)
            {
                
                if(string.IsNullOrEmpty(organization.Code))
                {
                    organization.Code = UserService.GenerateOrganizationCode(organization.Parent, organization.OrganizationType);
                }
                else
                {
                    var o = UserService.GetOrganization(organization.Code);

                    if(o != null)
                    {
                        organization.Code = UserService.GenerateOrganizationCode(organization.Parent, organization.OrganizationType);
                    }
                }

            }

            if (!IsTest)
            {
                if (!string.IsNullOrEmpty(organizationSerialized.TrdVersion))
                {
                    var versionTrd = sendq($"SELECT top(1) Id FROM TrdVersions WHERE VersionLabel = '{organizationSerialized.TrdVersion}'").List<Guid>();

                    if (versionTrd.Any())
                    {
                        organization.Content.TrdVersionId = versionTrd.FirstOrDefault();
                    }
                }
            }
            else
            {
                if (!string.IsNullOrEmpty(organizationSerialized.TrdVersion))
                {
                    var versionTrd = sendq($"SELECT top(1) Id FROM TrdVersions WHERE VersionLabel = '{organizationSerialized.TrdVersion}'").List<Guid>();
                    if (!versionTrd.Any())
                    {

                        IsValid = false;
                        WarningMessages.Add(string.Format("No existe una trd con version: {0}.", organizationSerialized.TrdVersion));
                    }
                }

            }
            return organization;
        }

        private Organization GetUpdatedOrganizationValidated(XmlOrganizationSerializer organizationSerialized, Organization organization)
        {
            if (!IsTest)
            {
                organization.Enabled = organizationSerialized.Enabled;

                organization.Name = organizationSerialized.Name;

                organization.Description = organizationSerialized.Description;


                organization.OrganizationGroups.Clear();
                organization.Users.Clear();
            }

            if (organization.OrganizationType.Code != organizationSerialized.OrganizationType)
            {
                IsValid = false;
                WarningMessages.Add(string.Format("No se permite cambiar el tipo de organización para la organización {0}.", organizationSerialized.Code));
            }

            var parentOrganization = UserService.GetOrganization(organizationSerialized.Parent);

            if (parentOrganization == null && !string.IsNullOrEmpty(organizationSerialized.Parent))
            {
                IsValid = false;
                WarningMessages.Add(string.Format("A la organización {0} se le ha indicado una organización padre que no existe en abox ({1})", organization.Code, organizationSerialized.Parent));
            }
            else
            {
                if (!IsOrganizationHierarchyValid(organization, organizationSerialized.Parent))
                {
                    IsValid = false;
                    WarningMessages.Add(string.Format("Revise la jerarquía de la organización {0}, pues está dentro de un bucle.", organization.Code));
                }
                else
                {
                    //Comprobar si la organizacion actual tiene algun hijo igual al nuevo padre
                    var ChildIsEqualToParent = false;
                    HasChildEqualToParent(organization, organizationSerialized.Parent, ref ChildIsEqualToParent);
                    if (ChildIsEqualToParent)
                    {
                        IsValid = false;
                        WarningMessages.Add(
                            string.Format("El código del padre no puede ser igual al de los hijos de la organización actual. Código organización: {0} - Código del padre: {1}",
                                organization.Code, organizationSerialized.Parent));
                    }
                    else
                    {
                        if (!IsTest)
                        {
                            organization.Parent = parentOrganization;
                        }
                    }
                }
            }


            if (!IsTest)
            {
                if (!string.IsNullOrEmpty(organizationSerialized.TrdVersion))
                {
                    var versionTrd = sendq($"SELECT top(1) Id FROM TrdVersions WHERE VersionLabel = '{organizationSerialized.TrdVersion}'").List<Guid>();
                    
                    if (versionTrd.Any())
                    {
                        organization.Content.TrdVersionId = versionTrd.FirstOrDefault();
                    }
                }
            }
            else
            {
                if (!string.IsNullOrEmpty(organizationSerialized.TrdVersion))
                {
                    var versionTrd = sendq($"SELECT top(1) Id FROM TrdVersions WHERE VersionLabel = '{organizationSerialized.TrdVersion}'").List<Guid>();
                    if (!versionTrd.Any())
                    {

                        IsValid = false;
                        WarningMessages.Add(string.Format("No existe una trd con version: {0}.", organizationSerialized.TrdVersion));
                    }
                }
            }
            CommonOperations(organizationSerialized, organization);

            return organization;
        }

        /// <summary>
        /// Validamos que no hayan bucles...
        /// </summary>
        /// <param name="organization">Organización en abox</param>        
        /// <param name="parentOrganizationCode">Código del padre que se quiere asignar a la organización</param>
        public bool IsOrganizationHierarchyValid(Organization organization, string parentOrganizationCode)
        {
            if (organization.Code == parentOrganizationCode) return false;

            return true;
        }

        private void HasChildEqualToParent(Organization organization, string parentCode, ref bool isChildEqualToParent)
        {
            var organizationChildren = userService.FindAllQueryOverOrganizations().Where(x => x.Parent == organization);
            organizationChildren = organizationChildren.Where(x => x.Code == parentCode);

            if (organizationChildren.RowCount() == 1)
            {
                isChildEqualToParent = true;
                return;
            }

            //foreach (var child in organization.Children)
            //{
            //    if (isChildEqualToParent)
            //    {
            //        return;
            //    }

            //    if (child.Code == parentCode)
            //    {
            //        isChildEqualToParent = true;
            //        return;
            //    }

            //    if (child.Children.Any())
            //    {
            //        HasChildEqualToParent(child, parentCode, ref isChildEqualToParent);
            //    }
            //}
        }

        /// <summary>
        /// Validaciones comunes al alta y a la edición
        /// </summary>        
        private void CommonOperations(XmlOrganizationSerializer organizationSerialized, Organization organization)
        {
            // Título
            if (string.IsNullOrEmpty(organizationSerialized.Name))
            {
                IsValid = false;
                WarningMessages.Add(string.Format("Es obligatorio indicar el nombre de la organización."));
            }
            else
            {
                if (!IsTest)
                {
                    organization.Name = organizationSerialized.Name;
                }
            }

            if (!IsTest)
            {
                // Descripción
                if (!string.IsNullOrEmpty(organizationSerialized.Description))
                {
                    organization.Description = organizationSerialized.Description;
                }

                organization.DateModified = DateTime.Now.ToUniversalTime();
            }

            // Tipo
            var organizationType = UserService.GetOrganizationType(organizationSerialized.OrganizationType);
            
            if (organizationType == null)
            {
                IsValid = false;
                WarningMessages.Add(string.Format("No existe el tipo de organización {0} indicado en para la organización {1}.", organizationSerialized.OrganizationType, organizationSerialized.Code));
            }
            else
            {
                if (!IsTest)
                {
                    organization.OrganizationType = organizationType;
                }
            }
        }

        private void SetMessage(string message, bool total = false)
        {
            SendMessageWithMoreInfo(message, _batchSize, _init, importTotal, importCount, IsTest, total ? SerializerFormatMessage.MessageByBatch : SerializerFormatMessage.MessageByElement);
        }

        private void SendMessageWithMoreInfo(string message, int batchSize, int initialElement, int elementsSize, int elementIndex, bool isTest, SerializerFormatMessage formatMessage)
        {
            var batchNumber = 0;
            // Se valida si se le esta entregando lotes para validar si el mensaje es uno a uno o por lotes entregados Ticket #27961.
            if (batchSize == 1)
            {
                batchNumber = (batchSize != 0) ? (initialElement / batchSize) : 0;
            }
            else
            {
                batchNumber = (batchSize != 0) ? ((initialElement == batchSize) ? (initialElement / batchSize) : (initialElement / batchSize) + 1) : 0;
            }
            var isLast = elementIndex == elementsSize;

            var htmlMessage = string.Empty;

            var date = DateTime.Now.ToLocalTime();

            switch (formatMessage)
            {
                case SerializerFormatMessage.MessageByElement:
                    htmlMessage = string.Format("{0:s} - ({1}/{2}) {3}", date, elementIndex, elementsSize, message);
                    break;
                case SerializerFormatMessage.MessageByBatch:
                    htmlMessage = string.Format("{0:s} - Lote #{1}: {2}", date, batchNumber, message);
                    break;
            }

            htmlMessage = "<p>" + htmlMessage + "</p>";

            ImportMessages.Add(htmlMessage);

        }

        private string GetTotalTime(long miliseconds)
        {
            var seconds = TimeSpan.FromMilliseconds(miliseconds).TotalSeconds;
            var totalTime = string.Format("00:{0}", seconds.ToString("00"));
            if (seconds > 60)
            {
                var minutes = seconds / 60;

                seconds = seconds % 60;

                totalTime = string.Format("{0}:{1}", minutes.ToString("00"), seconds.ToString("00"));
            }
            return totalTime;
        }

        public AdvancedImportResult ValidateDeserializationAdvancedImport(Stream stream, bool overwrite, string body, string idTempTemplate, string lastId = "", string LastImportId = "")
        {
            throw new NotImplementedException();
        }

        public AdvancedImportResult AdvancedImportDeserialize(Stream stream, bool overwrite, string importCode, int init, int range, string body, string idTempTemplate, string lastId = "", string LastImportId = "")
        {
            throw new NotImplementedException();
        }
        private IQuery sendq(string querystring)
        {
            var bf = CreateSession();
            var session = (bf.GetSession());
            IQuery query = session.CreateSQLQuery(querystring);
            return query;
        }
        private BurrowFramework CreateSession()
        {
            var burrowFramework = new BurrowFramework();

            if (!burrowFramework.WorkSpaceIsReady)
            {
                burrowFramework.InitWorkSpace();
            }

            return burrowFramework;
        }
    }
}
