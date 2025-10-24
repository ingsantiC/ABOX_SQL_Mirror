<%@ Import Namespace="Adapting.Core.Metadata"%>
<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<Adapting.Network.Web.Models.Contents.FieldViewModel>" %>
<%@ Import Namespace="Adapting.Core.Web.Metadata" %>

<div>
    <table class="grid">
            <tr id="trDefaultValue" >
            <td class="tcolumna1"><%=Html.Resource("Core, DefaultValue") %></td>
            <td class="tcolumna2">
                <span id="<%= FieldType.Date %>DefaultValueSpan">                    
                    <%= Html.DatePicker(FieldType.Date + "DefaultValue", Model.Item.DefaultValue)%>
                    <%=Html.ValidationMessage(FieldType.Date + "DefaultValue")%>
                </span>            
            </td>
            </tr>
            <tr id="<%= FieldType.Date %>MinMax">
                <td class="tcolumna1"><%=Html.Resource("Core, RangeOf",Html.Resource("Core, Dates").ToLower()) %>:</td>
                <td class="tcolumna2">
                    <%= Html.TextBox(FieldType.Date + "MinValue", Model.Item.MinValue)%> 
                    <%=Html.ValidationMessage(FieldType.Date + "MinValue")%> - 
                    <%= Html.TextBox(FieldType.Date + "MaxValue", Model.Item.MaxValue)%> 
                    <%=Html.ValidationMessage(FieldType.Date + "MaxValue")%> 
                    (DD/MM/AAAA HH:MM:SS)
                </td>
            </tr>
    </table>
</div>