<%@ Import Namespace="Adapting.Archivo.Domain" %>
<%@ Import Namespace="Adapting.Common.Util" %>
<%@ Import Namespace="Adapting.Core.Contents" %>
<%@ Import Namespace="Adapting.Document" %>
<%@ Import Namespace="Adapting.Document.Domain" %>
<%@ Import Namespace="Adapting.Network.Helpers"%>
<%@ Import Namespace="MvcContrib.UI.Grid"%>
<%@ Import Namespace="Adapting.Network.Web.Helpers"%>
<%@ Import Namespace="Adapting.Archivo.Helpers" %>
<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<Adapting.Archivo.Models.ServiceFormViewModel>" %>

 <script type="text/javascript">

     function MarcarHijos(valor, containerId, serviceId) {
         $.ajax({
             url: AppConfig.baseUrl + 'Archivo/Services/GetServiceContainersChildren',
             type: 'post',
             dataType: 'json',
             data: 'containerId=' + containerId + '&serviceId=' + serviceId,
             success: function (resultado) {
                 var objCheckbox = resultado.split(",");
                 $.each(objCheckbox, function (i, val) {
                     var check = $('input[id=' + val + ']');
                     check.attr('checked', valor);
                 });
             }
         }
                );
     }
</script> 


<%
    Html.Grid(Model.Item.ServiceContainerStates.Where(x => x.Container != null))
                .Columns(column =>
                             {
                                 column.For(p => Html.IsAvailable(p.Container.Id, p.Service.Id)?Html.CheckThis(p.Container.Id, new { onchange = string.Format("MarcarHijos(this.checked,'{0}', '{1}');", p.Container.Id, p.Service.Id)  }):
                                     Html.CheckThis(p.Container.Id, new { onchange = string.Format("MarcarHijos(this.checked,'{0}', '{1}');", p.Container.Id, p.Service.Id), disabled = true })).Named(Html.CheckAll()).DoNotEncode().HeaderAttributes(new Hash(Class => "tcolumnapeq", scope => "col"));

                                 column.For(p => Html.EditViewLink(HttpUtility.HtmlDecode((p.Container).Title.ToString()), "Show", "Edit", "/Containers/", new { Id = p.Container.Code })).Encode(false).Named(Html.OrderbyLink(Html.Resource("Core, Name"),
                                                                 "Name"));
                                 column.For(p => p.Container.Code).Named(Html.OrderbyLink(Html.Resource("Core, Code"), "Code"));
                                 // Muestra icono si el expediente esta archivado          
                                 column.For(p => Html.Image(Url.Content("~/Content/Images/archive.png"), Html.Resource("Document, archived"))).HeaderAttributes(new Hash(Class => "tcolumnapeq", scope => "col")).CellCondition(x => x.IsArchived).Encode(false);

                                 // Muestra icono si el expediente esta archivado          
                                 column.For(p => Html.Image(Url.Content("~/Content/Images/closed.png"), Html.Resource("Document, closed"))).HeaderAttributes(new Hash(Class => "tcolumnapeq", scope => "col")).CellCondition(x => x.IsClosed).Encode(false);
                                 column.For(p => Html.ShowImageByEntity(p.Container.EntityType.Id.ToString(),
                                                                        Adapting.Archivo.Domain.ContainerType.
                                                                            SmallFilledContainerImage,
                                                                        FileRepository.ImageTypeRepository,
                                                                        Adapting.Archivo.Domain.ContainerType.
                                                                            DefaultSmallFilledContainerImageSource,
                                                                        string.Empty, string.Empty));
                                 column.For(p => (p.Container).EntityType).Named(Html.Resource("Core, EntityType"));
                                 column.For(p => p.DateCreated).Named(Html.OrderbyLink(Html.Resource("Core, Date"), "Date"));
                                 column.For(p => p.State).Named(Html.Resource("Core, State"));
                          
                       })
                       .Empty(Html.Resource("Core, NoEntityFound", "Contenedores"))
                        .Render();
        %>