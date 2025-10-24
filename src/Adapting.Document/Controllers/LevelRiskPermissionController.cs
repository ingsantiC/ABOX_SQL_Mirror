using Adapting.Common.Attributes;
using Adapting.Common.Util;
using Adapting.Core.Contents;
using Adapting.Core.Membership;
using Adapting.Core.Metadata;
using Adapting.Core.Web.ActionFilters;
using Adapting.Core.Web.Controllers;
using Adapting.Document.Services;
using Adapting.Network.Models;
using Microsoft.Practices.ServiceLocation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web.Mvc;

namespace Adapting.Document.Controllers
{
    [Area("Document")]
    [ManagesEntity("LevelRiskPermission")]
    public class LevelRiskPermissionController : BaseController<LevelRiskPermissionViewModel>
    {
        public IDocumentService DocumentService { get; set; }
        public IContentService ContentService { get; set; }
        public IAuthorizationService authorizationService { get; set; }


        private static ICustomFieldService customFieldService;
        private static ICustomFieldService CustomFieldService { get { return customFieldService ?? (customFieldService = ServiceLocator.Current.GetInstance<ICustomFieldService>()); } }
        [RequiresPermission("")]
        [AcceptVerbs("POST", "GET")]
        public ActionResult IsAssignPermission(LevelRiskPermissionViewModel model)
        {
            try
            {
                DateTime.TryParse("", out DateTime TimeZero);
                var StaticContent = ContentService.GetContent(model.Id);
                if (StaticContent != null)
                {
                    if (model.RiskLevelInformation.Equals("0"))
                    {
                        
                        if (StaticContent.IsAssingPermission)
                        {
                            StaticContent.IsAssingPermission = false;
                            StaticContent.IsExecutePermission = false;
                            StaticContent.RiskLevelInformation = "0";
                            StaticContent.MotiveRiskInformation = "";
                            StaticContent.ExpiryDateRiskInformation = "";
                            ContentService.SaveContent(StaticContent);
                            TempData[MessageType.Success] = "Se ha reiniciado el Nivel por motivo de un problema encontrado";
                        }
                        else
                        {
                            TempData[MessageType.Error] = "Debe Seleccionar un Nivel de Permisos";
                        }

                        return Redirect(HttpContext.Request.UrlReferrer.ToString());
                    }
                    try
                    {
                        var IsInt = int.Parse(model.expirydaterisk_reserved);
                    }
                    catch (Exception)
                    {
                        if (!string.IsNullOrEmpty(model.expirydaterisk_reserved))
                        {
                            TempData[MessageType.Error] = "El Nivel reservado espera un numero para los años de reserva";
                            return Redirect(HttpContext.Request.UrlReferrer.ToString());
                        }
                        else
                        {
                            model.expirydaterisk_reserved = "";
                        }
                    }
                    if (StaticContent.IsAssingPermission)
                    {
                        if (StaticContent.IsExecutePermission)
                        {
                            var IsSuccefuly = authorizationService.QuitRisKPermission(StaticContent).Split(',');
                            if (bool.Parse(IsSuccefuly[0]))
                            {
                                StaticContent.IsExecutePermission = false;
                                ContentService.SaveContent(StaticContent);
                                TempData[MessageType.Success] = "Se han Eliminado los Permisos Correctamente";
                            }
                            else
                            {
                                TempData[MessageType.Error] = "se Presento un problema al Eliminar los Permisos";
                            }
                        }
                        else
                        {
                            StaticContent.IsAssingPermission = false;
                            StaticContent.IsExecutePermission = false;
                            StaticContent.RiskLevelInformation = "0";
                            StaticContent.MotiveRiskInformation = "";
                            StaticContent.ExpiryDateRiskInformation = "";
                            ContentService.SaveContent(StaticContent);
                            TempData[MessageType.Success] = "Se ha reiniciado el Nivel Correctamente";
                        }
                    }
                    else
                    {
                        if (model.RiskLevelInformation.Equals("0"))
                        {
                            var IsSuccefuly = authorizationService.QuitRisKPermission(StaticContent);
                        }
                        DateTime.TryParse(model.ExpiryDateRiskInformation, out DateTime Expire);
                        {
                            if (!(Expire == TimeZero))
                            {
                                if (Expire < DateTime.Now)
                                {
                                    TempData[MessageType.Error] = "La fecha de expiracion de permisos no puede ser menor o igual a la fecha de hoy, si desea permisos permanente deje el campo en blanco";
                                    return Redirect(HttpContext.Request.UrlReferrer.ToString());
                                }
                            }
                        }
                        StaticContent.IsAssingPermission = true;
                        StaticContent.RiskLevelInformation = model.RiskLevelInformation;
                        StaticContent.MotiveRiskInformation = model.expirydaterisk_reserved + "ß" + model.MotiveRiskInformation;
                        StaticContent.ExpiryDateRiskInformation = model.ExpiryDateRiskInformation;
                        TempData[MessageType.Success] = "Se han asignado los permisos correctamente, Ejecute la asignacion para propagar";
                    }
                    ContentService.SaveContent(StaticContent);
                }
            }
            catch (Exception e)
            {
                TempData[MessageType.Error] = "Se ha presentado un error al Assignar los permiso " + e.Message;
            }
            return Redirect(HttpContext.Request.UrlReferrer.ToString());
        }
        [RequiresPermission("")]
        [HttpPost]
        [ValidateInput(true)]
        public ActionResult AssignPermission(string Id, string IsInheritChecks)
        {
            var ResultAssign = authorizationService.AssignRiskPermission(ContentService.GetContent(new Guid(Id)), bool.Parse(IsInheritChecks));
            var Separator = ResultAssign.Split(',');
            if (bool.Parse(Separator[0]))
            {
                TempData[MessageType.Success] = Separator[1];
                return Json(Separator[1]);
            }
            else
            {
                TempData[MessageType.Error] = Separator[1];
                return Json(Separator[1]);
            }
        }
        [RequiresPermission("")]
        [HttpPost]
        [ValidateInput(true)]
        public ActionResult InheritLevelRisk(string Id)
        {
            StaticContent Static = ContentService.GetContent(new Guid(Id));
            if (Static != null)
            {
                StaticContent StaticParent = ContentService.GetContent(Static.Parent.Id);
                if (StaticParent != null)
                {
                    if (StaticParent.IsAssingPermission)
                    {
                        Static.IsAssingPermission = StaticParent.IsAssingPermission;
                        Static.RiskLevelInformation = StaticParent.RiskLevelInformation;
                        Static.MotiveRiskInformation = StaticParent.MotiveRiskInformation;
                        Static.ExpiryDateRiskInformation = StaticParent.ExpiryDateRiskInformation;
                        if (StaticParent.IsExecutePermission)
                        {
                            Static = ContentService.InheritPermissionsStaticContent(Static);
                            authorizationService.RebuildPermissionCache(Static, true);
                            Static.IsExecutePermission = true;
                            ContentService.SaveContent(Static);
                            TempData[MessageType.Success] = "Se ha heredado y aplicado el nivel de riesgo ";
                            return Json("True");
                        }
                        else
                        {
                            ContentService.SaveContent(Static);
                            TempData[MessageType.Success] = "Se ha heredado y asignado el nivel de riesgo ";
                            return Json("True");
                        }
                    }
                    else
                    {
                        TempData[MessageType.Error] = "El padre no tiene un nivel de riesgo asignado";
                        return Json("True");
                    }

                }
            }
            return Json("False");
        }
        [RequiresPermission("")]
        [HttpPost]
        [ValidateInput(true)]
        public ActionResult GetColorAssignPermissions(string Code)
        {

            var Static = ContentService.GetContentByCode(Code);
            var EntityName = Static.GetType().Name;
            bool Reload = false;
            DateTime.TryParse(Static.ExpiryDateRiskInformation, out DateTime ExpiryRisk);
            DateTime.TryParse("", out DateTime TimeZero);
            if (!(ExpiryRisk == TimeZero))
            {
                if (ExpiryRisk <= DateTime.Now)
                {
                    if (Static.IsExecutePermission)
                    {
                        var IsSuccefuly = authorizationService.QuitRisKPermission(Static).Split(',');
                        if (bool.Parse(IsSuccefuly[0]))
                        {
                            Reload = true;
                            Static.IsExecutePermission = false;
                            ContentService.SaveContent(Static);
                            TempData[MessageType.Warning] = "La fecha de permisos por nivel de riesgo ha expirado, se ha reiniciado los permisos, modifiquelo para poder aplicarlo";
                        }
                        else
                        {
                            TempData[MessageType.Error] = "se Presento un problema al Eliminar los Permisos, La fecha de permisos por nivel de riesgo ha expirado";
                        }
                    }
                    else
                    {
                        TempData[MessageType.Warning] = "La fecha de permisos por nivel de riesgo ha expirado modifiquelo si desea aplicarlo";
                    }
                }
            }
            return Json(authorizationService.GetAssignPermissionsColor(Static) + "," + Reload);

        }
        [RequiresPermission("View")]
        [RequiresPermission("Edit")]
        [RequiresPermission("Delete")]
        [RequiresPermission("New")]
        [HttpPost]
        public ActionResult Step()
        {
            return Json("");
        }
    }
}
