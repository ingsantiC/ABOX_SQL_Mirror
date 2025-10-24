<%@ Import Namespace="Adapting.Core.Web.Metadata" %>
<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<Adapting.Network.Web.Models.Contents.FieldViewModel>" %>
<tr>
    <td class="tcolumna1">
        <%=Html.Resource("Core, MasterList") %>:
    </td>
    <td class="tcolumna2">
        <%var item = Model.Item as MasterListField;%>
        <%=Html.ActionLink(item.MasterList.Name,"Show","MasterLists",new {Id=item.MasterList.Id}, new{}) %>
    </td>
</tr>

