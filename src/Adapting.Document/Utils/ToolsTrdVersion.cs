using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Web;
using ServiceStack.Text;
using Microsoft.Practices.ServiceLocation;

namespace Adapting.Document.Utils
{
    using Adapting.Core.Membership;
    using Adapting.Core.Metadata;
    using Adapting.Core.Web.Extensions;
    using Adapting.Document.Domain;
    using Adapting.Document.Serializers;
    using Adapting.Document.Services;
    using System.Linq;
    using System.Text.RegularExpressions;
    using System.Web.Mvc;

    public static class ToolsTrdVersion
    {
        private static IDocumentService _documentService;
        private static IDocumentService DocumentService
        {
            get
            {
                return _documentService ??
                       (_documentService = ServiceLocator.Current.GetInstance<IDocumentService>());
            }
        }

        private static ICompressService _compressService;
        private static ICompressService CompressService
        {
            get
            {
                return _compressService ??
                       (_compressService = ServiceLocator.Current.GetInstance<ICompressService>());
            }
        }

        private static ITrdVersionService _trdVersionService;

        private static ITrdVersionService TrdVersionService
        {
            get
            {
                return _trdVersionService ??
                    (_trdVersionService = ServiceLocator.Current.GetInstance<ITrdVersionService>());
            }
        }

        private static IUserService _userService;
        private static IUserService UserService
        {
            get
            {
                return _userService ??
                       (_userService = ServiceLocator.Current.GetInstance<IUserService>());
            }
        }

        private static string FileName { get; set; }
        public static List<ChangeSerializer> DeserializeCsv(HttpPostedFileBase file)
        {
            List<ChangeSerializer> listChanges = new List<ChangeSerializer>();

            if (file != null)
            {
                StreamReader reader = new StreamReader(file.InputStream);

                string rawText = reader.ReadToEnd();

                listChanges = DeserializeCsv(rawText);
            }

            return listChanges;
        }

        public static List<ChangeSerializer> DeserializeCsv(byte[] byteArray)
        {
            List<ChangeSerializer> listChanges = new List<ChangeSerializer>();

            if (byteArray != null && byteArray.Length > 0)
            {
                string stringResult = System.Text.Encoding.UTF8.GetString(byteArray);

                var objChanges = CsvSerializer.DeserializeFromString<List<ChangeSerializer>>(stringResult);

                listChanges = objChanges;
            }

            return listChanges;
        }

        public static List<ChangeSerializer> DeserializeCsv(string rawChanges)
        {
            List<ChangeSerializer> listChanges = new List<ChangeSerializer>();

            if (!string.IsNullOrEmpty(rawChanges))
            {
                ItemSeperatorString(rawChanges);

                var objChanges = CsvSerializer.DeserializeFromString<List<ChangeSerializer>>(rawChanges);

                listChanges = objChanges;
            }

            return listChanges;
        }

        private static void ItemSeperatorString(string rawChanges)
        {
            bool defaultValue = rawChanges.Contains(";");
            bool isPleca = rawChanges.Contains("|");
            bool isComma = rawChanges.Contains(",");

            if (defaultValue)
            {
                CsvConfig.ItemSeperatorString = ";";
            }
            else if (isPleca)
            {
                CsvConfig.ItemSeperatorString = "|";
            }
            else if (isComma)
            {
                CsvConfig.ItemSeperatorString = ",";
            }
        }

        public static string SerializeToString(List<ChangeSerializer> changes)
        {
            return CsvSerializer.SerializeToString(changes);
        }

        public static byte[] ReadFully(Stream input)
        {
            byte[] buffre = new byte[16 * 1024];

            using (MemoryStream ms = new MemoryStream())
            {
                int read;
                while ((read = input.Read(buffre, 0, buffre.Length)) > 0)
                {
                    ms.Write(buffre, 0, read);
                }

                return ms.ToArray();
            }
        }

        public static string StreamToString(Stream stream)
        {
            StreamReader reader = new StreamReader(stream);

            return reader.ReadToEnd();
        }

        public static byte[] StringToByte(string rawValue)
        {
            byte[] byteArray = null;

            if (!string.IsNullOrEmpty(rawValue))
            {
                byteArray = Encoding.ASCII.GetBytes(rawValue);
            }

            return byteArray;
        }

