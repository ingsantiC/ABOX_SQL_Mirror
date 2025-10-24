    <%@ Import Namespace="Adapting.Archivo.Models" %>
<%@ Import Namespace="Adapting.Core.Contents" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers"%>
<%@ Import Namespace="MvcContrib.UI.Grid"%>
<%@ Import Namespace="MvcContrib.Pagination"%>
<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master" AutoEventWireup="true" Inherits="System.Web.Mvc.ViewPage<ContainerTypeListViewModel>" %>
<%@ Import Namespace="Adapting.Core.Membership" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

<%= Html.AddScript(Url.Content("~/Content/Javascript/ListFunctions.js")) %>
    <%using (Html.BeginForm("List", "ContainerTypes", FormMethod.Get))
    {%>          
          <div id="Filtros">
            <%Html.RenderPartial("ListFilter", Model.Filter);%>            
          </div>
    <%
    }%>

    <%using (Html.BeginForm("MultipleDelete", "ContainerTypes", FormMethod.Post, new { id = "form" }))
    { %>
        <div id="ListContent">    
          <div class="Caccioneslistado">

                <%=Html.DrawMultipleActions(Url, Model.ButtonActions, Model.DropDownActions, Model.Items.Count(), "Caccionesmultiples")%>

            <div class="Caccionesindependientes">
              <%= Html.Button("newContainerType", Html.Resource("Core, NewEntity", Html.Resource("Archivo, ContainerType").ToLower()), HtmlButtonType.Button, "location.href='" + Url.Action("New") + "'")%>
            </div>
          </div> 
          <%=Html.ExtendedPager(Model.Items.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize), Html.Resource("Archivo, ContainerType"), true, Model.Filter.IsActive)%>   
          <%
             Html.Grid(Model.Items.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize))
                .Columns(column =>
                         {
                             column.For(p => (!p.Code.Equals("RootContainerType")?Html.CheckThis(p.Id):string.Empty)).Named(Html.CheckAll()).Encode(false).HeaderAttributes(new Hash(Class => "tcolumnapeq"));
                             column.For(p => !p.IsProtected || (p.IsProtected && (this.ViewContext.HttpContext.User.IsInRole(Role.SuperUser) || HttpContext.Current.User.IsInRole(Role.Partner)))
                                                   ? Html.EditViewLink(p.Name.SingleString, "Show", "Edit", "ContainerTypes", new { Id = p.Id })
                                                   : Html.ActionLink(p.Name.SingleString, "Show", "ContainerTypes", new { Id = p.Id }, null).ToHtmlString()
                                                   ).Encode(false).Named(Html.OrderbyLink(Html.Resource("Core, Name"), "Name"));
                             column.For(p => Html.ShowImageByEntity(p.Id.ToString(), Adapting.Archivo.Domain.ContainerType.SmallFilledContainerImage, FileRepository.ImageTypeRepository,  Adapting.Archivo.Domain.ContainerType.DefaultSmallFilledContainerImageSource, string.Empty, string.Empty)).Encode(false).HeaderAttributes(new Hash(Class => "tcolumnapeq", scope => "col"));
                             column.For(p => p.Code).Named(Html.OrderbyLink(Html.Resource("Core, Code"), "Code"));
                             column.For(p => p.CapacityContainer).Named(Html.Resource("Archivo, CapacityContainer"));
                             column.For(p => p.LinearMeters ? Html.Image("~/Content/Images/approve.png", Html.Resource("Core, Yes")) : Html.Image("~/Content/Images/reject.png", Html.Resource("Core, No"))).Named(Html.OrderbyLink(Html.Resource("Permite metros lineales"), "LinearMeters"));
                             column.For(p => p.AllowsDocuments ? Html.Image("~/Content/Images/approve.png", Html.Resource("Core, Yes")) : Html.Image("~/Content/Images/reject.png", Html.Resource("Core, No"))).Named(Html.OrderbyLink(Html.Resource("Archivo, AllowsDocuments"), "AllowsDocuments"));
                             column.For(p => p.CapacityDocument).Named(Html.Resource("Archivo, capacityDocument"));
                             
                             
                          })
                .Empty(string.Format("<span class=\"tdempty\" >{0}</span>", Html.Resource("Core, NoEntityFound", Html.Resource("Archivo, ContainerType").ToLower())))
                .Render();
           %>
          <div class="Caccioneslistado">

                <%=Html.DrawMultipleActions(Url, Model.ButtonActions, Model.DropDownActions, Model.Items.Count(), "Caccionesmultiples")%>

            <div class="Caccionesindependientes">
               <%= Html.Button("newContainerType", Html.Resource("Core, NewEntity", Html.Resource("Archivo, ContainerType").ToLower()), HtmlButtonType.Button, "location.href='" + Url.Action("New") + "'")%>
            </div>
            
          </div>  
          <%=Html.ExtendedPager(Model.Items.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize), Html.Resource("Archivo, ContainerType"), false, Model.Filter.IsActive)%>
        </div>
    <%} %>

</asp:Content>

<asp:Content ContentPlaceHolderID="OtherActionsContent" ID="UserActionsContent" runat="server">
        <%=Html.DrawRelatedActionBox(Model.RelatedActions)%>
</asp:Content>
