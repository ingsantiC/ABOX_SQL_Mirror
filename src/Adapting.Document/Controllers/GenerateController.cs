using Adapting.Common.Attributes;
using Adapting.Common.Util;
using Adapting.Core.ImporterLog;
using Adapting.Core.Membership;
using Adapting.Core.Metadata;
using Adapting.Core.Web.ActionFilters;
using Adapting.Core.Web.Controllers;
using Adapting.Core.Web.Extensions;
using Adapting.Document.Services;
using Adapting.Network.Models;
using Microsoft.Practices.ServiceLocation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Mvc;

namespace Adapting.Document.Controllers
{
    [Area("Document")]
    [ManagesEntity("Generate")]
    public class GenerateController: BaseController<GenerateModel>
    {
        private IUserService userServices;
        private IUserService UserServices { get { return this.userServices ?? (this.userServices = ServiceLocator.Current.GetInstance<IUserService>()); } }

        private IImporterLogService importlogServices;
        private IImporterLogService ImporterLogService { get { return this.importlogServices ?? (this.importlogServices = ServiceLocator.Current.GetInstance<IImporterLogService>()); } }
        public IDocumentService documentService { get; set; }

        private IDocumentService DocumentService { get { return this.documentService ?? (this.documentService = ServiceLocator.Current.GetInstance<IDocumentService>()); } }

        public ICustomFieldService customfieldservice { get; set; }


        private ICustomFieldService CustomFieldService { get { return this.customfieldservice ?? (this.customfieldservice = ServiceLocator.Current.GetInstance<ICustomFieldService>()); } }
        [RequiresPermission("")]
        [AcceptVerbs(HttpVerbs.Post)]
        [IsVisible]
        public JsonResult GetOrganizationsFilter(string orgCode, string organizationTypeRolelink = "")
        {
            var orgs = new List<object>();

            if (!string.IsNullOrEmpty(orgCode))
            {

                var orgType = new Guid();
                Guid.TryParse(organizationTypeRolelink, out orgType);

                if (orgType == null && orgType == Guid.Empty)
                {
                    orgs.AddRange(UserServices.FindAllEnableOrganizations().Where(x => x.Name.ToLower().Contains(orgCode.ToLower()) ||
                    x.Code.ToLower().StartsWith(orgCode.ToLower())).OrderBy((x => x.Name)).
                    Select(x => new { id = x.Id + "", name = x.Name, code = x.Code }));
                }
            }

            return Json(orgs);
        }

        public static List<SelectListItem> ClassList()
        {
            var documentService = ServiceLocator.Current.GetInstance<IDocumentService>();

            List<SelectListItem> classItems = new List<SelectListItem>();

            var items = documentService.GetClass().OrderBy(x => x.Code);

            foreach (var item in items)
            {
                classItems.Add(new SelectListItem { Value = item.Code, Text = item.Name });
            }

            return classItems;

        }
        [RequiresPermission("View")]
        [AcceptVerbs(HttpVerbs.Get)]
        [IsVisible]
        public ActionResult GenerateCode()
        {
            var model = new GenerateModel()
            {
                Dependencia = "",
                Codigos="",
                ImportId="",
                SelectClass="",
                Class = ClassList(),
                IsNotDowloads = false,
            };
            return View("Generate", model);
        }

