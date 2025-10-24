using Adapting.Common.Attributes;
using Adapting.Common.Util;
using Adapting.Core.Contents;
using Adapting.Core.ImporterLog;
using Adapting.Core.Web.ActionFilters;
using Adapting.Core.Web.Controllers;
using Adapting.CustomAmerica.Domain;
using Adapting.CustomAmerica.Models;
using Microsoft.Practices.ServiceLocation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web.Mvc;

namespace Adapting.CustomAmerica.Controllers
{
    [ManagesEntity("ConsecutiveNotFiledSearch")]
    [Area("ConsecutiveNotFiledSearch")]
    public class ConsecutiveNotFiledSearchController : BaseController<ConsecutiveNotFiledSearchModel>
    {
        #region Services
        private IImporterLogService importlogServices;
        private IImporterLogService ImporterLogService { get { return this.importlogServices ?? (this.importlogServices = ServiceLocator.Current.GetInstance<IImporterLogService>()); } }

        private IContentService contentService;
        private IContentService ContentService { get { return this.contentService ?? (this.contentService = ServiceLocator.Current.GetInstance<IContentService>()); } }

        #endregion


        [IsVisible]
        [RequiresPermission("View")]
        [AcceptVerbs("GET", "POST")]
        public ActionResult GetConsecutiveNotFiledDocument(ConsecutiveNotFiledSearchModel model)
        {
            model.Items = new List<ConsecutiveResult>();

            if(string.IsNullOrEmpty(model.ImportId) && model.MinimumCreationDate == null && model.MaximumCreationDate == null)
            {
                model.IsValid = false;
                return View("ConsecutiveNotFiled", model);
            }

            var importLogs = ImporterLogService.FindAllImportsIQueryable();

            if (model.MinimumCreationDate != null && model.MaximumCreationDate != null)
            {
                var n = model.MaximumCreationDate.Value.Subtract(model.MinimumCreationDate.Value);
                if (n.TotalDays >= 60.0)
                {
                    TempData[MessageType.Error] = "Rango de fechas superior a 2 meses";
                    return View("ConsecutiveNotFiled", model);
                }
                else
                {
                    importLogs = importLogs.Where(x => x.DateCreated >= model.MinimumCreationDate && x.DateCreated <= model.MaximumCreationDate);
                }
            }
            else if (model.MinimumCreationDate != null && model.MaximumCreationDate == null)
            {
                // SI NO ENVIAN FECHA MAXIMA LA CALCULAMOS MEDIANTE EL RANGO DE 2 MESES
                model.MaximumCreationDate = model.MinimumCreationDate.Value.AddMonths(2).AddHours(23).AddMinutes(59);

                importLogs = importLogs.Where(x => x.DateCreated >= model.MinimumCreationDate && x.DateCreated <= model.MaximumCreationDate);
            }
            else if (model.MinimumCreationDate == null && model.MaximumCreationDate != null)
            {
                // SI NO ENVIAN FECHA MIMIMA LA CALCULAMOS MEDIANTE EL RANGO DE 2 MESES
                model.MinimumCreationDate = model.MaximumCreationDate.Value.AddMonths(-2);
                importLogs = importLogs.Where(x => x.DateCreated >= model.MinimumCreationDate && x.DateCreated <= model.MaximumCreationDate);
            }

            if (!string.IsNullOrEmpty(model.ImportId))
            {
                importLogs = importLogs.Where(x => x.ImportId.ToLower() == model.ImportId.ToLower());
            }

            var listConcecutives = new List<ConsecutiveResult>();
            foreach (var item in importLogs)
            {
                var concecutives = GetConsecutiveImporterLog(item);

                if (concecutives.Any())
                {
                    listConcecutives.AddRange(concecutives);
                }
            }

            bool isExceededLimit = false;

            if (listConcecutives.Count > 2000)
            {
                listConcecutives = listConcecutives.OrderByDescending(x => x.DateCreated).ToList();
                while (listConcecutives.Count > 2000)
                {
                    isExceededLimit = true;

                    var lastRegister = listConcecutives.FirstOrDefault();
                    if(lastRegister != null && !string.IsNullOrEmpty(lastRegister.ImportId))
                    {
                        listConcecutives = listConcecutives.Where(x => x.ImportId != lastRegister.ImportId).ToList();
                    }
                    else
                    {
                        TempData[MessageType.Error] = "Se presento un error, volverlo a intentar mas tarde";
                        listConcecutives = new List<ConsecutiveResult>();
                        break;
                    }
                }

            }

            var consecutivesNotFiled = GetConsecutivesNotFiled(listConcecutives);
            if (consecutivesNotFiled != null && consecutivesNotFiled.Any())
            {
                model.Items = model.Items.Concat(consecutivesNotFiled);

                model.Items = model.Items.OrderByDescending(x => x.DateCreated);
            }

            if(isExceededLimit)
            {
                var l = model.Items.FirstOrDefault();
                TempData[MessageType.Info] = $"Su búsqueda supero los 2000 registros, se recomienda realizar un búsqueda con rangos no tan amplio. \n Búsqueda sugerida: Fecha de: {l?.DateCreated} hasta: {model.MaximumCreationDate}";
            }

            model.IsValid = model.Items.Count() > 0;

            return View("ConsecutiveNotFiled", model);
        }

        private List<ConsecutiveResult> GetConsecutivesNotFiled(List<ConsecutiveResult> concecutives)
        {
            try
            {
                var st = ContentService.FindAllContentsQueryOver();

                var stcodes = st.AndRestrictionOn(x => x.Code).IsIn(concecutives.Select(c => c.Code).ToArray()).Select(x => x.Code, x => x.Id).List<object[]>().Select(properties => new { code = properties[0] });

                var consecutivesNotFiled = new List<ConsecutiveResult>();

                foreach (var item in concecutives)
                {
                    if (!stcodes.Any(x => x.code.Equals(item.Code)))
                    {
                        consecutivesNotFiled.Add(item);
                    }
                }

                return consecutivesNotFiled;
            }
            catch(Exception e)
            {
                return null;
            }
        }

        private List<ConsecutiveResult> GetConsecutiveImporterLog(ImporterLog importerLog)
        {
            if(importerLog == null) return new List<ConsecutiveResult>();

            var list = new List<ConsecutiveResult>();
            var importerId = importerLog.ImportId;
            var dateCreated = importerLog.DateCreated;
            var codeuser = importerLog.CodeUser;
            foreach (string item in importerLog.GetCodes)
            {
                list.Add(new ConsecutiveResult { Code = item, CodeUser = codeuser, ImportId = importerId, DateCreated = dateCreated });
            }
            
            return list;
        }
    }
}
