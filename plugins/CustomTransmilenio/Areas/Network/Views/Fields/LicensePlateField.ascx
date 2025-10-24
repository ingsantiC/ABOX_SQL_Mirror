<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<Adapting.Network.Web.Models.Contents.FieldViewModel>" %>
<%@ Import Namespace="Adapting.CustomTransmilenio.Metadata" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>

<script type="text/javascript">
    
    function updateDefaultValue(type) {
        var defaultValue1 = $("#" + type + "DefaultValue1").val().replace("-", "").toUpperCase();
        var defaultValue2 = $("#" + type + "DefaultValue2").val().replace("-", "");
        if (defaultValue1.length == 0 || defaultValue2.length == 0) {
            $("#" + type + "DefaultValue").val("");
        } else {
            $("#" + type + "DefaultValue").val(defaultValue1 + '-' + defaultValue2);
        }        
    }

    $(document).ready(function () {

    });
</script>
<div id="LicensePlateTable">
    <table class="grid">
            <tr id="trDefaultValue" >
            <td class="tcolumna1"><%=Html.Resource("Core, DefaultValue")%>:</td>
            <td class="tcolumna2">
                <span id="<%= Model.Item.Type %>DefaultValueSpan" >                 
                    <%= Html.TextBox(Model.Item.Type + "DefaultValue1", LicensePlateField.GetPosition(Model.Item.DefaultValue, 0), new { style = "width:25px", onkeyup="updateDefaultValue('"+Model.Item.Type+"')" })%> - 
                    <%= Html.TextBox(Model.Item.Type + "DefaultValue2", LicensePlateField.GetPosition(Model.Item.DefaultValue, 1), new { style = "width:50px", onkeyup="updateDefaultValue('"+Model.Item.Type+"')" })%> 
                    <%= Html.Hidden(Model.Item.Type + "DefaultValue", Model.Item.DefaultValue)%>
                    <%=Html.ValidationMessage(Model.Item.Type + "DefaultValue1")%>
                    <%=Html.ValidationMessage(Model.Item.Type + "DefaultValue2")%>
                </span>            
            </td>
            </tr>
            <tr id="<%= Model.Item.Type %>Min" >
                <td class="tcolumna1"><%=string.Format("{0} {1} 1", Html.Resource("Core, Parametrization"), Html.Resource("Core, Field").ToLower())%>:</td>
                <td class="tcolumna2">
                    <%= Html.TextBox(Model.Item.Type + "MinValue", Model.Item.MinValue)%> 
                    <!--<%= Html.HelpTooltip(Html.Resource("Core, Field1LicensePlateMetadataHelp"), 0, false,"helpFieldHelp1",Html.Resource("Core, Field1LicensePlateMetadataHelp"))%>-->
                    <%=Html.ValidationMessage(Model.Item.Type + "MinValue")%>               
                </td>
            </tr>
            <tr id="<%= Model.Item.Type %>Max" >
                <td class="tcolumna1"><%=string.Format("{0} {1} 2", Html.Resource("Core, Parametrization"), Html.Resource("Core, Field").ToLower())%>:</td>
                <td class="tcolumna2">
                    <%= Html.TextBox(Model.Item.Type + "MaxValue", Model.Item.MaxValue)%> 
                    <!--<%= Html.HelpTooltip(Html.Resource("Core, Field2LicensePlateMetadataHelp"), 0, false,"helpFieldHelp2",Html.Resource("Core, Field2LicensePlateMetadataHelp"))%>-->
                    <%=Html.ValidationMessage(Model.Item.Type + "MaxValue")%>               
                </td>
            </tr>
    </table>
</div>
