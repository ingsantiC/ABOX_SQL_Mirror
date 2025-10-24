using Microsoft.Practices.ServiceLocation;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Web.Mvc;

namespace Adapting.Document.Utils
{
    using Adapting.Core.Contents;
    using Adapting.Core.Metadata;
    using Adapting.Core.Web.Util;
    using Adapting.Document.Controllers;
    using Adapting.Document.Domain;
    using Adapting.Document.Services;
    using Adapting.Network.Web.Helpers;
    using System.Security.Cryptography;
    using System.Text.RegularExpressions;
    using static Adapting.Document.Controllers.CompressController;

    public static class Tools
    {
        private static IContentService contentsService { get; set; }
        private static IContentService ContentsService
        {
            get
            {
                return contentsService ??
                    (contentsService = ServiceLocator.Current.GetInstance<IContentService>());
            }
        }

        private static IDocumentService documentService { get; set; }
        private static IDocumentService DocumentService
        {
            get
            {
                return documentService ??
                    (documentService = ServiceLocator.Current.GetInstance<IDocumentService>());
            }
        }

        private static ICustomFieldService customFieldService { get; set; }
        private static ICustomFieldService CustomFieldService
        {
            get
            {
                return customFieldService ??
                    (customFieldService = ServiceLocator.Current.GetInstance<ICustomFieldService>());
            }
        }

        public static bool CheckHash(File file)
        {
            return file.Hash == ContentsService.CalculateFileHash(file);
        }

        public static DateTime? GetDateClassification(Guid documentId, Guid casefolderId)
        {
            var holder = DocumentService.GetCaseFolderHolderByDocumentAndCaseFolderById(documentId, casefolderId);

            if (holder != null)
            {
                return holder.DateClassification;
            }

            return null;
        }

        public static string GetIsReference(Guid documentId, Guid casefolderId)
        {
            var holder = DocumentService.GetCaseFolderHolderByDocumentAndCaseFolderById(documentId, casefolderId);

            if (holder != null)
            {
                return holder.IsReference ? "1" : "0";
            }

            return "0";
        }

        public static List<FoliationAnnexInServe> GetFileAnnxeInServer(Guid documentId)
        {
            var annexesServerFile = new List<FoliationAnnexInServe>();
            var doc = DocumentService.GetDocument(documentId);
            var controllerContext = new ControllerContext();
            var helper = GetNewHtmlHelper(controllerContext);

            if (doc != null)
            {
                var annexesServer = UpdateAnnexesInServer(doc);

                foreach (var obj in annexesServer)
                {
                    var server = obj.Value;

                    dynamic data = System.Web.Helpers.Json.Decode(!string.IsNullOrEmpty(server.Value.InfoRecord) ? server.Value.InfoRecord : "{}");
                    string record = string.Empty;

                    if (!string.IsNullOrEmpty(server.Value.Record))
                    {
                        record = GetHashString(server.Value.Record);
                    }

                    DateTime outDate = (new DateTime(1970, 1, 1)).AddMilliseconds(double.Parse(string.IsNullOrEmpty(data["date"]) ? "0" : data["date"]));

                    annexesServerFile.Add(new FoliationAnnexInServe
                    {
                        Name = $"{server.FieldName} ({server.Value.Name})",
                        Mark = record,
                        NDocs = Regex.Replace(Regex.Match(server.Value.InfoRecord != null ? server.Value.InfoRecord : "", @"noFile:\'(.+?)\'").Value, @"[noFile:']", ""),
                        Size = Regex.Replace(Regex.Match(server.Value.InfoRecord != null ? server.Value.InfoRecord : "", @"size:\'(.+?)\'").Value, @"[size:']", ""),
                        DateCreation = server.Value.DateCreation != new DateTime() ? server.Value.DateCreation.ToLocalTime().ToString() : "",
                        DateRecord = outDate.ToLocalTime().ToString(),
                        Code = obj.Key,
                        Format = obj.Key
                    });
                }
            }

            return annexesServerFile;
        }

        public static Dictionary<string, AnnexesInServer> UpdateAnnexesInServer(Document doc)
        {
            var annexesInServerList = new Dictionary<string, AnnexesInServer>();
            var controllerContext = new ControllerContext();
            var helper = GetNewHtmlHelper(controllerContext);

            var schemas = CustomFieldService.FindAllSchemas(doc.EntityType);
            foreach (var schema in schemas)
            {
                foreach (var field in schema.Fields.Where(x => x.Type == "AnnexesInServer"))
                {
                    var fieldValue = doc.GetFieldValue(field.Code);
                    if (!string.IsNullOrEmpty(fieldValue.Value))
                    {
                        var value = StringToObject(fieldValue.Value);
                    
                        var annexesInServer = new AnnexesInServer()
                        {
                            Value = value,
                            FieldName = field.Name.SingleString
                        };
                        annexesInServerList.Add(field.Code, annexesInServer);
                    }
                }
            }

            return annexesInServerList;
        }

        private static AnnexesInServerValue StringToObject(string text)
        {
            var jsonResult = new AnnexesInServerValue();
            if (string.IsNullOrEmpty(text)) return jsonResult;
            byte[] mybyte = Convert.FromBase64String(text);

            var value = Encoding.UTF8.GetString(mybyte);
            return JsonConvert.DeserializeObject<AnnexesInServerValue>(value);
        }

        public static HtmlHelper GetNewHtmlHelper(ControllerContext controllerContext)
        {
            TextWriter writer = new StringWriter();
            var helper =
                new HtmlHelper(
                    new ViewContext(controllerContext,
                        new WebFormView(controllerContext, "View"),
                        new ViewDataDictionary(), new TempDataDictionary(), writer), new ViewPage());

            return helper;
        }

        public static HtmlHelper GetHtmlHelper(Controller controller)
        {
            var viewContext = new ViewContext(controller.ControllerContext, new FakeView(), controller.ViewData, controller.TempData, TextWriter.Null);
            return new HtmlHelper(viewContext, new ViewPage());
        }

        public static byte[] GetHash(string inputString)
        {
            using (HashAlgorithm algorithm = SHA1.Create())
                return algorithm.ComputeHash(Encoding.UTF8.GetBytes(inputString));
        }

        public static string GetHashString(string inputString)
        {
            StringBuilder sb = new StringBuilder();
            foreach (byte b in GetHash(inputString))
                sb.Append(b.ToString("X2"));

            return sb.ToString();
        }
    }
}
