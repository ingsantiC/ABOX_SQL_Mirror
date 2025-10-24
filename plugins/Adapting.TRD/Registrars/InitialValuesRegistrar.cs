using System.Globalization;
using Adapting.TRD.Utils;

namespace InitialValuesRegistrar
{
    using System;
    using System.Collections.Generic;
    using System.Configuration;
    using System.IO;
    using System.Text;
    using System.Xml;
    using Adapting.Common.Attributes;
    using Adapting.Common.Configuration;
    using Adapting.Common.Events;
    using Adapting.Core.Contents;
    using Adapting.Core.Membership;
    using Adapting.Core.Metadata;
    using Adapting.Document.Domain;
    using Adapting.Document.Services;
    using Microsoft.Practices.ServiceLocation;
    using System.Linq;
    using File = System.IO.File;
    using System.Text.RegularExpressions;
    using System.Web;
    using Adapting.Archivo.Services;
    using Adapting.Archivo.Domain;

    [Registrar]
    public class InitialValuesRegistrar : IRegistrar
    {
        private IContentService _contentService;

        private IContentService ContentService
        {
            get { return _contentService ?? ServiceLocator.Current.GetInstance<IContentService>(); }
        }

        private IUserService _userService;

        private IUserService UserService
        {
            get { return _userService ?? ServiceLocator.Current.GetInstance<IUserService>(); }
        }

        private static IEnumerable<Schema> GetAllSchemasType(EntityTypeBase type)
        {
            var schemaList = new List<Schema>();

            if (type != null)
            {
                var propInfo = type.GetType().GetProperty("Parent");

                if (propInfo != null)
                {
                    var parent = propInfo.GetValue(type, null);
                    if (parent != null)
                    {
                        schemaList.AddRange(GetAllSchemasType((EntityTypeBase)parent));
                    }
                }

                schemaList.AddRange(type.Schemas);
            }

            return schemaList;
        }

        public void Register()
        {
            DocumentService.AfterSavingDocument += AddTrdDefaultValues;
            DocumentService.AfterSavingFolder += AddTrdDefaultValues;
            DocumentService.AfterSavingCaseFolder += AddTrdDefaultValues;
            ServiceService.AfterSavingService += AddTrdDefaultValues;
            DocumentService.AfterMovingDocumentToCaseFolder += AddTrdDefaultValues;

        }

