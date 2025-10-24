<%@ Import Namespace="Adapting.Network.Web.Helpers"%>
<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<Adapting.Network.Web.Models.Contents.FieldViewModel>" %>


<script type="text/javascript">

    $(document).ready(function () {

        $('[name^="save"][name$="Button"]').mouseenter(function () {
      
            var valueMax = "";
            
            if ($("#UrlMaxValue").val() != "") {
               
                valueMax = $("#UrlMaxValue").val();
            }
            
            $("#UrlMaxValue").val(valueMax);

        });
        var value = "<%=Model.Item.MaxValue%>";
        var maxValue = value.split(',')

        var firstElement;

        if (Array.isArray(maxValue)) {
            firstElement = maxValue[0];
        } else {
            firstElement = maxValue;
        }

        var isChecked = firstElement === "true";
        $("#UrlMaxValue").prop("checked", isChecked);
    });


</script>

<div id="urlTable">
    <table class="grid">
          <tr>
            <td class="tcolumna1"><%=Html.Resource("Core, ViewAnotherWidow") %></td>
            <td class="tcolumna2">
                    <%=Html.CheckBox(Model.Item.Type + "MaxValue", Model.Item.MaxValue)%>
            </td>
        </tr>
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