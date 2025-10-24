<%@ Import Namespace="Adapting.Core.Metadata"%>
<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<Adapting.Network.Web.Models.Contents.FieldViewModel>" %>

<script type="text/javascript">



    $(document).ready(function () {

        $('[name^="save"][name$="Button"]').mouseenter(function () {
            var valueMax = "";
            
            if ($("#BooleanMaxValue").val() != "") {
               
                valueMax = $("#BooleanMaxValue").val();
            }
            
            $("#BooleanMaxValue").val(valueMax);

        });

  
      
    });


</script>
<div>
    <table class="grid">
            <tr id="trDefaultValue" >
            <td class="tcolumna1"><%=Html.Resource("Core, DefaultValue") %></td>
            <td class="tcolumna2">
                <span id="<%= FieldType.Boolean %>DefaultValueSpan">                    
                    <%= Html.RadioButton(FieldType.Boolean + "DefaultValue", "true", Model.Item.DefaultValue == "true")%>
                    <%= Html.Resource("Core, Yes") %>&nbsp;
                    <%= Html.RadioButton(FieldType.Boolean + "DefaultValue", "false", Model.Item.DefaultValue == "false")%>
                    <%= Html.Resource("Core, No") %>&nbsp;
                    <%= Html.RadioButton(FieldType.Boolean + "DefaultValue", string.Empty, Model.Item.DefaultValue == string.Empty)%>
                    <%= Html.Resource("Core, NotAssigned") %>
                    <%//= Html.CheckBox(FieldType.Boolean + "DefaultValue", Model.Item.DefaultValue == "true" ? true : false)%>
                    <%=Html.ValidationMessage(FieldType.Boolean + "DefaultValue")%>
                </span>            
            </td>
            </tr>      
        <tr>
            <td class="tcolumna1"><%=Html.Resource("Core, BooleanCode") %></td>
            <td class="tcolumna2">
                <span id="<%= FieldType.Boolean  %>MaxValue"> 
                     <%=Html.TextBox(FieldType.Boolean + "MaxValue", Model.Item.MaxValue)%>  
                     <%= Html.Hidden("maxValue","") %>
                   <%-- <%= Html.TextBox(Model.Item.Type + "DependMetadata", "", Model.Item.MinValue)%>--%>
                    <%//= Html.CheckBox(FieldType.Boolean + "DefaultValue", Model.Item.DefaultValue == "true" ? true : false)%>
                    <%=Html.ValidationMessage(FieldType.Boolean + "MaxValue")%>
                </span>   
            </td>
        </tr>
    </table>
</div>