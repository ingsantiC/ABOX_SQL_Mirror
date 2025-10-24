<%@ Import Namespace="Adapting.Core.Web.Metadata" %>
<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<Adapting.Network.Web.Models.Contents.FieldViewModel>" %>
<tr>
    <td class="tcolumna1">
        <%=Html.Resource("Core, ListElements") %>:
    </td>
    <td class="tcolumna2">
        <ul id="ulListElements">
            <%
                var item = Model.Item as ListField;
                if (item != null && item.ListElements.Count > 0)
                {
                    foreach (var element in item.ListElements.OrderBy(x => x.Position))
                    {%>
                        <li id="liElement<%=element.Position%>" class="item">
                            <i>(<%=element.Id %>)</i> <%=element.Value.SingleString %> [<%= element.Code %>]
                        </li>
                    <%}
               }%>
        </ul>
    </td>
</tr>

<tr>
    <td class="tcolumna1">
        <%=Html.Resource("Core, DefaultValue")%>
    </td>
    <td class="tcolumna2">
        <%= Model.ListDefaultValue == null? string.Empty : Model.ListDefaultValue.Value.SingleString%>
    </td>
</tr>
