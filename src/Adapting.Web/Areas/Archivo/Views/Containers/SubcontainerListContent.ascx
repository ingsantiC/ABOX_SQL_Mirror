<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<Adapting.Archivo.Models.ContainerViewModel>" %>
<%@ Import Namespace="Adapting.Archivo.Domain" %>
<%@ Import Namespace="Adapting.Archivo.Helpers" %>
<%@ Import Namespace="Adapting.Core.Contents" %>
<%@ Import Namespace="Adapting.Document" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="MvcContrib.UI.Grid"%>
<%@ Import Namespace="MvcContrib.Pagination" %>


                    <h3>SubContenedores</h3>  
                      
                       <div class="Caccioneslistado">
                            <%=Html.DrawMultipleActions(Url, Model.ButtonActions, Model.ClearContainerActionButtons, 1,
                                                "Caccionesmultiples")%>
                      
                      
                               
                       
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

                       
                  
                  <%=
                      Html.ExtendedPager(
                          Model.Childrens.AsPagination(Model.ContainerPageInfo.Page, Model.ContainerPageInfo.PageSize),
                                            Html.Resource("Archivo, containers"), true, false, "container")%>
                                <%-- <% Html.RenderPartial("Containers", "SubcontainerListContent", Model); %> --%> 
                                <div id="ListContent">

    <%
        
        Html.Grid(Model.Childrens.AsPagination(Model.ContainerPageInfo.Page, Model.ContainerPageInfo.PageSize).Where(x => x.GetType() == typeof(Container)))

       
                    .Columns(column =>
                             {
                                 column.For(p => Html.CheckThis(p.Id)).Named(Html.CheckAll("ListContent")).DoNotEncode().HeaderAttributes(new Hash(Class => "tcolumnapeq", scope => "col"));
                                 column.For(p => Html.ShowImageByEntity(p.EntityType.Id.ToString(), Adapting.Archivo.Domain.ContainerType.SmallFilledContainerImage, FileRepository.ImageTypeRepository, Adapting.Archivo.Domain.ContainerType.DefaultSmallFilledContainerImageSource, string.Empty, string.Empty)).Encode(false).HeaderAttributes(new Hash(Class => "tcolumnapeq", scope => "col"));

                                 column.For(p => p.IsClosed ? Html.Image("~/Content/Images/closed.gif") : Html.Image("~/Content/Images/empty.png")).HeaderAttributes(new Hash(style => "width:3%")).Encode(false).Named("");
            
                                 column.For(p => Html.SubcontainerInformationLink(p, "")).Named(Html.OrderbyLink<Container>(Html.Resource("Core, Title"), x => HttpUtility.HtmlDecode(x.Title.ToString()))).DoNotEncode();
                               //  column.For(p => Html.ActionLink(HttpUtility.HtmlDecode(p.Title.ToString()), "Explore", "Container", new { Id = p.Code  })).Encode(false).Named(Html.OrderbyLink<Container>(Html.Resource("Core, Title"), x => HttpUtility.HtmlDecode(x.Title.ToString())));
                                 column.For(p => Html.GetCode(p)).Named(Html.OrderbyLink<Container>(Html.Resource("Core, Code"), x => HttpUtility.HtmlDecode(x.Code)));
                                 column.For(p => p.EntityType).Named(Html.Resource("Core, EntityType"));
                                 //column.For(p => (p.Folder.EntityType.Entity.Equals("Folder")) ? Html.Image("~/Content/Images/folder.gif") : Html.Image("~/Content/Images/file.gif")).HeaderAttributes(new Hash(style => "width:3%")).Encode(false).Named("");
                                 //column.For(p => Html.EditViewLink(HttpUtility.HtmlDecode(p.Folder.Name), "Show", "Edit", (p.Folder as CaseFolder != null) ? "../Document/CaseFolders" : "../Document/Folders", new { Id = p.Folder.Code })).Encode(false).Named(Html.OrderbyLink<Document>(Html.Resource("Archivo, FolderCaseFolder"), x => HttpUtility.HtmlDecode(x.Folder.Name)));
                                 column.For(p => p.Organizations.Name).Named(Html.Resource("Archivo, EntidadProductora"));
                                 //column.For(p => Html.Resource("Workflow, " + p.WorkflowState).SanitizeWorkflow()).Named(Html.Resource("Core, state"));
                                 column.For(p => p.DateCreated.ToLocalTime()).Named(Html.Resource("Core, dateCreated"));
                                 
                             })
                   
                    .Empty("Sin contenido")
                    .Render();
                
                 
                   
    
%>
</div>  
                           
                                  
                   <%=
                      Html.ExtendedPager(
                          Model.Childrens.AsPagination(Model.ContainerPageInfo.Page, Model.ContainerPageInfo.PageSize),
                          Html.Resource("Archivo, containers"), false, false, "container")%>
               
