<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<Adapting.Archivo.Models.ContainerViewModel>" %>
<%@ Import Namespace="Adapting.Archivo.Domain" %>
<%@ Import Namespace="Adapting.Archivo.Helpers" %>
<%@ Import Namespace="Adapting.Document" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="MvcContrib.UI.Grid"%>
<%@ Import Namespace="MvcContrib.Pagination" %>

                <div id="Subcarpetas">
                    <h3>SubContenedores</h3>  
                     
                        <div class="Subcarpetasacciones">
                            <%=Html.DrawMultipleActions(Url, Model.ButtonActions, Model.ClearContainerActionButtons, 1,
                                                "Subcarpetasaccionesmultiples")%>
                     
                               
                       
                            <div class="Subcarpetasaccionesindependientes">
                                <%=Html.Button("newContainer",
                                   Html.Resource("Core, New") + " " + Html.Resource("Archivo, container").ToLower(),
                                   HtmlButtonType.Button,
                                   string.Format("location.href=\"{0}\"", Url.Action("New_Step1",
                                                                                     "Containers",
                                                                                     new {hContainerId = Model.Item.Id})))%>

                                <%=Html.Button("newContainer", Html.Resource("Archivo, AltaMasiva"),
                                   HtmlButtonType.Button,
                                   string.Format("location.href=\"{0}\"", Url.Action("NewMultipleAddContainer",
                                                                                     "Containers",
                                                                                     new {hContainerId = Model.Item.Id})))%>
                             </div>
                        </div>

                 
                                  
                                 <%
    // Html.Grid(Model.SubContainersPaged)   
    Html.Grid(Model.Childrens.AsPagination(Model.ContainerPageInfo.Page, Model.ContainerPageInfo.PageSize).Where(x => x.GetType() == typeof(Container)))

       .Columns(column =>
                            {

                                column.For(p => Html.CheckThis(p.Id)).Attributes(new Func<object, object>[] { Class => "checksubcarpeta" })
                                    .DoNotEncode();

                                column.For(p => Html.SubcontainerImageLink(p)).Attributes(new Func<object, object>[] { Class => "imagensubcarpeta" }).
                                                             DoNotEncode();

                                column.For(p => Html.SubcontainerInformationLink(p, "")).Attributes(new Func<object, object>[] { Class => "nombresubcarpeta" }).

                                                             DoNotEncode();
                            })
              .RenderUsing(new SubContainerGridRenderer())
              .Empty("Sin contenedores")
              .Render();
                   
    
%>

                          
                                  
                   <%=
                      Html.ExtendedPager(
                          Model.Childrens.AsPagination(Model.ContainerPageInfo.Page, Model.ContainerPageInfo.PageSize),
                          Html.Resource("Archivo, containers"), false, false, "container")%>
               </div> 

    