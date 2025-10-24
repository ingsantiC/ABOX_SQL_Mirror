<%@ Import Namespace="Adapting.Network.Web.Helpers"%>
<%@ Import Namespace="Adapting.Network.Models.Template"%>

<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master"
    Inherits="System.Web.Mvc.ViewPage<TemplateFormViewModel>" %>
<%@ Import Namespace="Adapting.Network.Helpers" %>

<asp:Content ID="Content1" ContentPlaceHolderID="Head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="tabs">
        <ul>
            <li><a href="#tabBasicData" id="atabBasicData" class="selected">
                <%=Html.Resource("Core,BasicData") %></a></li></ul>
    </div>
    <div id="tabBasicData" class="tab-content">
        <table class="grid">
            <tr>
                <td class="tcolumna1">
                    <%=Html.Resource("Core, Entity") %>:
                </td>
                <td class="tcolumna2">
                    <%= Html.Resource(string.Format("Core, {0}",Model.Item.Entity))%>
                </td>
            </tr>
             <tr>
                <td class="tcolumna1">
                    <%=Html.Resource("Core, Type") %>:
                </td>
                <td class="tcolumna2">
                    <%= Html.Resource(string.Format("Core, {0}",Model.Item.TemplateType))%>
                </td>
            </tr>
            
            <tr>
                <td class="tcolumna1" >
                    <%=Html.Resource("Core, Name") %>:
                </td>
                <td class="tcolumna2">
                    <%= Model.Item.Name%>
                </td>
            </tr>
            
            <tr>
                <td class="tcolumna1" >
                    <%=Html.Resource("Core, Code") %>:
                </td>
                <td class="tcolumna2">
                    <%= Model.Item.Code%>
                </td>
            </tr>

             <tr style="display:<%=Model.ShowIsDefault ? "" : "none" %>;">
                <td class="tcolumna1">
                    <%=Html.Resource("Core, DefaultTemplate")%>:
                </td>
                <td class="tcolumna2">
                    <%= Model.Item.IsDefault ? Html.Resource("Core, Yes") : Html.Resource("Core, No")%>
                </td>
            </tr>
            <%=Html.TemplateFiles(Url,Model,false) %>
        </table>
    </div>
    <!-- Fin #tabBasicData -->
    <% Html.RenderPartial("ViewActions", Model); %>
</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="OtherActionsContent" runat="server">
    <%= Html.DrawRelatedActionBox(Model.RelatedActions) %>
</asp:Content>