        private static StringBuilder Logs = new StringBuilder();
        public static void AddLog(string entity, string message, string state)
        {
            CreateFolderAndFileLog();
            string info = string.Format("{0} {1}: {2} {3}", DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss.tt"), state, entity, message);

            Logs.AppendLine(info);
            UpdateFile();
        }

        private static void UpdateFile()
        {
            string pathFolder = GetPathFolder();
            string fullfilename = string.Format(@"{0}\{1}", pathFolder, GetFilename());

            try
            {
                if (File.Exists(fullfilename))
                {
                    File.AppendAllText(fullfilename, Logs.ToString());
                    Logs.Clear();
                }
            }
            catch (Exception ex) { Console.Out.WriteLine(ex.Message); }
        }

        private static void CreateFolderAndFileLog()
        {
            var pathFolder = GetPathFolder();
            var pathFile = string.Format(@"{0}\{1}", pathFolder, GetFilename());

            try
            {
                if (!Directory.Exists(pathFolder))
                {
                    Directory.CreateDirectory(pathFolder);
                }

                if (!File.Exists(pathFile))
                {
                    File.Create(pathFile).Close();
                }
            }
            catch (Exception ex)
            {
                Console.Out.WriteLine(ex.Message);
            }
        }

        private static string GetPathFolder()
        {
            string currentDate = DateTime.Now.ToString("yyyyMM");
            string trdLog = string.Empty;
            trdLog = @"Data\Logs\TrdLogs";
            trdLog += @"\" + currentDate;

            return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, trdLog);
        }

        private static string GetFilename()
        {
            return string.Format("{0}_v{1}.log", DateTime.Now.ToString("yyyyMMdd"), FileName);
        }

        public static void SetFileName(string value)
        {
            FileName = value;
        }

        public static string GetFileName()
        {
            return FileName;
        }

        public static IList<EntityTypeBase> GetVersions(EntityTypeBase type)
        {
            List<EntityTypeBase> listEntityTypeBase = new List<EntityTypeBase>();

            GetOldVersion(type, listEntityTypeBase);

            return listEntityTypeBase;
        }

        private static void GetOldVersion(EntityTypeBase type, List<EntityTypeBase> listEntityTypeBase)
        {
            listEntityTypeBase.Add(type);

            if (type.Entity == "Document")
            {
                var types = DocumentService.FindAllDocumentTypes().Where(x => x.Code.Contains(type.Code + "_")).OrderBy(x => x.DateCreated);

                if (types != null)
                {
                    foreach(var item in types)
                    {
                        GetOldVersion(item, listEntityTypeBase);
                    }
                }
            }

            if (type.Entity == "CaseFolder")
            {
                var types = DocumentService.FindAllCaseFolderTypes().Where(x => x.Code.Contains(type.Code + "_")).OrderBy(x => x.DateCreated);

                if (types != null)
                {
                    foreach (var item in types)
                    {
                        GetOldVersion(item, listEntityTypeBase);
                    }
                }
            }
        }

        public static string GetVersionLabel(Guid id)
        {
            string versionLabel = "1.0";

            if (id != Guid.Empty)
            {
                var version = TrdVersionService.GetTrdVersion(id);

                if (version != null)
                {
                    versionLabel = version.VersionLabel;
                }
            }

            return versionLabel;
        }

        public static string GetActivationDate(Guid id)
        {
            string activationDate = string.Empty;

            if (id != Guid.Empty)
            {
                var version = TrdVersionService.GetTrdVersion(id);

                if (version != null)
                {
                    activationDate = version.ActivationDate?.ToString("dd/MM/yyyy HH:mm:ss");
                }
            }
            else
            {
                activationDate = "Se ha encontrado la version";
            }

            return activationDate;
        }

        public static Guid GetActiveVersionId()
        {
            Guid versionId = Guid.Empty;
            var version = TrdVersionService.TrdVersions.FirstOrDefault(x => x.IsActive);

            if (version != null)
            {
                versionId = version.Id;
            }

            return versionId;
        }

        public static bool HasBeenActivated(Guid versionId)
        {
            bool active = false;
            DateTime? activationDate = null;
            if (versionId != Guid.Empty)
            {
                var version = TrdVersionService.GetTrdVersion(versionId);

                if (version != null)
                {
                    activationDate = version.ActivationDate;
                    active = version.IsActive;
                }
            }

            return !active && activationDate != null;
        }

        public static bool HasBeenActivated(TrdVersion version)
        {
            return !version.IsActive && version.ActivationDate != null;
        }

        private static bool result = true;
        private static StringBuilder errors = new StringBuilder();

