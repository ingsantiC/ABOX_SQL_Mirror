namespace Adapting.Network.Controllers
{
    using System;
    using System.Collections.Generic;
    using Common.Attributes;
    using Common.Exceptions;
    using Common.Interfaces;
    using Common.Util;
    using Core.Banners;
    using Core.Web.ActionFilters;
    using Core.Web.Controllers;
    using Core.Web.Extensions;
    using Core.Web.Models;
    using Models;

    [ManagesEntity("Banner")]
    [Area("Network")]
    public class BannerFilesController : CommonController<BannerFile, Guid, BannerFileListViewModel, BannerFileFormViewModel>
    {

        public IBannerService BannerService { get; set; }

        /// <summary>
        /// Llamado dentro de la acción List. Debe completarse porque aquí se carga la información en los
        /// listados para luego aplicar los filtros.
        /// </summary>
        /// <param name="model">The model.</param>
        protected override void OnList(BannerFileListViewModel model)
        {

            model.ListInfo.SetDefaults("Title", false);
            var listinfo = model.ListInfo;

            this.UpdateModel(model);

            model.ListInfo = listinfo;

            model.Items = BannerService.FindAllBannerFiles(model.Banner);
        }

        /// <summary>
        /// Carga los datos del filtro a partir de lo que se recoge en el formulario de filtro.
        /// </summary>
        /// <returns>Devuelve el filtro para aplicar o null si no hay filtro.</returns>
        protected override IViewFilter<BannerFile> BindFilter()
        {
            return null;
        }


        /// <summary>
        /// Obtiene las acciones de los botones de la lista.
        /// </summary>
        /// <returns>Listado de acciones múltiples.</returns>
        protected override IList<ListAction> GetButtonActions()
        {
            return new List<ListAction>
                       {
                           new ListAction("MultipleDelete", this.Resource("Core, Delete"), this.Resource("Core, AlertDelete"))
                       };
        }

        /// <summary>
        /// Obtiene los elementos del combo de acciones de la lista.
        /// </summary>
        /// <returns>Listado de acciones múltiples.</returns>
        protected override IList<ListAction> GetDropDownActions()
        {
            return new List<ListAction>();
        }

        /// <summary>
        /// Establece las pestañas de la derecha de un listado
        /// </summary>
        protected override IList<RelatedAction> GetListRightTabs(BannerFileListViewModel model)
        {
            if (model.Banner == null)
            {
                return new List<RelatedAction>();
            }

            return new List<RelatedAction>
                       {
                            new RelatedAction(this.Resource("Core, Banners"), this.Url.Action("List","BannerFiles",new {Id=model.Banner.Id}),new {Class="tabgrande selected"},string.Empty)
                       };
        }

        /// <summary>
        /// Establece las pestañas de la izquierda de un listado
        /// </summary>
        protected override IList<RelatedAction> GetListLeftTabs(BannerFileListViewModel model)
        {
            if (model.Banner == null)
            {
                return new List<RelatedAction>();
            }

            return new List<RelatedAction>
                       {
                            new RelatedAction(this.Resource("Core, BasicData"), this.Url.Action("Show","Banners",new {Id=model.Banner.Id}),new {Class="tabgrande"},string.Empty)
                       };
        }

        /// <summary>
        /// Carga el item con los datos básicos especificados.
        /// </summary>
        /// <param name="model">The model. Debería tener por lo menos el Id establecido.</param>
        /// <returns>Una objeto del tipo de la entidad manejada.</returns>
        protected override BannerFile LoadItem(BannerFileFormViewModel model)
        {
            return this.BannerService.GetBannerFile(model.Id);
        }

        /// <summary>
        /// Carga los datos necesarios para mostrar el formulario de vista o edición.
        /// </summary>
        /// <param name="model">El modelo a completar.</param>
        protected override void LoadFormModelData(BannerFileFormViewModel model)
        {

        }

        /// <summary>
        /// Llamado dentro de la acción New. En general puede estar en blanco salvo que se necesite
        /// precargar datos del elemento específicos como valores por defecto.
        /// </summary>
        /// <param name="model">El modelo nuevo.</param>
        protected override void OnNew(BannerFileFormViewModel model)
        {
            this.UpdateModel(model);
        }

        /// <summary>
        /// Llamado dentro de la acción Edit. En general puede estar en blanco salvo que haya que realizar
        /// alguna operación específica al editar una entidad.
        /// </summary>
        /// <param name="model">El modelo a editar.</param>
        protected override void OnEdit(BannerFileFormViewModel model)
        {
            if (model.Banner == null)
            {
                model.Banner = model.Item.Banner;
            }
        }

        /// <summary>
        /// Llamado dentro de la acción Save. No debe dejarse en blanco ya que es el único punto donde se
        /// puede persistir el objeto creado/editado. Generalmente contendrá una llamada al servicio para
        /// hacer un Save de la entidad, como mínimo.
        /// </summary>
        /// <param name="model">El modelo cargado.</param>
        /// <param name="item">La entidad a guardar.</param>
        protected override void OnSave(BannerFileFormViewModel model, BannerFile item)
        {
            this.BannerService.SaveBannerFile(item);

        }

        /// <summary>
        /// Llamado dentro de la acción Delete. No debe dejarse en blanco y contendrá los métodos específicos
        /// para eliminar la entidad indicada, típicamente una llamada al método Delete del servicio.
        /// </summary>
        /// <param name="model">El modelo cargado.</param>
        /// <param name="item">La entidad a eliminar.</param>
        protected override void OnDelete(BannerFileFormViewModel model, BannerFile item)
        {

            try
            {
                this.BannerService.DeleteBannerFile(item);

                TempData[MessageType.Success] = this.Resource("Core, DeleteSuccess");
            }
            catch (OperationNotPossibleException ex)
            {
                TempData[MessageType.Error] = ex.Message;
            }


        }

        protected override bool OnMultipleDelete(BannerFileListViewModel model, ref string message, ref string messageType)
        {
            var error = false;
            foreach (var item in model.Items)
            {
                try
                {
                    this.BannerService.DeleteBannerFile(item);
                }
                catch (OperationNotPossibleException ex)
                {
                    message += ex.Message + "<br />";
                    error = true;
                }
            }

            return error;
        }

        /// <summary>
        /// Llamado dentro de la acción Show. Puede dejarse en blanco si no hay nada especial que cargar
        /// a la hora de mostrar la entidad.
        /// </summary>
        /// <param name="model">The model.</param>
        protected override void OnShow(BannerFileFormViewModel model)
        {

        }

        /// <summary>
        /// Obtiene las acciones que aparecen al pie del formulario.
        /// </summary>
        /// <param name="model">El modelo, para recoger el Id.</param>
        /// <returns>Listado de acciones.</returns>
        protected override IList<ListAction> GetFormActions(BannerFileFormViewModel model)
        {
            var actions = new List<ListAction>();
            if (AuthorizationService.CheckAccess(HttpContext.User, new[] { "BannerFiles_Edit" }))
            {
                actions.Add(new ListAction("Edit", this.Resource("Core, Edit"), new { Id = model.Item.Id }));
            }

            if (AuthorizationService.CheckAccess(HttpContext.User, new[] { "BannerFiles_Delete" }))
            {
                actions.Add(new ListAction("Delete", this.Resource("Core, Delete"), this.Resource("Core, AlertDelete"),
                                           new { Id = model.Item.Id, banner = model.Item.Banner != null ? model.Item.Banner.Id : Guid.Empty }));
            }
            return actions;
        }

        /// <summary>
        /// Obtiene la accion de cancelar del formulario.
        /// </summary>
        /// <returns>Acción de cancelar.</returns>
        protected override ListAction GetCancelAction(BannerFileFormViewModel model)
        {
            return model.Item != null && model.Item.Banner != null ? new ListAction("List", this.Resource("Core, Cancel"), new { banner = model.Item.Banner.Id, controller = "BannerFiles", area = "Network" }) : new ListAction("List", this.Resource("Core, Cancel"), new { controller = "BannerFiles", area = "Network" });
        }

        /// <summary>
        /// Establece las pestañas de la derecha de una ficha
        /// </summary>
        protected override IList<RelatedAction> GetFormRightTabs(BannerFileFormViewModel model)
        {
            return new List<RelatedAction>();
        }

        /// <summary>
        /// Establece las pestañas de la izquierda de una ficha
        /// </summary>
        protected override IList<RelatedAction> GetFormLeftTabs(BannerFileFormViewModel model)
        {
            return new List<RelatedAction>
                       {
                            new RelatedAction(this.Resource("Core, BasicData"), this.Url.Action("Show","BannerFiles",new {Id=model.Item.Id}),new {Class="tabgrande selected"},string.Empty)
                       }; ;
        }

        /// <summary>
        /// Obtiene las acciones relacionadas con la entidad.
        /// </summary>
        /// <returns>Listado de acciones relacionadas.</returns>
        protected override IList<RelatedActionsGroup> GetFormRelatedActions(BannerFileFormViewModel model)
        {
            return new List<RelatedActionsGroup>();
        }
    }
}
