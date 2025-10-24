<%@ Import Namespace="Adapting.Archivo.Models"%>
<%@ Import Namespace="Adapting.Core.Contents" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers"%>
<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master" AutoEventWireup="true" Inherits="System.Web.Mvc.ViewPage<ContainerTypeFormViewModel>" %>
<%@ Import Namespace="Adapting.Core.Membership" %>
<%@ Import Namespace="Adapting.Document.Helpers" %>
<asp:Content ID="ContentViewUser" ContentPlaceHolderID="MainContent" runat="server">
    
    <%= Html.Tabs(Model.LeftTabsActions,"tabs") %>
    <%= Html.Tabs(Model.RigthTabsActions,"tabs1") %>
    <div id="tabBasicData" class="tab-content">
        <table>
            <tr>
                <td class="tcolumna1"><%= Html.Resource("Core, Name") %>:</td>
                <td class="tcolumna2"><%= Model.Item.Name.SingleString %></td>
            </tr>
            <tr>
                <td class="tcolumna1"><%= Html.Resource("Core, Code")%>:</td>
                <td class="tcolumna2"><%= Model.Item.Code %>
                 <%=Html.IdentificationInformationExpander("additionalIdentificationInformation", Model.Item.Id)%></td>
            </tr>
            <tr>
                <td class="tcolumna1"><%= Html.Resource("Archivo, CapacityContainer")%>:</td>
                <td class="tcolumna2"><%= Model.Item.CapacityContainer %></td>
            </tr>
            <tr>
                <td class="tcolumna1"><%= Html.Resource("Archivo, CapacityDocument")%>:</td>
                <td class="tcolumna2"><%= Model.Item.CapacityDocument %></td>
            </tr>
            <% if (User.IsInRole(Role.SuperUser) || User.IsInRole(Role.Partner)) {%>
             <tr>
                <td class="tcolumna1"><%= Html.Resource("Archivo, AllowsDocuments")%>:</td>
                <td class="tcolumna2"><%= (Model.Item.AllowsDocuments)?"Si":"No" %></td>
             </tr>
             <% } %>
            <tr>
                <td class="tcolumna1"><%= Html.Resource("Core, Description")%>:</td>
                <td class="tcolumna2"><%= Model.Item.Description %></td>
            </tr>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Resource("Archivo, SmallFilledContainerImage")%>
                </td>
                <td class="tcolumna2">
                    <%= Html.ShowImageByEntity((Model.Item != null) ? Model.Item.Id.ToString() : string.Empty, Adapting.Archivo.Domain.ContainerType.SmallFilledContainerImage, FileRepository.ImageTypeRepository, Adapting.Archivo.Domain.ContainerType.DefaultSmallFilledContainerImageSource, string.Empty, string.Empty)%>
                </td>
            </tr>

            <tr>
                <td class="tcolumna1">
                    <%=Html.Resource("Archivo, LargeFilledContainerImage")%>
                </td>
                <td class="tcolumna2">
                    <%= Html.ShowImageByEntity((Model.Item != null) ? Model.Item.Id.ToString() : string.Empty, Adapting.Archivo.Domain.ContainerType.LargeFilledContainerImage, FileRepository.ImageTypeRepository, Adapting.Archivo.Domain.ContainerType.DefaultLargeFilledContainerImageSource, string.Empty, string.Empty)%>
                </td>
            </tr>

            <tr>
                <td class="tcolumna1">
                    <%=Html.Resource("Archivo, SmallEmptyContainerImage")%>
                </td>
                <td class="tcolumna2">
                    <%= Html.ShowImageByEntity((Model.Item != null) ? Model.Item.Id.ToString(): string.Empty,Adapting.Archivo.Domain.ContainerType.SmallEmptyContainerImage, FileRepository.ImageTypeRepository, Adapting.Archivo.Domain.ContainerType.DefaultSmallEmptyContainerImageSource, string.Empty, string.Empty)%>
                </td>
            </tr>

            <tr>
                <td class="tcolumna1">
                    <%=Html.Resource("Archivo, LargeEmptyContainerImage")%>
                </td>
                <td class="tcolumna2">
                    <%= Html.ShowImageByEntity((Model.Item != null) ? Model.Item.Id.ToString() : string.Empty, Adapting.Archivo.Domain.ContainerType.LargeEmptyContainerImage, FileRepository.ImageTypeRepository, Adapting.Archivo.Domain.ContainerType.DefaultLargeEmptyContainerImageSource, string.Empty, string.Empty)%>
                </td>
            </tr>
        </table>
    </div>
   
    <% Html.RenderPartial("ViewActions", Model); %>
</asp:Content>

<asp:Content ID="Content1" ContentPlaceHolderID="OtherActionsContent" runat="server"> 
     <%= Html.DrawRelatedActionBox(Model.RelatedActions)%>
</asp:Content>
