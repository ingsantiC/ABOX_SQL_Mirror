namespace Adapting.Network.Controllers
{
    using System.Collections.Generic;
    using System.Web.Mvc;    
    using Common.Util;
    using Core.Contents;    
    using Core.Web.ActionFilters;
    using Core.Web.Controllers;
    using Core.Web.Extensions;
    using Core.Web.Models;
    using Core.Web.Settings;
    using Models;
    
    [Area("Network")]
    public class ContentsCollectorController : BaseController<ContentsCollectorModel>
    {
        public static string CollectorName = "ContentsCollector";
        public ISessionContainer SessionContainer { get; set; }


        [RequiresPermission("")]
        public ActionResult SelectContents(ContentsCollectorModel model)
        {

            model.Validate(this);

            if (this.ModelState.IsValid)
            {
                var contentsCollector = new ContentsCollector(model.SourceController, model.SourceArea, model.SourceAction, model.ConfirmationAction);

                contentsCollector.SourceEntity = model.SourceContent as IHasRelatedContents;

                this.SessionContainer.SetValue(CollectorName, contentsCollector);


                TempData[MessageType.Success] = this.Resource("Messages, NewOK");

                return Redirect(model.TargetUrl);

            }

            TempData[MessageType.Error] = this.Resource("Messages, WrongDatas");

            return View("Error", model);
        }



        [RequiresPermission("")]
        public ActionResult AddContent(ContentsCollectorModel model)
        {

            return Redirect(model.TargetUrl);
        }

        [RequiresPermission("")]
        public ActionResult AddContents(ContentsCollectorModel model)
        {
            var contentsCollector = this.SessionContainer.GetValue<ContentsCollector>(CollectorName);

            if (contentsCollector == null)
            {
                TempData[MessageType.Error] = this.Resource("Core, NoContentCollectorCreated");

                return View("Error", model);
            }


            var contentsAdded = 0;

            if (model.Items != null)
            {
                foreach (var content in model.Items)
                {
                    if (!contentsCollector.Contains(content))
                    {
                        contentsCollector.AddContent(content);

                        contentsAdded++;
                    }
                }

                TempData[MessageType.Success] = this.Resource("Core, ContentsAddSuccess", contentsAdded);
            }

            return Redirect(model.TargetUrl);
        }

        [RequiresPermission("")]
        public ActionResult RemoveContent(ContentsCollectorModel model)
        {
            return Redirect(model.TargetUrl);
        }

        [RequiresPermission("")]
        public ActionResult RemoveContents(ContentsCollectorModel model)
        {
            var contentsCollector = this.SessionContainer.GetValue<ContentsCollector>(CollectorName);

            if (contentsCollector == null)
            {
                TempData[MessageType.Error] = this.Resource("Core, NoContentCollectorCreated");

                return View("Error", model);
            }

            var contentsRemoved = 0;

            if (model.Items != null)
            {
                foreach (var content in model.Items)
                {
                    if (contentsCollector.Contains(content))
                    {
                        contentsCollector.RemoveContent(content);

                        contentsRemoved++;
                    }
                }

                TempData[MessageType.Success] = this.Resource("Core, ContentsRemovedSuccess", contentsRemoved);
            }

            return Redirect(model.TargetUrl);
        }

        [RequiresPermission("")]
        public ActionResult Show(ContentsCollectorModel model)
        {
            
            var contentsCollector = this.SessionContainer.GetValue<ContentsCollector>(CollectorName);

            if (contentsCollector != null)
            {
                model.ContentsCollector = contentsCollector;

                return View("Show", model);
            }

            return Content(string.Empty);
        }

        [RequiresPermission("")]
        public ActionResult Summary(ContentsCollectorModel model, ListInfo listInfo)
        {
            var contentsCollector = this.SessionContainer.GetValue<ContentsCollector>(CollectorName);

            model.ListInfo = listInfo;

            if (contentsCollector == null)
            {
                TempData[MessageType.Error] = this.Resource("Core, NoContentCollectorCreated");

                return View("Error", model);
            }

            model.ContentsCollector = contentsCollector;

            model.ButtonActions = new List<ListAction>()
                                      {
                                          new ListAction("RemoveContents", this.Resource("Core, Remove"), new { Controller = "ContentsCollector", Area = "Network", TargetUrl = Url.Action("Summary") })
                                      };

            model.DropDownActions = new List<ListAction>();


            model.RelatedActions = new List<RelatedActionsGroup>();

            var actionsGroup = new RelatedActionsGroup() { Title = this.Resource("Core, Actions") };

            actionsGroup.RelatedActions = new List<RelatedAction>();

            var continueAction = new RelatedAction(this.Resource("Core, Back"), model.TargetUrl, string.Empty);
            actionsGroup.RelatedActions.Add(continueAction);

            model.RelatedActions.Add(actionsGroup);

            TempData[MessageType.Info] = this.Resource("Messages, ContentsCollectorSummaryMessage", model.ContentsCollector.SourceEntity.Name);

            model.PageInfo = new PageInfo(){Title = this.Resource("Core, ContentsCollector") + "," + this.Resource("")};
            return View("Summary", model);
        }

        [RequiresPermission("")]
        public ActionResult Clear(ContentsCollectorModel model)
        {
            var contentsCollector = this.SessionContainer.GetValue<ContentsCollector>(CollectorName);

            if (contentsCollector == null)
            {
                TempData[MessageType.Error] = this.Resource("Core, NoContentCollectorCreated");

                return View("Error", model);
            }

            this.SessionContainer.SetValue(CollectorName,null);

            return Redirect(model.TargetUrl);
        }
    }
}
