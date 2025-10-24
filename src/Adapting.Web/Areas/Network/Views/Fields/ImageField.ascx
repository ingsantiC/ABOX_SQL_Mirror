<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<Adapting.Network.Web.Models.Contents.FieldViewModel>" %>
            
<div id="imageTable">
    <table class="grid">         
            <tr id="<%= Model.Item.Type %>MinMax" >
                <td class="tcolumna1">Ancho y alto:</td>
                <td class="tcolumna2">
                    <%= Html.TextBox(Model.Item.Type + "MinValue", Model.Item.MinValue, new { style = "width:40px" })%> 
                    <%=Html.ValidationMessage(Model.Item.Type + "MinValue")%>  -  
                    <%= Html.TextBox(Model.Item.Type + "MaxValue", Model.Item.MaxValue, new { style = "width:40px" })%>  
                    <%=Html.ValidationMessage(Model.Item.Type + "MaxValue")%>
                </td>
            </tr>               
    </table>
</div>