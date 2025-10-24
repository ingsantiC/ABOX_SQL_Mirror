<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<Adapting.Network.Web.Models.Contents.FieldViewModel>" %>
<%@ Import Namespace="Adapting.Archivo.Metadata" %>



<div>
    <table class="grid">
            <tr>
            <td class="tcolumna1">
                <%=Html.Resource("Archivo, ContainerType") %>
            </td>
                        <td class="tcolumna2">
                   
                <%=Html.DropDownList("ContainerLinkMaxValue", new SelectList(ContainerLinkField.ContainerTypes, "Id", "Name.SingleString", Model.Item.MaxValue), Html.Resource("Document, AllTypes"))%>
            </td>
        </tr>
        <tr id="tr1">
            <td class="tcolumna1">
                <%=Html.Resource("Core, DefaultValue") %>
            </td>
            <td class="tcolumna2">
                <span id="ContainerDefaultValueSpan">     
                    <%=ContainerLinkField.DefaultValuePopup(Html, Url, Model.Item.DefaultValue)%>
                    <%=Html.ValidationMessage("ContainerLinkDefaultValue")%>
                </span>
            </td>
        </tr>
    </table>
</div>