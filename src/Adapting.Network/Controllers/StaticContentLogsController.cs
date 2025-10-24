namespace Adapting.Network.Controllers
{
    using System.Collections.Generic;
    using System.Web.Mvc;
    using Common.Attributes;
    using Common.Interfaces;
    using Common.Util;
    using Core.Application;
    using Core.Contents;
    using Core.Web.ActionFilters;
    using Core.Web.ActionResults;
    using Core.Web.Controllers;
    using Core.Web.Extensions;
    using Core.Web.Models;
    using Core.Web.Settings;
    using Models.Contents;
    using Models.Portal;
    using Services;


    [Area("Network")]
    [ManagesEntity("StaticContentLog")]
    public class StaticContentLogsController : CommonController<StaticContentLog,int,UserStaticContentsStatsViewModel>
    {
        public IContentService ContentService { get; set; }
        public IAuditService AuditService { get; set; }
        public IApplicationService ApplicationService { get; set; }
        public ICoreSettings CoreSettings { get; set; }

        protected override void OnList(UserStaticContentsStatsViewModel model)
        {
            UpdateModel(model);

            model.ListInfo.SetDefaults("Date", true);

            model.PageInfo = new PageInfo
            {
                Title = string.Format("{0}: {1}", this.Resource("Core, RegisterUserContent"), model.Item.FullName),
                SubHeader = this.Resource("Core, RegisterUserContent")
            };

            model.Items = ContentService.GetContentsLogsByUser(model.Item);
        }

        protected override IViewFilter<StaticContentLog> BindFilter()
        {
            var filter = new UserStaticContentsFilter();

            UpdateModel(filter);

            filter.Modules = new Dictionary<string, string>();

            foreach (var module in ApplicationService.GetModules())
            {
                if (!filter.Modules.ContainsKey(module.Name) && CoreSettings.AllowedModules.Contains(module.Name))
                {
                    filter.Modules.Add(module.Name, this.Resource("Core, " + module.Name));
                }
            }

            return filter;
        }

        protected override IList<ListAction> GetButtonActions()
        {
            return new List<ListAction>();
        }

        protected override IList<ListAction> GetDropDownActions()
        {
            return new List<ListAction>();
        }

        protected override IList<RelatedActionsGroup> GetListRelatedActions(UserStaticContentsStatsViewModel model)
        {
            var actions = this.GetCommonListAction();

            var newcategoryAction = new RelatedAction(this.Resource("Core, ResetStats"),
                                                      Url.Action("ResetStats", "StaticContentLogs", new { }), string.Empty,
                                                      "resetStats");

            actions.Add(newcategoryAction);

            return new List<RelatedActionsGroup> { new RelatedActionsGroup { RelatedActions = actions, Title = this.Resource("Core, Actions") } };
        }

        protected override IList<RelatedAction> GetListRightTabs(UserStaticContentsStatsViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override IList<RelatedAction> GetListLeftTabs(UserStaticContentsStatsViewModel model)
        {
            return new List<RelatedAction>();
        }


        [RequiresPermission("Delete")]
        public ActionResult ResetStats(StatsResetViewModel model)
        {
            return View("ResetStats", model);
        }

        [RequiresPermission("Delete")]
        public ActionResult DeleteStats(StatsResetViewModel model)
        {
            model.Validate(this);

            if (ModelState.IsValid)
            {
                AuditService.DeleteStaticContentLogByUserAndInitDateAndEndDate(model.User,model.StartDate, model.EndDate);

                TempData[MessageType.Success] = this.Resource("Messages, OKDelete");

                return RedirectToAction("List",new {id=model.User.Id});
            }

            TempData[MessageType.Error] = this.Resource("Messages, WrongDatas");

            return View("ResetStats", model);
        }


        protected override ActionResult GetListResult(UserStaticContentsStatsViewModel model)
        {
            if (model.ListInfo.Format == ListFormat.Csv)
            {

                var excludedCsvProperties = new List<string> { "Id" };

                return new CsvResult(model.Items, excludedCsvProperties);
            }
            else if (model.ListInfo.Format == ListFormat.Xml)
            {

                var excludedXmlProperties = new List<string> { "Id" };

                return new XmlResult<StaticContentLog>(model.Items, excludedXmlProperties);
            }
            else if (model.ListInfo.Format == ListFormat.Pdf)
            {

                var properties = new Dictionary<string, string>
                                         {
                                             {"StaticContent", this.Resource("Core, Content")},
                                             {"Date", this.Resource("Core, Date")},
                                             {"Ip", "Ip"},
                                         };

                return new PdfResult(model.Items, "Listado de estadísticas", properties);
            }
            else if (model.ListInfo.Format == ListFormat.Print)
            {
                var printProperties = new Dictionary<string, string>
                                            {
                                                {"StaticContent", this.Resource("Core, Content")},
                                                {"Date", this.Resource("Core, date")},
                                                {"Ip",  "Ip"},
                                            };

                return new PrintPreviewResult(model.Items, "Listado de estadísticas", printProperties);
            }
            else
            {
                //Para ningun caso
            }

            return View("List", model);
        }
    }
}
