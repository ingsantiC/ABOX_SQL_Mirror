<%@ Import Namespace="Adapting.Network.Web.Helpers"%>
<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<Adapting.Network.Web.Models.Contents.FieldViewModel>" %>

<div id="emailTable">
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
    </table>
</div>