        [RequiresPermission("View")]
        [AcceptVerbs(HttpVerbs.Post)]
        [IsVisible]
        public ActionResult GenerateCode(GenerateModel model)
        {
            if (!string.IsNullOrEmpty(model.ImportId))
            {
                string decodedString = HttpUtility.HtmlDecode(model.ImportId);
                // Convertir la cadena a UTF-8
                byte[] utf8Bytes = Encoding.UTF8.GetBytes(decodedString);
                model.ImportId = Encoding.UTF8.GetString(utf8Bytes);

                var IsExisted = ImporterLogService.GetImport(model.ImportId);
                if (IsExisted == null)
                {
                    if (!string.IsNullOrEmpty(model.SelectClass) && !string.IsNullOrEmpty(model.Dependencia) && !string.IsNullOrEmpty(model.Codigos))
                    {
                        
                        string Mode;
                        switch (model.SelectClass)
                        {
                            case "1":
                                Mode = "Out";
                                break;
                            case "2":
                                Mode = "In";
                                break;
                            default:
                                Mode = "Normal";
                                break;

                        };

                        try
                        {
                            if (int.Parse(model.Codigos) <= 300)
                            {
                                List<string> Codes = new List<string>();
                                List<int> UseCode = new List<int>();
                                var year = DateTime.Now.ToString("yyyy");
                                var digits = string.Empty;
                                var Dependencia = model.Dependencia.Split('.').First();
                                var Class = model.SelectClass;
                                string Consecutive = string.Empty;
                                var GetLastCode = documentService.GetDocumentCodeMultiple("Document", model.SelectClass, Mode, int.Parse(model.Codigos));
                                if (GetLastCode != null)
                                {
                                    Codes.AddRange(LoadCode(GetLastCode.Item1, GetLastCode.Item2));
                                    Codes = Except(Codes, UseCode).ToList();
                                    Consecutive = Codes.Aggregate("", (current, code) => current + ("," + code));
                                    ImporterLog importerLog = new ImporterLog()
                                    {
                                        Class = model.SelectClass,
                                        Dependency = model.Dependencia.Split('.').First(),
                                        DateModified = DateTime.Now,
                                        DateCreated = DateTime.Now,
                                        Year = DateTime.Now.Year,
                                        CodeUser = HttpContext.User.Identity.Name,
                                        ImportId = model.ImportId,
                                        NumeroMin = GetLastCode.Item1,
                                        NumeroMax = GetLastCode.Item2,
                                        Solicited = int.Parse(model.Codigos),
                                        StateImport = (int)StateImport.Generate,
                                        Consecutive = !string.IsNullOrEmpty(Consecutive) ? Consecutive.Trim(',') : string.Empty

                                    };
                                    model.IdNotVisible = ImporterLogService.SaveImport(importerLog).Id;
                                    model.IsNotDowloads = true;


                                }
                                else
                                {
                                    TempData[MessageType.Error] = this.Resource("Message, GenerateCodeNotFound");
                                    model.IsNotDowloads = false;
                                }
                            }
                            else
                            {
                                TempData[MessageType.Error] = this.Resource("Message, LimitCodeImport");
                                model.IsNotDowloads = false;
                            }
                            

                        }
                        catch (Exception e)
                        {
                            TempData[MessageType.Error] = this.Resource("Message, GenerateCodeError") + ": " + e.Message;
                            model.IsNotDowloads = false;
                        }

                    }
                    else
                    {
                        TempData[MessageType.Error] = this.Resource("Message, ImportExists");
                        model.IsNotDowloads = false;
                    }

                }
                else
                {
                    var url = HttpContext.Request.Url.ToString();
                    var NewUrl = url.Split('/');
                    NewUrl[NewUrl.Length - 2] = "Generate";
                    NewUrl[NewUrl.Length - 1] = "DownloadsCode";
                    var last = string.Empty;
                    foreach (var e in NewUrl)
                    {
                        last += string.Format($"{e}/");
                    }
                    TempData[MessageType.Error] = this.Resource("Message, ImportExists") +".     "+ $"<a href='{last.TrimEnd('/')}?ImportId={HttpUtility.UrlEncode(IsExisted.ImportId)}' target='_blank'>"+ this.Resource("Message, DownloadsCodeAgain") + "</a>";
                    model.IsNotDowloads = false;
                }
            }
            else
            {
                TempData[MessageType.Error] = this.Resource("Message, IdEmpty");
                model.IsNotDowloads = false;
            }
            model.Class = ClassList();
            return View("Generate", model);
        }
        public List<string> Except(List<string> va, List<int> vs)
        {
            List<string> retva = new List<string>();
            List<int> retvs = new List<int>();
            var min = 0;
            var max = 0;
            foreach (var x in va)
            {
                if (x.Contains('-'))
                {
                    var separate = x.Split('-');
                    for (var i = int.Parse(separate[0]); i <= int.Parse(separate[1]); i++)
                    {
                        retvs.Add(i);
                    }
                }
                else
                {
                    retvs.Add(int.Parse(x));
                }
            }
            retvs = retvs.Except(vs).ToList();
            var aux = string.Empty;
            var j = retvs.Count - 1;
            for (var i = 0; i <= j; i++)
            {
                
                if (min == 0)
                {
                    min = retvs[i];
                }
                try
                {
                    if ((retvs[i + 1] - retvs[i]) == 1)
                    {
                        max = retvs[i + 1];
                        aux = $"{min}-{max}";
                    }
                    else
                    {
                        if (!string.IsNullOrEmpty(aux))
                        {
                            retva.Add(aux);
                        }
                        else
                        {
                            retva.Add(retvs[i].ToString());
                        }



                        min = 0;
                        aux = string.Empty;
                    }
                }
                catch (Exception)
                {
                    if (!string.IsNullOrEmpty(aux))
                    {
                        retva.Add(aux);
                    }
                    else
                    {
                        retva.Add(retvs[i].ToString());
                    }
                    min = 0;
                    aux = string.Empty;
                }

            }

            return retva;
        }
        private List<string> LoadCode(int min, int max)
        {
            List<string> code = new List<string>();
            if ((max - min) > 1)
            {
                code.Add($"{min}-{max}");
            }
            else
            {
                for (var i = min; i <= max; i++)
                {
                    code.Add(i.ToString());
                }
            }

            return code;
        }
        ///<summary>Metodo para descarvgar los codigos generados a partir de una secuencia</summary> 
        ///<returns>Csv con el listado de codigos</returns>
        [RequiresPermission("View")]
        [AcceptVerbs(HttpVerbs.Post | HttpVerbs.Get)]
        [IsVisible]
        public System.Web.Mvc.FileResult DownloadsCode(string ImportId, string Id)
        {
            try
            {
                var Importer = !string.IsNullOrEmpty(Id) ? ImporterLogService.GetImport(Guid.Parse(Id)) : ImporterLogService.GetImport(ImportId);
                if (Importer != null)
                {
                    Importer.DateModified = DateTime.Now;
                    Importer.StateImport = (int)StateImport.Downloads;
                    ImporterLogService.SaveImport(Importer);
                    var buildcsv = BuildCsv(Importer.GetCodes);
                    
                    return File(new UTF8Encoding().GetBytes(buildcsv), "text/csv", $"{Importer.ImportId}.csv");
                }

            }
            catch (Exception)
            {
                return File(new UTF8Encoding().GetBytes(string.Empty), "text/csv", "EventLogs.csv");
            }

            return File(new UTF8Encoding().GetBytes(string.Empty), "text/csv", "EventLogs.csv");

        }

