<%@ Import Namespace="Adapting.Network.Web.Helpers"%>
<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<Adapting.Network.Web.Models.Contents.FieldViewModel>" %>

<div id="tableTable">
    <table class="grid">
        <tr id="trDefaultValue" >
            <td class="tcolumna1"><%=Html.Resource("Core, TableFormat") %></td>
            <td class="tcolumna2">
                <span id="<%= Model.Item.Type %>DefaultValueSpan" >                    
                    <%= Html.TextArea(Model.Item.Type + "DefaultValue", Model.Item.RawDefaultValue, new { cols = 50, rows = 5 })%>
                    <%=Html.HelpTooltip("TableFormatDefinition", 0)%> <br />
                    <%=Html.ValidationMessage(Model.Item.Type + "DefaultValue")%>                    
                </span>            
            </td>
        </tr>
    </table>
</div>