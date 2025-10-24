<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<Adapting.Network.Web.Models.Contents.FieldViewModel>" %> 
<%@ Import Namespace="Adapting.Core.Membership" %>
<%@ Import Namespace="Adapting.Core.Web.Extensions" %> 
<%@ Import Namespace="Adapting.Core.Metadata" %> 
<%@ Import Namespace="Adapting.Network.Web.Helpers" %> 
<%@ Import Namespace="Adapting.Core.Web.Metadata" %> 

<script type="text/javascript">
    
    function updateMinValue(type) {
        if ($("#" + type + "MinValueCheck").is(':checked')) {
            $("#" + type + "MinValue").val("true");
        } else {
            $("#" + type + "MinValue").val("false");
        }
    }

    function updateMaxValue(type) {
        if ($("#" + type + "MaxValueCheck").is(':checked')) {
                $("#" + type + "MaxValue").val("true");
            } else {
                $("#" + type + "MaxValue").val("false");
            }
    }
</script>

<div>

  <table class="grid">
          <tr id="<%= Model.Item.Type %>Min" >
              <td class="tcolumna1"><%= Html.Resource("Core, SignFile")%>:</td>
              <td class="column2"><%=Html.CheckBox(Model.Item.Type+"MinValueCheck",Model.Item.MinValue == "true",new {onclick="updateMinValue('"+Model.Item.Type+"')"}) %></td>
              <%=Html.Hidden(Model.Item.Type + "MinValue", Model.Item.MinValue) %>
              </tr>
      <tr id="<%= Model.Item.Type %>max">
              <td class="tcolumna1"><%= Html.Resource("Core, SignWithFileInServer")%>:</td>
              <td class="column2"><%=Html.CheckBox(Model.Item.Type+"MaxValueCheck",Model.Item.MaxValue == "true",new {onclick="updateMaxValue('"+Model.Item.Type+"')"}) %></td>
              <%=Html.Hidden(Model.Item.Type + "MaxValue", Model.Item.MaxValue) %>
          </tr>
          <tr id="trDefaultValue" >
              <td class="tcolumna1"><%=Html.Resource("Core, DefaultValue")%>:</td>
              <td class="tcolumna2">
                     <span id="<%= Model.Item.Type %>DefaultValueSpan" >                    
                    <%= Html.TextBox(Model.Item.Type + "DefaultValue", Model.Item.RawDefaultValue)%>
                    <%=Html.ValidationMessage(Model.Item.Type + "DefaultValue")%>
                </span>     
              </td>
          </tr>
  </table>

</div>