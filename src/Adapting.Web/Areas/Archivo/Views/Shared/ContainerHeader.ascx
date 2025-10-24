<%@ Import Namespace="Adapting.Archivo.Helpers" %>
<%@ Import Namespace="Adapting.Document.Helpers"%>
<%@ Import Namespace="Adapting.Document.Domain"%>
<%@ Import Namespace="Adapting.Network.Web.Helpers"%>

<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<Adapting.Archivo.Domain.Container>" %>

<%@ Import Namespace="Adapting.Core.Contents" %>

 <div id="Datosdocumento" class="<%= Model.IsClosed ? "cerrado" : string.Empty %>">        
    <div id="imagendocumento">
      <% var image = Html.ShowImageByEntity(Model.EntityType.Id.ToString(), Adapting.Archivo.Domain.ContainerType.LargeEmptyContainerImage, FileRepository.ImageTypeRepository, Adapting.Archivo.Domain.ContainerType.DefaultLargeEmptyContainerImageSource, string.Empty, string.Empty); %>
      <%=Html.ImageActionLink(image, string.Empty, "Explore", "Containers", new { Id = Model.Id, area = "Archivo" })%>      
    </div>

    
    <% var codeFolder = Html.GetCodeFolder(Model);
        if (!string.IsNullOrEmpty(codeFolder))
      {%>
      <div id="DivDocInArchive">
      <%=Html.GetImageCode(Model)%>
       </div>

    <% } %>
   

    <div id="datodocumento1">
        <%= Html.ParseString(Model.Name,100) %>
        <%if (Model.IsClosed){ %>
            <%=Html.Image(Url.Content("~/Content/Images/closed.png"), Html.Resource("Document, closed"))%>
        <%} %>
       
    </div>
    <div id="datodocumento2">
        <%= Model.Code %>  
    </div>
     <div id="datodocumento3">
       <ul>
            <li>
       
        <%if(((Adapting.Archivo.Domain.ContainerType)Model.EntityType).AllowsDocuments)
          { %>
          <%=Model.Documents.Count()%> <%=Html.Resource("Document, documents").ToLower()+", " %>
          <%} %> <%= Model.Children.Count %> <%= Html.Resource("Archivo, subcontainers").ToLower() %> 
          </li>
          <li><%= Html.EstadoPrestamo(Model.Id) %></li>     
        </ul>
    </div>
   		
</div>