<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<Adapting.Network.Web.Models.Contents.FieldViewModel>" %>

<div>
  <table class="grid">
          <tr id="trDefaultValue" >
          <td class="tcolumna1"><%=Html.Resource("Core, DefaultValue") %></td>
          <td class="tcolumna2">
              <span id="Percentag+eFieldDefaultValueSpan" >              
                  <%=Html.TextBox("MirrorFieldDefaultValue", Model.Id != 0 && !string.IsNullOrEmpty(Model.Item.DefaultValue) ? Model.Item.DefaultValue : "")%>
              </span>          
          </td>
          </tr>
  </table>
</div>