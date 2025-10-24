<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<Adapting.Network.Web.Models.Contents.FieldViewModel>" %>
<%@ Import Namespace="Adapting.Document.Metadata" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<div>
    <table class="grid">
            <tr>
            <td class="tcolumna1">
                <%=Html.Resource("Document, FolderType") %>
            </td>
                        <td class="tcolumna2">
                <%=Html.DropDownList("FolderMaxValue", new SelectList(FolderField.RootFolderTypes, "Id", "Name.SingleString", Model.Item.MaxValue), Html.Resource("Document, AllTypes"))%>
            </td>
        </tr>
        <tr id="trDefaultValue">
            <td class="tcolumna1">
                <%=Html.Resource("Core, DefaultValue") %>
            </td>
            <td class="tcolumna2">
                <span id="FolderDefaultValueSpan">
                    <%=FolderField.DefaultValuePopup(Html, Url, Model.Item.DefaultValue)%>
                    <%=Html.ValidationMessage("FolderDefaultValue")%>
                </span>
            </td>
        </tr>
    </table>
</div>
