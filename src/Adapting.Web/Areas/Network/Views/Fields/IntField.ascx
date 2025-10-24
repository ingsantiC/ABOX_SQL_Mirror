<%@ Import Namespace="Adapting.Core.Metadata"%>
<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<Adapting.Network.Web.Models.Contents.FieldViewModel>" %>

<script type="text/javascript">

    var MaxValueCheck = false;
    var MaxValue = "";

    const EventForMaxValueView = function(e){
        MaxValue = $(this).val();
        SetValueMaxValue();
    }

    function SetValueMaxValue() {
        var type = "<%=FieldType.Int%>";
        $("#" + type + "MaxValue").val(MaxValue + "," + MaxValueCheck);
    }

    $(document).ready(function () {
        var MaxValueRaw = '<%=Model.Item.MaxValue%>';
        var array = MaxValueRaw.split(",");
        MaxValue = array[0];
        MaxValueCheck = (array[1]?.toLowerCase() == "true");
        $("#MaxValueView").val(MaxValue);
        $("#MaxValueCheck").prop('checked', MaxValueCheck);

        $("#MaxValueView").change(EventForMaxValueView);
    });

    function updateMaxValue() {
        if ($("#MaxValueCheck").is(':checked')) {
            MaxValueCheck = true;
            SetValueMaxValue();
        } else {
            MaxValueCheck = false;
            SetValueMaxValue();
        }
    }
</script>

<div>
    <table class="grid">
            <tr id="trDefaultValue" >
            <td class="tcolumna1"><%=Html.Resource("Core, DefaultValue") %></td>
            <td class="tcolumna2">
                <span id="<%= FieldType.Int %>DefaultValueSpan" >                    
                    <%= Html.TextBox(FieldType.Int + "DefaultValue", Model.Item.DefaultValue)%>
                    <%=Html.ValidationMessage(FieldType.Int + "DefaultValue")%>
                </span>            
            </td>
            </tr>

            <td class="tcolumna1"><%=Html.Resource("Garantizar no repetición") %></td>
            <td class="tcolumna2">
                <span>                    
                    <%= Html.CheckBox("MaxValueCheck", false, new {onclick="updateMaxValue()"}) %>                   
                    <%=Html.Hidden(FieldType.Int + "MaxValue", Model.Item.MaxValue) %>
                </span>            
            </td>

            <tr id="<%= FieldType.Int %>MinMax">
                <td class="tcolumna1"><%=Html.Resource("Core, RangeOf",Html.Resource("Core, Values").ToLower()) %>:</td>
                <td class="tcolumna2">
                    <%= Html.TextBox(FieldType.Int + "MinValue", Model.Item.MinValue, new { style = "width:50px" })%> 
                    <%=Html.ValidationMessage(FieldType.Int + "MinValue")%>  -  
                    <%= Html.TextBox("MaxValueView", "", new { style = "width:50px" })%> (Mín. - Máx.)
                    <%=Html.ValidationMessage(FieldType.Int + "MaxValue")%>
                </td>
            </tr>
    </table>
</div>