        internal string BuildCsv(List<String> listCod)
        {
            var sb = new StringBuilder();
            var header = "";
            var headCompleted = false;
            int count = 1;
            if (!headCompleted) header += "Order" + ";";
            if (!headCompleted) header += "Code" + ";";

            IList<string> headerMetadata = new List<string>();

            foreach (var item in listCod)
            {

                sb.Append(string.Join("", count + ";"));
                sb.Append(string.Join("", item + ";"));
                count++;

                const string valueMetadata = "";


                sb.Append(valueMetadata);

                sb.Append("\n");

                headCompleted = true;
            }

            foreach (var h in headerMetadata)
            {
                header += h + ";";
            }
            header += "\n";

            sb.Insert(0, header);

            return sb.ToString();
        }
        
        public Tuple<List<int>, int> ValidateGenerateCode(int Min, int Max, string Class, List<int> UseCode)
        {
            
            var Solicited = 0;
            for(var i=0; i <= (Max - Min); i++)
            {
                var Documents = documentService.FindAllDocuments().Where(x => x.DateCreated >= DateTime.Now.AddMinutes(-2));
                foreach (var code in Documents.Where(x => x.Code.Substring(x.Code.Length - 1, 1) == Class))
                {
                    if (int.Parse(code.Code.Substring(7, 6)) >= Min && int.Parse(code.Code.Substring(7, 6)) <= Max)
                    {
                        if(!UseCode.Contains(int.Parse(code.Code.Substring(7, 6))))
                        {
                            Solicited++;
                            UseCode.Add(int.Parse(code.Code.Substring(7, 6)));
                        }
                        
                    }
                }
            }
            
            return new Tuple<List<int>, int>(UseCode, Solicited);
        }
    }
}
