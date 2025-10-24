<%@ Import Namespace="System.Threading"%>
<%@ Import Namespace="System.Globalization"%>
<%@ Import Namespace="Adapting.Core.Metadata"%>
<%@ Import Namespace="Adapting.Network.Web.Helpers"%>
<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<Adapting.Network.Web.Models.Contents.FieldViewModel>" %>

<div>
    <table class="grid">
            <tr id="trDefaultValue" >
            <td class="tcolumna1"><%=Html.Resource("Core, DefaultValue") %></td>
            <td class="tcolumna2">
                <span id="<%= FieldType.Decimal %>DefaultValueSpan" >                    
                    <%= Html.TextBox(FieldType.Decimal + "DefaultValue", Model.Id!=0 && !string.IsNullOrEmpty(Model.Item.DefaultValue) && Model.Item.Type == FieldType.Decimal ? decimal.Parse(Model.Item.DefaultValue, NumberStyles.Any, CultureInfo.CurrentCulture).ToString(Thread.CurrentThread.CurrentCulture):"")%>
                    <%=Html.ValidationMessage(FieldType.Decimal + "DefaultValue")%>
                </span>            
            </td>
            </tr>
            <tr id="<%= FieldType.Decimal %>MinMax">
                <td class="tcolumna1"><%=Html.Resource("Core, RangeOf",Html.Resource("Core, Values").ToLower()) %>:</td>
                <td class="tcolumna2">
                    <%= Html.TextBox(FieldType.Decimal + "MinValue", !string.IsNullOrEmpty(Model.Item.MinValue)? decimal.Parse(Model.Item.MinValue, NumberStyles.Any, CultureInfo.CurrentCulture).ToString(Thread.CurrentThread.CurrentCulture):"", new { style = "width:50px" })%> 
                    <%=Html.ValidationMessage(FieldType.Decimal + "MinValue")%>  -  
                    <%= Html.TextBox(FieldType.Decimal + "MaxValue", !string.IsNullOrEmpty(Model.Item.MaxValue)? decimal.Parse(Model.Item.MaxValue, NumberStyles.Any, CultureInfo.CurrentCulture).ToString(Thread.CurrentThread.CurrentCulture):"", new { style = "width:50px" })%> (Mín. - Máx.)
                    <%=Html.ValidationMessage(FieldType.Decimal + "MaxValue")%> 
                </td>
            </tr>
    </table>
</div>