<%@ Import Namespace="Adapting.Document"%>
<%@ Import Namespace="Adapting.Network.Web.Helpers"%>
<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master" AutoEventWireup="true" Inherits="System.Web.Mvc.ViewPage<Adapting.Document.Models.FolderTypeFormViewModel>" %>
<%@ Import Namespace="Adapting.Core.Membership" %>
<%@ Import Namespace="Adapting.Core.Contents" %>
<%@ Import Namespace="Adapting.Document.Domain" %>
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
                <td class="tcolumna2"><%= Model.Item.Code %></td>
            </tr>
            <% if (User.IsInRole(Role.SuperUser) || User.IsInRole(Role.Partner)) {%>
             <tr>
                <td class="tcolumna1"><%= Html.Resource("Core, protected") %>:</td>
                <td class="tcolumna2"><%= Model.Item.IsProtected ? Html.Resource("Core, yes") : Html.Resource("Core, no") %></td>
             </tr>
             <% } %>
            <tr>
                <td class="tcolumna1"><%= Html.Resource("Document, OrderChildrenByDate") %>:</td>
                <td class="tcolumna2"><%= Model.Item.OrderChildrenByDate ? Html.Resource("Core, yes") : Html.Resource("Core, no") %>&nbsp;                  
                                        <%= Html.HelpTooltip("OrderChildrenByDateHelp")%>  
                </td>
             </tr>
             <tr>
                <td class="tcolumna1">
                    <%=Html.Resource("Document, SmallFilledFolderImage")%>
                </td>
                <td class="tcolumna2">
                    <%= Html.ShowImageByEntity((Model.Item != null) ? Model.Item.Id.ToString() : string.Empty, FolderType.SmallFilledFolderImage, FileRepository.ImageTypeRepository, FolderType.DefaultSmallFilledFolderImageSource, string.Empty, string.Empty)%>
                </td>
            </tr>

            <tr>
                <td class="tcolumna1">
                    <%=Html.Resource("Document, LargeFilledFolderImage")%>
                </td>
                <td class="tcolumna2">
                    <%= Html.ShowImageByEntity((Model.Item != null) ? Model.Item.Id.ToString() : string.Empty, FolderType.LargeFilledFolderImage, FileRepository.ImageTypeRepository, FolderType.DefaultLargeFilledFolderImageSource, string.Empty, string.Empty)%>
                </td>
            </tr>

            <tr>
                <td class="tcolumna1">
                    <%=Html.Resource("Document, SmallEmptyFolderImage")%>
                </td>
                <td class="tcolumna2">
                    <%= Html.ShowImageByEntity((Model.Item != null) ? Model.Item.Id.ToString(): string.Empty,FolderType.SmallEmptyFolderImage, FileRepository.ImageTypeRepository, FolderType.DefaultSmallEmptyFolderImageSource, string.Empty, string.Empty)%>
                </td>
            </tr>

            <tr>
                <td class="tcolumna1">
                    <%=Html.Resource("Document, LargeEmptyFolderImage")%>
                </td>
                <td class="tcolumna2">
                    <%= Html.ShowImageByEntity((Model.Item != null) ? Model.Item.Id.ToString() : string.Empty, FolderType.LargeEmptyFolderImage, FileRepository.ImageTypeRepository, FolderType.DefaultLargeEmptyFolderImageSource, string.Empty, string.Empty)%>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1"><%= Html.Resource("Core, Description")%>:</td>
                <td class="tcolumna2"><%= Model.Item.Description %></td>
            </tr>

            <tr>
                <td class="tcolumna1"><%= Html.Resource("Document, SubfolderStructure")%>: <%= Html.HelpTooltip("SubfolderStructureHelp", 0)%></td>
                
                <%
                    if (Model.Item.FolderAutomatismDocuments && Model.Item.FolderAutomatismCasefolders)
                    {
                        %><td class="tcolumna2"><%= string.Format("{0}, {1}", Html.Resource("Document, Documents"), Html.Resource("Document, Casefolders")) %> </td><%
                    }
                    else
                    {
                        if (Model.Item.FolderAutomatismDocuments)
                        {
                          %><td class="tcolumna2"><%= Html.Resource("Document, Documents") %> </td><%      
                        }                                                                                                                              
                        else
                        {
                            if (Model.Item.FolderAutomatismCasefolders)
                            {
                               %><td class="tcolumna2"><%= Html.Resource("Document, Casefolders") %> </td><%                                                                                                       
                            } 
                        }
                    }
                 %>
            </tr>
        </table>
    </div>
    <% Html.RenderPartial("ViewActions", Model); %>
</asp:Content>

<asp:Content ID="Content1" ContentPlaceHolderID="OtherActionsContent" runat="server"> 
     <%= Html.DrawRelatedActionBox(Model.RelatedActions)%>
</asp:Content>
