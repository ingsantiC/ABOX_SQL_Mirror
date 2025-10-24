<%@ Import Namespace="Adapting.Core.Metadata"%>
<%@ Import Namespace="Adapting.Network.Web.Helpers"%>
<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<Adapting.Network.Web.Models.Contents.FieldViewModel>" %>

<div>
    <table class="grid">
      <tr id="trDefaultValue" >
                <td class="tcolumna1"><%=Html.Resource("Core, DefaultValue") %></td>
                <td class="tcolumna2">
                    <span id="<%= FieldType.Memo %>DefaultValueSpan" >                    
                        <%= Html.TextArea(FieldType.Memo + "DefaultValue", Model.Item.DefaultValue, 5, 20, new { style = "width:40%" })%>
                        <%=Html.ValidationMessage(FieldType.Memo + "DefaultValue")%>
                    </span>
                </td>
        </tr>
        <tr id="<%= FieldType.Memo %>MinMax">
                <td class="tcolumna1"><%=Html.Resource("Core, NumEntity", Html.Resource("Core, Characters").ToLower())%>:</td>
                <td class="tcolumna2">
                    <%= Html.TextBox(FieldType.Memo + "MinValue", Model.Item.MinValue, new { style = "width:40px" })%> <%=Html.ValidationMessage("minValue")%>  -  <%= Html.TextBox(FieldType.Memo + "MaxValue", Model.Item.MaxValue, new { style = "width:40px" })%> <%=Html.ValidationMessage("maxValue")%> (Mín. - Máx.)                
                </td>
        </tr>
    </table>
</div>