        internal void AddTrdDefaultValues(object sender, SaveEventArgs saveEventArgs)
        {
            //saveEventArgs.Cancel = true;
            //saveEventArgs.Message = "asdasdasda";

            var customFieldService = ServiceLocator.Current.GetInstance<ICustomFieldService>();
            var document = sender as Document;
            //regla de expresion regular en caso que los tipos contengan otro caracter especial agregar caracter despues de la W
            const string constant = "[\\w.#$-@]+";
            if (document != null)
            {
                List<TrdMetadata> documentMetadata = TrdUtil.LoadTrdMetadata("document",string.Empty);
                
                if (documentMetadata.Count != 0)
                {
                    foreach (var trdMetadata in documentMetadata)
                    {
                        var field = customFieldService.GetField(trdMetadata.Code);

                        if (field != null)
                        {
                            var fieldValue = document.GetFieldValue(trdMetadata.Code);

                            var hacerlo = false;

                            List<Schema> allSchemasType = GetAllSchemasType(document.EntityType).ToList();

                            if ((fieldValue != null && string.IsNullOrEmpty(fieldValue.Value)) || (fieldValue == null && allSchemasType.Any(x => x.Code == field.Schema.Code)))
                            {
                                hacerlo = true;
                            }

                            if (hacerlo)
                            {

                                EntityTypeBase docType = document.EntityType;
                                Folder folder = GetFirstParentFolder(document.Folder);


                                //var first = true;
                                var next = true;
                                //---------------------------------------------------------------------------------------------
                                if (next && folder != null)
                                {
                                    foreach (var types in trdMetadata.Folders)
                                    {
                                        var rules = types.Key;
                                        if (types.Key.Contains("*"))
                                        {
                                            //Se comenta para realizar pruebas ya que no se cree necesaria con una nueva expresión regular diseñada
                                            //rules = types.Key.Replace("*", constant);
                                        }

                                        var exprRegular = new Regex(@"^" + rules + "$").IsMatch(folder.Code);

                                        if (exprRegular)
                                        {
                                            next = AssignValue(trdMetadata.Type, types.Value, document, field);
                                            break;
                                        }

                                    }
                                }

                                if (next)
                                {
                                    foreach (var types in trdMetadata.Types)
                                    {
                                        var rules = types.Key;
                                        if (types.Key.Contains("*"))
                                        {
                                            //Se comenta para realizar pruebas ya que no se cree necesaria con una nueva expresión regular diseñada
                                            //rules = types.Key.Replace("*", constant);
                                        }

                                        var exprRegular = new Regex(@"^" + rules + "$").IsMatch(docType.Code);

                                        if (exprRegular)
                                        {
                                            next = AssignValue(trdMetadata.Type, types.Value, document, field);
                                            break;
                                        }

                                    }
                                }




                                #region Ultimo criterio lastDefaultValue
                                if (next)
                                {
                                    if (!string.IsNullOrEmpty(trdMetadata.LastDefaultValue))
                                    {
                                        AssignValue(trdMetadata.Type, trdMetadata.LastDefaultValue, document, field);
                                    }
                                    //break;
                                }
                                #endregion

                                //--------------------------------------------------------------------------------------------------------------
                            }
                        }
                    }
                }
            }
            else
            {
                var caseFolder = sender as CaseFolder;
                if (caseFolder != null)
                {
                    List<TrdMetadata> caseFolderMetadata = TrdUtil.LoadTrdMetadata("casefolder", string.Empty);

                    if (caseFolderMetadata.Count != 0)
                    {
                        foreach (var trdMetadata in caseFolderMetadata)
                        {
                            var field = customFieldService.GetField(trdMetadata.Code);

                            if (field != null)
                            {
                                var fieldValue = caseFolder.GetFieldValue(trdMetadata.Code);

                                var hacerlo = false;

                                List<Schema> allSchemasType = GetAllSchemasType(caseFolder.EntityType).ToList();

                                if ((fieldValue != null && string.IsNullOrEmpty(fieldValue.Value)) || (fieldValue == null && allSchemasType.Any(x => x.Code == field.Schema.Code)))
                                {
                                    hacerlo = true;
                                }

                                if (hacerlo)
                                {
                                    EntityTypeBase caseFolderType = caseFolder.EntityType;
                                    Folder folder = GetFirstParentFolder(caseFolder.Folder);

                                    //var first = true;
                                    var next = true;
                                    //--------------------------------------------------------------------------------------

                                    if (next && folder != null)
                                    {
                                        foreach (var types in trdMetadata.Folders)
                                        {
                                            var rules = types.Key;
                                            if (types.Key.Contains("*"))
                                            {
                                                //rules = types.Key.Replace("*", constant);
                                            }

                                            var exprRegular = new Regex(@"^" + rules + "$").IsMatch(folder.Code);

                                            if (exprRegular)
                                            {
                                                next = AssignValue(trdMetadata.Type, types.Value, caseFolder, field);
                                                break;
                                            }

                                        }
                                    }

                                    if (next)
                                    {
                                        foreach (var types in trdMetadata.Types)
                                        {
                                            var rules = types.Key;
                                            if (types.Key.Contains("*"))
                                            {
                                                //rules = types.Key.Replace("*", constant);
                                            }

                                            var exprRegular = new Regex(@"^" + rules + "$").IsMatch(caseFolderType.Code);

                                            if (exprRegular)
                                            {
                                                next = AssignValue(trdMetadata.Type, types.Value, caseFolder, field);
                                                break;
                                            }

                                        }
                                    }

                                    #region Ultimo criterio lastDefaultValue
                                    if (next)
                                    {
                                        if (!string.IsNullOrEmpty(trdMetadata.LastDefaultValue))
                                        {
                                            AssignValue(trdMetadata.Type, trdMetadata.LastDefaultValue, caseFolder, field);
                                        }
                                        //break;
                                    }
                                    #endregion

                                    //------------------------------------------------------------------------------------------
                                }
                            }
                        }
                    }
                }
                else
                {
                    var folder = sender as Folder;
                    if (folder != null)
                    {
                        List<TrdMetadata> folderMetadata = TrdUtil.LoadTrdMetadata("folder", string.Empty);

                        if (folderMetadata.Count != 0)
                        {
                            foreach (var trdMetadata in folderMetadata)
                            {
                                var field = customFieldService.GetField(trdMetadata.Code);

                                if (field != null)
                                {
                                    var fieldValue = folder.GetFieldValue(trdMetadata.Code);

                                    var hacerlo = false;

                                    List<Schema> allSchemasType = GetAllSchemasType(folder.EntityType).ToList();

                                    if ((fieldValue != null && string.IsNullOrEmpty(fieldValue.Value)) || (fieldValue == null && allSchemasType.Any(x => x.Code == field.Schema.Code)))
                                    {
                                        hacerlo = true;
                                    }

                                    if (hacerlo)
                                    {
                                        EntityTypeBase folderType = folder.EntityType;
                                        //Folder parentFolder = GetFirstParentFolder(folder.Parent);
                                        //var first = true;
                                        var next = true;
                                        //---------------------------------------------------------------------
                                        if (next)
                                        {
                                            foreach (var types in trdMetadata.Folders)
                                            {
                                                var rules = types.Key;
                                                if (types.Key.Contains("*"))
                                                {
                                                    //rules = types.Key.Replace("*", constant);
                                                }

                                                var exprRegular = new Regex(@"^" + rules + "$").IsMatch(folder.Code);

                                                if (exprRegular)
                                                {
                                                    next = AssignValue(trdMetadata.Type, types.Value, folder, field);
                                                    break;
                                                }

                                            }
                                        }

                                        if (next)
                                        {
                                            foreach (var types in trdMetadata.Types)
                                            {
                                                var rules = types.Key;
                                                if (types.Key.Contains("*"))
                                                {
                                                    //rules = types.Key.Replace("*", constant);
                                                }

                                                var exprRegular = new Regex(@"^" + rules + "$").IsMatch(folderType.Code);

                                                if (exprRegular)
                                                {
                                                    next = AssignValue(trdMetadata.Type, types.Value, folder, field);
                                                    break;
                                                }

                                            }
                                        }



                                        #region Ultimo criterio lastDefaultValue
                                        if (next)
                                        {
                                            if (!string.IsNullOrEmpty(trdMetadata.LastDefaultValue))
                                            {
                                                AssignValue(trdMetadata.Type, trdMetadata.LastDefaultValue, folder, field);
                                            }
                                            //break;
                                        }
                                        #endregion
                                        //------------------------------------------------------------------------------------
                                    }
                                }
                            }
                        }
                    }
                    else
                    {
                        var service = sender as Service;
                        if (service != null)
                        {
                            List<TrdMetadata> serviceMetadata = TrdUtil.LoadTrdMetadata("service", string.Empty);

                            if (serviceMetadata.Count != 0)
                            {
                                foreach (var trdMetadata in serviceMetadata)
                                {
                                    var field = customFieldService.GetField(trdMetadata.Code);

                                    if (field != null)
                                    {
                                        var fieldValue = service.GetFieldValue(trdMetadata.Code);

                                        var hacerlo = false;

                                        List<Schema> allSchemasType = GetAllSchemasType(service.EntityType).ToList();

                                        if ((fieldValue != null && string.IsNullOrEmpty(fieldValue.Value)) || (fieldValue == null && allSchemasType.Any(x => x.Code == field.Schema.Code)))
                                        {
                                            hacerlo = true;
                                        }

                                        if (hacerlo)
                                        {
                                            EntityTypeBase serviceType = service.EntityType;
                                            //Folder parentFolder = GetFirstParentFolder(folder.Parent);
                                            //var first = true;
                                            var next = true;
                                            //------------------------------------------------------------------------------

                                            if (next)
                                            {
                                                foreach (var types in trdMetadata.Folders)
                                                {
                                                    var rules = types.Key;
                                                    if (types.Key.Contains("*"))
                                                    {
                                                        //rules = types.Key.Replace("*", constant);
                                                    }

                                                    var exprRegular = new Regex(@"^" + rules + "$").IsMatch(service.Code);

                                                    if (exprRegular)
                                                    {
                                                        next = AssignValue(trdMetadata.Type, types.Value, service, field);
                                                        break;
                                                    }

                                                }
                                            }

                                            if (next)
                                            {
                                                foreach (var types in trdMetadata.Types)
                                                {
                                                    var rules = types.Key;
                                                    if (types.Key.Contains("*"))
                                                    {
                                                        //rules = types.Key.Replace("*", constant);
                                                    }

                                                    var exprRegular = new Regex(@"^" + rules + "$").IsMatch(serviceType.Code);

                                                    if (exprRegular)
                                                    {
                                                        next = AssignValue(trdMetadata.Type, types.Value, service, field);
                                                        break;
                                                    }

                                                }
                                            }


                                            #region Ultimo criterio lastDefaultValue
                                            if (next)
                                            {
                                                if (!string.IsNullOrEmpty(trdMetadata.LastDefaultValue))
                                                {
                                                    AssignValue(trdMetadata.Type, trdMetadata.LastDefaultValue, service, field);
                                                }
                                                //break;
                                            }
                                            #endregion
                                            //------------------------------------------------------------------
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }

        private static Folder GetFirstParentFolder(Folder folder)
        {
            int sw = 0;

            while (sw == 0)
            {
                var caseFolder = folder as CaseFolder;

                if (caseFolder == null)
                {
                    sw = 1;
                }
                else
                {
                    folder = folder.Parent;
                }
            }

            return folder;
        }

        private string GetKeywordValue(string type, StaticContent staticContent)
        {
            switch (type.ToLower())
            {
                case "typecode":
                    var doc = staticContent as Document;
                    if (doc != null)
                    {
                        return doc.EntityType.Code;
                    }
                    var folder = staticContent as Folder;
                    if (folder != null)
                    {
                        return folder.EntityType.Code;
                    }
                    break;
                case "foldercode":
                    if (staticContent.GetType().Name.ToLower() == "folder")
                    {
                        return staticContent.Code;
                    }
                    if (staticContent.Parent != null)
                    {
                        //var folderCode = staticContent.Parent as Folder;
                        //return folderCode.Code;
                        var parentFolder = GetparentFolderCode(staticContent);
                        if (parentFolder == null)
                        {
                            return string.Empty;
                        }
                        return parentFolder.Code;
                    }
                    break;
                case var exceptionType:
                    exceptionType = exceptionType.Replace('(', '[').Replace(')', ']');
                    if (exceptionType.Contains("usermetadata"))
                    {
                        var userMetadataCode = Regex.Replace(exceptionType, @"usermetadata\#|#.*", "");
                        var userName = "";
                        if (HttpContext.Current != null)
                        {
                            userName = HttpContext.Current.User.Identity.Name;
                        }

                        if (string.IsNullOrEmpty(userName))
                        {
                            userName = (staticContent as Folder)?.Author ?? (staticContent as Document)?.Author;
                        }
                        if (string.IsNullOrEmpty(userName)) return string.Empty;

                        var FieldValue = UserService.GetUser(userName).Content.GetFieldValue(userMetadataCode);
                        if (FieldValue == null || string.IsNullOrEmpty(FieldValue.Value))
                        {
                            var subKeywordValue = Regex.Replace(exceptionType.Replace(userMetadataCode, ""), @".*\#", "");
                            return GetExpressionValue(subKeywordValue, staticContent);
                        }
                        return FieldValue.Value;
                    }
                    break;

            }
            return string.Empty;
        }

        private Folder GetparentFolderCode(StaticContent content)
        {
            if (content == null)
            {
                return null;
            }
            var parent = content.Parent as Folder;
            if (parent == null)
            {
                return null;
            }
            if (parent.EntityDiscriminator.ToLower() == "folder")
            {
                return parent;
            }
            return GetparentFolderCode(parent);
        }

        private string GetExpressionValue(string value, StaticContent staticContent)
        {
            if (value.Contains("[") && value.Contains("]"))
            {
                var expr = value.Substring(value.IndexOf("[") + 1, (value.IndexOf("]") - value.IndexOf("[")) - 1);
                var listExpre = Regex.Split(expr, @",(?![^()]*\))");
                switch (listExpre.Count())
                {
                    case 1:
                        var code1 = GetKeywordValue(listExpre[0], staticContent);
                        if (!string.IsNullOrEmpty(code1))
                        {
                            return value.Replace("[" + expr + "]", code1);
                        }
                        break;
                    case 2:
                        var code2 = GetKeywordValue(listExpre[0], staticContent);
                        if (!string.IsNullOrEmpty(code2))
                        {
                            int from;
                            if (int.TryParse(listExpre[1], out from))
                            {

                                string substring;
                                try
                                {
                                    substring = code2.Substring(from, code2.Length - from);
                                }
                                catch (Exception)
                                {
                                    substring = code2;
                                }
                                return value.Replace("[" + expr + "]", substring);

                            }
                        }
                        break;
                    case 3:
                        var code3 = GetKeywordValue(listExpre[0], staticContent);
                        if (!string.IsNullOrEmpty(code3))
                        {
                            int from1;
                            if (int.TryParse(listExpre[1], out from1))
                            {
                                int from2;
                                if (int.TryParse(listExpre[2], out from2))
                                {
                                    string substring;
                                    try
                                    {
                                        substring = code3.Substring(from1, from2);
                                    }
                                    catch (Exception)
                                    {
                                        substring = code3;
                                    }
                                    return value.Replace("[" + expr + "]", substring);
                                }
                            }
                        }
                        break;
                }
            }
            return value;
        }

        private bool AssignValue(string type, string value, StaticContent staticContent, Field field)
        {
            if (string.IsNullOrEmpty(value) || staticContent.GetFieldValue(field.Code) == null)
            {
                return false;
            }

            value = GetExpressionValue(value, staticContent);

            if (ValidateValue(type, value))
            {

                switch (type.ToLower())
                {
                    case "documentlink":
                        AssignValueToStaticContent(staticContent, field, value);
                        break;

                    case "folderlink":
                        AssignValueToStaticContent(staticContent, field, value);
                        break;

                    case "casefolderlink":
                        AssignValueToStaticContent(staticContent, field, value);
                        break;

                    case "containerlink":
                        AssignValueToStaticContent(staticContent, field, value);
                        break;

                    case "userlink":
                        AssignValueToUserLink(staticContent, field, value);
                        break;

                    case "organizationlink":
                        AssignValueToOrganizationLink(staticContent, field, value);
                        break;

                    case "rolelink":
                        AssignValueToRoleLink(staticContent, field, value);
                        break;

                    case "boolean":
                        staticContent.SetFieldValue(field, value == "true" ? "1" : "0");
                        break;

                    case "advanceddate":
                        AssignValueToAvancedDate(staticContent, field, value);
                        break;

                    default:
                        staticContent.SetFieldValue(field, value);
                        break;
                }

                return false;

            }

            return true;
        }

        private static bool ValidateValue(string metadataType, string value)
        {
            switch (metadataType)
            {
                case "Int":
                    int intResult;
                    if (!int.TryParse(value, out intResult))
                        //throw new InvalidCastException(string.Format("El tipo de dato de uno de los valores para asignar no corresponde al tipo de metadato"));
                        return false;
                    break;

                case "Boolean":
                    bool boolResult;
                    if (!bool.TryParse(value, out boolResult))
                        //throw new InvalidCastException(string.Format("El tipo de dato de uno de los valores para asignar no corresponde al tipo de metadato"));
                        return false;
                    break;
            }
            return true;
        }

        private void AssignValueToAvancedDate(StaticContent staticContent, Field field, string value)
        {
            string[] dates = value.Split(',');
            var date = dates.Select(x => Regex.Replace(x, @"[^\d-]", "")).ToList();

            var addDate = staticContent.DateCreated.AddYears(Convert.ToInt32(date[2]));
            addDate = addDate.AddMonths(Convert.ToInt32(date[1]));
            addDate = addDate.AddDays(Convert.ToInt32(date[0]));
            var prueba = addDate.ToLocalTime().ToString();
            staticContent.SetFieldValue(field, prueba);
        }

        private void AssignValueToStaticContent(StaticContent staticContent, Field field, string value)
        {
            Guid guid;
            var content = ContentService.GetContentByCode(value);

            if (content == null)
            {
                if (Guid.TryParse(value, out guid))
                {
                    staticContent.SetFieldValue(field, guid.ToString());
                }
            }
            else
            {
                staticContent.SetFieldValue(field, content.Id.ToString());
            }
        }

        private void AssignValueToUserLink(StaticContent staticContent, Field field, string value)
        {
            User user = UserService.GetUser(value);

            if (user == null)
            {
                Guid guid;
                if (Guid.TryParse(value, out guid))
                {
                    user = UserService.GetUser(guid);

                    if (user != null)
                    {
                        staticContent.SetFieldValue(field, user.Id.ToString());
                    }
                }
            }
            else
            {
                staticContent.SetFieldValue(field, user.Id.ToString());
            }
        }

        private void AssignValueToOrganizationLink(StaticContent staticContent, Field field, string value)
        {
            Organization organization = UserService.GetOrganization(value);

            if (organization == null)
            {
                Guid guid;
                if (Guid.TryParse(value, out guid))
                {
                    organization = UserService.GetOrganization(guid);

                    if (organization != null)
                    {
                        staticContent.SetFieldValue(field, guid.ToString());
                    }
                }
            }
            else
            {
                staticContent.SetFieldValue(field, organization.Id.ToString());
            }
        }

        private void AssignValueToRoleLink(StaticContent staticContent, Field field, string value)
        {
            try
            {
                var rolesArray = value.Split(',');
                StringBuilder stringBuilder = new StringBuilder();

                foreach (var roleInArray in rolesArray)
                {
                    var trimRoleInArray = roleInArray.Trim();
                    string startWith = trimRoleInArray.Substring(0, 2);

                    switch (startWith)
                    {
                        case "r_":
                            string roleCode = trimRoleInArray.Substring(2, trimRoleInArray.Length - 2);
                            Role role = UserService.GetOrCreateAnyRol(roleCode);

                            if (role != null)
                                stringBuilder.Append(string.Format("r_{0},", role.Id));
                            break;

                        case "u_":
                            string userCode = trimRoleInArray.Substring(2, trimRoleInArray.Length - 2);
                            User user = UserService.GetUser(userCode);

                            if (user == null)
                            {
                                Guid guid;
                                if (Guid.TryParse(userCode, out guid))
                                {
                                    user = UserService.GetUser(guid);
                                }
                            }

                            Role userRole = null;
                            if (user != null)
                                userRole = UserService.GetOrCreateHiddenRoleForUser(user);

                            if (userRole != null)
                                stringBuilder.Append(string.Format("u_{0},", user.Id));
                            break;

                        case "o_":
                            string orgCode = trimRoleInArray.Substring(2, trimRoleInArray.Length - 2);
                            Organization org = UserService.GetOrganization(orgCode);

                            if (org == null)
                            {
                                Guid guid;
                                if (Guid.TryParse(orgCode, out guid))
                                {
                                    org = UserService.GetOrganization(guid);
                                }
                            }

                            Role orgRole = null;
                            if (org != null)
                                orgRole = UserService.GetOrCreateHiddenRoleForOrganization(org);

                            if (orgRole != null)
                                stringBuilder.Append(string.Format("o_{0},", org.Id));
                            break;
                    }
                }

                if (stringBuilder.Length > 0)
                {
                    string rolesToSave = stringBuilder.ToString();
                    rolesToSave = rolesToSave.Substring(0, rolesToSave.Length - 1);
                    staticContent.SetFieldValue(field, rolesToSave);
                }
            }
            catch (Exception exception)
            {
                return;
            }
        }
    }
}