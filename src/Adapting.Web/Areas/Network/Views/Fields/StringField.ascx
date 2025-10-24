<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<Adapting.Network.Web.Models.Contents.FieldViewModel>" %>

<div id="stringTable">
    <table class="grid">
            <tr id="trDefaultValue" >
            <td class="tcolumna1"><%=Html.Resource("Core, DefaultValue") %></td>
            <td class="tcolumna2">
                <span id="<%= Model.Item.Type %>DefaultValueSpan" >                    
                    <%= Html.TextBox(Model.Item.Type + "DefaultValue", Model.Item.DefaultValue)%>
                    <%=Html.ValidationMessage(Model.Item.Type + "DefaultValue")%>
                </span>            
            </td>
            </tr>
            <tr id="<%= Model.Item.Type %>MinMax" >
                <td class="tcolumna1"><%=Html.Resource("Core, NumEntity", Html.Resource("Core, Characters").ToLower())%>:</td>
                <td class="tcolumna2">
                    <%= Html.TextBox(Model.Item.Type + "MinValue", Model.Item.MinValue, new { style = "width:40px" })%> 
                    <%=Html.ValidationMessage(Model.Item.Type + "MinValue")%>  -  
                    <%= Html.TextBox(Model.Item.Type + "MaxValue", Model.Item.MaxValue, new { style = "width:40px" })%>  
                    <%=Html.ValidationMessage(Model.Item.Type + "MaxValue")%> (Mín. - Máx.)               
                </td>
            </tr>               
    </table>
</div>