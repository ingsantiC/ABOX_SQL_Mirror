<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<Adapting.Archivo.Models.ContainerFilterTag>" %>
<%@ Import Namespace="Adapting.Core.Metadata" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>


    <script type="text/javascript">
        $(container).ready(function () {
            $("#ClearContainerType").click(function () {
                var strNone = '<%=Html.Resource("Core, All") %>';
                $("#txthContainerTypeId").text(strNone);
                $("#ContainerTypes").val("");
                return false;
            });
        });
    </script>

<tr>
<td class="tcolumna1">
        <label for="filterString">
            <%= Html.Resource("Archivo, ContainerType") %></label>
    </td>
  <td class="tcolumna2">
        <%=Html.DropDownList("ContainerTypes", new SelectList(Model.ContainerTypes, Model.containerType), Html.Resource(""))%>
    </td>
</tr>