        public static ResultTRD XmlTRDEntitiesValidation(XmlTRDEntitiesSerializer entities, Controller controller, string parentCode = "")
        {
            if (entities != null)
            {
                var format = controller.S("Field", "Core")+": {0}, {1} ({2})";

                foreach (var entity in entities?.Value)
                {
                    var code = string.IsNullOrEmpty(parentCode) ? entity.Code : $"{parentCode}.{entity.Code}";

                    if (string.IsNullOrEmpty(entity.Name))
                    {
                        result = false;
                        errors.AppendLine(string.Format(format,"Name", controller.S("NotEmpty", "Core"), entity.Code));
                    }

                    if (string.IsNullOrEmpty(code))
                    {
                        result = false;
                        errors.AppendLine(string.Format(format, "Code", controller.S("NotEmpty", "Core"), entity.Code));
                    }

                    if (string.IsNullOrEmpty(entity.Type))
                    {
                        result = false;
                        errors.AppendLine(string.Format(format, "Type", controller.S("NotEmpty", "Core"), entity.Code));
                    }
                }
            }

            return new ResultTRD { State = result, Errors = errors.ToString() };
        }

        private static bool EntityCodeExists(string code, string type)
        {
            bool result = false;

            XmlTRDEntityType opt;
            if (Enum.TryParse<XmlTRDEntityType>(type.ToUpper(), out opt))
            {
                switch (opt)
                {
                    case XmlTRDEntityType.DEPENDENCY:
                    case XmlTRDEntityType.SUBDEPENDENCY:
                        result = UserService.ExistOrganization(code);
                        break;
                    case XmlTRDEntityType.SERIE:
                    case XmlTRDEntityType.SUBSERIE:
                        result = DocumentService.ExistCaseFolderType(code);
                        break;
                    case XmlTRDEntityType.DOCUMENTTYPE:
                        result = DocumentService.ExistDocumentType(code);
                        break;
                    default:
                        result = false;
                        break;
                }
            }

            return result;
        }

        public static Guid? GetEntityRefId(string code, string type)
        {
            Guid? result = Guid.Empty;

            XmlTRDEntityType opt;
            if (Enum.TryParse<XmlTRDEntityType>(type.ToUpper(), out opt))
            {
                switch (opt)
                {
                    case XmlTRDEntityType.SEDE:
                    case XmlTRDEntityType.DEPENDENCY:
                    case XmlTRDEntityType.SUBDEPENDENCY:
                        result = UserService.GetOrganization(code)?.Id;
                        break;
                    case XmlTRDEntityType.SERIE:
                    case XmlTRDEntityType.SUBSERIE:
                        result = DocumentService.GetCaseFolderType(code)?.Id;
                        break;
                    case XmlTRDEntityType.DOCUMENTTYPE:
                        result = DocumentService.GetDocumentType(code)?.Id;
                        break;
                    case XmlTRDEntityType.DOCUMENTTYPECOMPRESSED:
                        result = CompressService.GetDocumentTypeCompressed(code)?.Id;
                        break;
                    case XmlTRDEntityType.CASEFOLDERTYPECOMPRESSED:
                        result = CompressService.GetDocumentTypeCompressed(code)?.Id;
                        break;
                    default:
                        result = Guid.Empty;
                        break;
                }
            }

            return result;
        }

        private static List<XmlTRDEntitySerializer> _resultEntitiesTrd = new List<XmlTRDEntitySerializer>();
        public static List<XmlTRDEntitySerializer> TrdEntityOrderByParent(List<XmlTRDEntitySerializer> list)
        {
            _resultEntitiesTrd.Clear();

            var groupByParent = list.Select(x => new ResultEntitiesTrd
            {
                Parent = x,
                Children = list.Where(c => c.Parent == x.Code).ToList()
            }).ToList();

            var rootsWithChildren = groupByParent;
            var roots = rootsWithChildren.Where(x => string.IsNullOrEmpty(x.Parent.Parent) || rootsWithChildren.FirstOrDefault(c => c.Parent.Code == x.Parent.Parent) == null).ToList();

            foreach (var item in roots.OrderBy(x => string.IsNullOrEmpty(x.Parent.Parent) ? 0 : 1))
            {
                GetListEntity(item, rootsWithChildren);
            }

            return _resultEntitiesTrd;
        }

        private static void GetListEntity(ResultEntitiesTrd item, List<ResultEntitiesTrd> rootsWithChildren)
        {
            if (!_resultEntitiesTrd.Contains(item.Parent))
            {
                _resultEntitiesTrd.Add(item.Parent);
            }

            if (item.Children.Any())
            {
                foreach (var child in item.Children)
                {
                    var root = rootsWithChildren.FirstOrDefault(x => x.Parent.Code == child.Code);
                    if (root != null)
                    {
                        GetListEntity(root, rootsWithChildren);
                    }
                    else
                    {
                        _resultEntitiesTrd.Add(child);
                    }
                }
            }
        }

