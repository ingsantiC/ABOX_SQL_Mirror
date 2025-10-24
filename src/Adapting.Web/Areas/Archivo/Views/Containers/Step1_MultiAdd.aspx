<%@ Import Namespace="Adapting.Network.Web.Helpers"%>
<%@ Import Namespace="Adapting.Document.Helpers"%>
<%@ Import Namespace="Adapting.Archivo.Models"%>
<%@ Page Language="C#" MasterPageFile="~/Views/Shared/TwoColumn.Master" Inherits="System.Web.Mvc.ViewPage<ContainerFormViewModel>" %>

<asp:Content ContentPlaceHolderID="LocationWrapper" ID="CaseFolderLocationContent" runat="server">
    <%if (!Model.IsNew())
      { %>
    <div id="Ubicacion">
        <%= Html.SmartBrowser("smartBrowser", Model.Item.Parent, false)%>
    </div>
    <%} %>
</asp:Content>

<asp:Content ContentPlaceHolderID="MainContent" ID="CaseFolderStep1Content" runat="server">
    
    <div class="tabs">
        <ul>
            <li id="li0">
                <a id="atabContent0" class="selected" href=""><%=Html.Resource("Core, SelectEntity", Html.Resource("Archivo, ContainerType").ToLower()) %></a>
            </li>
        </ul>
    </div>
    
    <div class="tabs1"></div>
    
    <% using (Html.BeginForm("NewMultipleAddContainer", "Containers", FormMethod.Post, new { id = "form", name = "form", enctype = "multipart/form-data" }))
    {%>
     <%= Html.Hidden("hContainerId", Model.Item.Parent != null ? Model.Item.Parent.Id : Guid.Empty)%>
        <div id="tabContent0" class="tab-content">
            <table class="grid">    
                <tr>
                    <td class="tcolumna1" style="width: 100px;">
                        <%=Html.Label(Model.Item, "ContainerType", Html.Resource("Archivo, ContainerType"))%>
                    </td>
                    <td class="tcolumna2">
                        
                        <%=Html.DropDownList("containerType",new SelectList(Model.AllContainerTypes,"Id", "Name.SingleString",
                                                      Model.Item.EntityType == null
                                                          ? Guid.Empty
                                                          : Model.Item.EntityType.Id))%>
                    </td>

                </tr>
               
            </table>
        </div>  
        <div id="Caccionesficha">
            <%= Html.Hidden("actionToRedirect", string.Empty) %>
            <%= Html.SubmitButton("continue", "Continuar") %>        
        </div>
    <%} %>
</asp:Content>

