<%@ Import Namespace="Adapting.Core.Web.Metadata"%>
<%@ Import Namespace="Adapting.Core.Web.Settings"%>
<%@ Import Namespace="System.Globalization"%>
<%@ Import Namespace="Adapting.Core.Metadata"%>
<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<Adapting.Network.Web.Models.Contents.FieldViewModel>" %>

<div>
    <table class="grid">
            <tr id="trDefaultValue" >
            <td class="tcolumna1"><%=Html.Resource("Core, DefaultValue") %></td>
            <td class="tcolumna2">
                <span id="<%= FieldType.Decimal %>DefaultValueSpan" >                    
                    <%= Html.TextBox("CurrencyDefaultValue", Model.Id!=0 && !string.IsNullOrEmpty(Model.Item.DefaultValue) ? ((CurrencyField)Model.Item).FormatValueWithoutSymbol(Model.Item.DefaultValue) : "")%>
                    <%= new CultureInfo(GlobalSettings.Current.CurrencyCulture).NumberFormat.CurrencySymbol%>
                    <%=Html.ValidationMessage("CurrencyDefaultValue")%>
                </span>            
            </td>
            </tr>
            <tr id="<%= FieldType.Decimal %>MinMax">
                <td class="tcolumna1"><%=Html.Resource("Core, RangeOf",Html.Resource("Core, Values").ToLower()) %>:</td>
                <td class="tcolumna2">
                    <%= Html.TextBox("CurrencyMinValue", !string.IsNullOrEmpty(Model.Item.MinValue) ? ((CurrencyField)Model.Item).FormatValueWithoutSymbol(Model.Item.MinValue) : "", new { style = "width:50px" })%> 
                    <%= new CultureInfo(GlobalSettings.Current.CurrencyCulture).NumberFormat.CurrencySymbol%>
                    <%=Html.ValidationMessage("CurrencyMinValue")%>  -  
                    <%= Html.TextBox("CurrencyMaxValue", !string.IsNullOrEmpty(Model.Item.MaxValue) ? ((CurrencyField)Model.Item).FormatValueWithoutSymbol(Model.Item.MaxValue) : "", new { style = "width:50px" })%> 
                    <%= new CultureInfo(GlobalSettings.Current.CurrencyCulture).NumberFormat.CurrencySymbol%> (Mín. - Máx.)
                    <%=Html.ValidationMessage("CurrencyMaxValue")%> 
                </td>
            </tr>
    </table>
</div>