        public static void SaveFileTrd(XmlTRDRootSerializer obj, Guid versionId)
        {
            var trdVersion = TrdVersionService.GetTrdVersion(versionId);

            if (trdVersion != null)
            {
                if (obj != null)
                {
                    var trdVersionService = ServiceLocator.Current.GetInstance<ITrdVersionService>();

                    var dataText = SerializeObject(obj);

                    trdVersion.XmlTrd = dataText;
                    trdVersion.DateModified = DateTime.Now.ToUniversalTime();

                    trdVersionService.SaveOrUpdateTrdVersion(trdVersion);
                }
            }
        }

        private static string SerializeObject(XmlTRDRootSerializer toSerialize)
        {
            System.Xml.Serialization.XmlSerializer xmlSerializer = new System.Xml.Serialization.XmlSerializer(toSerialize.GetType());

            using (StringWriter textWriter = new StringWriter())
            {
                xmlSerializer.Serialize(textWriter, toSerialize);
                return textWriter.ToString();
            }
        }

        private static List<Trd> _resultEntitiesTrdDateBase = new List<Trd>();
        public static List<Trd> TrdEntityOrderByParent(List<Trd> list)
        {
            _resultEntitiesTrdDateBase.Clear();

            var groupByParent = list.Select(x => new ResultEntitiesTrdDateBase
            {
                Parent = x,
                Children = list.Where(c => c.ParentCode == x.Code).ToList()
            }).ToList();

            var rootsWithChildren = groupByParent.Where(x => x.Children.Any()).ToList();
            var roots = rootsWithChildren.Where(x => string.IsNullOrEmpty(x.Parent.ParentCode) || rootsWithChildren.FirstOrDefault(c => c.Parent.Code == x.Parent?.ParentCode) == null).ToList();

            foreach (var item in roots.OrderBy(x => string.IsNullOrEmpty(x.Parent?.ParentCode) ? 0 : 1))
            {
                GetListEntity(item, rootsWithChildren);
            }

            return _resultEntitiesTrdDateBase;
        }

        private static void GetListEntity(ResultEntitiesTrdDateBase item, List<ResultEntitiesTrdDateBase> rootsWithChildren)
        {
            if (!_resultEntitiesTrdDateBase.Contains(item.Parent))
            {
                _resultEntitiesTrdDateBase.Add(item.Parent);
            }

            if (item.Children.Any())
            {
                foreach (var child in item.Children)
                {
                    var root = rootsWithChildren.FirstOrDefault(x => x.Parent.Code == child.Code);
                    if (root != null)
                    {
                        GetListEntity(root, rootsWithChildren);
                    }
                    else
                    {
                        _resultEntitiesTrdDateBase.Add(child);
                    }
                }
            }
        }


        public static string XmlTRDEntityTreeRenderer(TrdVersion trdVersion)
        {
            return string.Empty;
        }

        private static void RenderLocations(string browserName, string liClass, string ulClass, string controller, string action, IEnumerable<Trd> locations, bool root, HtmlHelper htmlHelper, int level, bool print, bool showOnlyEnabled, StringBuilder sb)
        {
            if (locations == null)
            {
                return;
            }

            if (!locations.Any())
            {
                return;
            }

            sb.Append(root ? string.Format("<ul id='{0}' class='{1}'>", browserName, ulClass) : "<ul>");

            level++;
        }

        public static string GetControllerByEntityRef(string entity)
        {
            var result = string.Empty;

            switch (entity.ToLower())
            {
                case "casefoldertype":
                    result = "CasefolderTypes";
                    break;
                case "documenttype":
                    result = "DocumentTypes";
                    break;
                case "organization":
                    result = "Organizations";
                    break;
                case "casefoldertypecompressed":
                case "documenttypecompressed":
                    result = "Compress";
                    break;
            }

            return result;
        }

        public static string DeleteEstructureString(string input)
        {
            if (string.IsNullOrEmpty(input)) return string.Empty;

            // Reemplazar las entidades de salto de línea por un salto de línea real
            string resultado = input.Replace("&#13;", "").Replace("&#10;", "\n");

            // Eliminar otras entidades HTML
            resultado = Regex.Replace(resultado, @"&#\d+;", "");

            return resultado;
        }
    }

    public class ResultTRD
    {
        public bool State { get; set; }
        public string Errors { get; set; }
    }

    public class ResultEntitiesTrd
    {
        public XmlTRDEntitySerializer Parent { get; set; }
        public List<XmlTRDEntitySerializer> Children { get; set; }
    }

    public class ResultEntitiesTrdDateBase
    {
        public Trd Parent { get; set; }
        public List<Trd> Children { get; set; }
    }

    public enum XmlTRDEntityType
    {
        SEDE,
        DEPENDENCY,
        SUBDEPENDENCY,
        SERIE,
        SUBSERIE,
        DOCUMENTTYPE,
        DOCUMENTTYPECOMPRESSED,
        CASEFOLDERTYPECOMPRESSED
    }
}
