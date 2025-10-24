<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<Adapting.Network.Web.Models.Contents.FieldViewModel>" %>
<%@ Import Namespace="Adapting.Core.Web.Metadata"%>
<script>
    $(document).ready(function () {
        updateDefaultValue();
        $('[name="saveButton"],[name="saveCloseButton"]').click(function (event) {
            var defaultValue = "";
            if ($("#DefaultValue_list").val() != "") {
                defaultValue += "list=" + $("#DefaultValue_list").val();
                if($("#DefaultValue_date").val() != ""){
                    defaultValue += "|date=" + $("#DefaultValue_date").val();
                }
                if($("#DefaultValue_reason").val() != ""){
                    defaultValue += "|reason=" + $("#DefaultValue_reason").val();
                }                
            }
            $("#<%=Model.Item.Type%>DefaultValue").val(defaultValue);
        });
    });
    function updateDefaultValue() {
        var defaultValue = $("[name='<%=Model.Item.Type%>DefaultValue']").val();
        $.each(defaultValue.split('|'), function (i, e) {
            if (e.includes("list=")) {
                $("#DefaultValue_list").val(e.replace("list=",""));
            };
            if (e.includes("date=")) {
                $("#DefaultValue_date").val(e.replace("date=",""));
            };
            if (e.includes("reason=")) {
                $("#DefaultValue_reason").val(e.replace("reason=",""));
            };
        })
    }
</script>
<div>
    <table class="grid">
       <tr id="trDefaultValue">
            <td class="tcolumna1">
                Valor por defecto:</td>
            <td class="tcolumna2">
                <table>
                    <%=Html.Hidden(Model.Item.Type + "DefaultValue",Model.Item.DefaultValue) %>
                    <tr>
                        <td style="width: 100px;">
                            <%=Html.Resource("Core, RiskIndex")%>:
                        </td>
                        <td>
                            <%=Html.DropDownList("DefaultValue_list", new SelectList(new InfoRiskAssessmentField().GetList(), "key", "value", ""), new {style="width: 160px"})%>
                            <%=Html.ValidationMessage("DefaultValue_list")%>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <%=Html.Resource("Core, MotiveAction")%>:
                        </td>
                        <td>
                            <span id="<%= Model.Item.Type %>DefaultValueReasonSpan" >                    
                                <%= Html.TextArea("DefaultValue_reason", "", 5, 20, new { style = "width: 40%;margin-left: 4px" })%>
                                <%=Html.ValidationMessage("DefaultValue_reason")%>
                            </span>                             
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <%=Html.Resource("Core, DateToExpire")%>:
                        </td>
                        <td>
                            <span id="<%= Model.Item.Type %>DefaultValueDateSpan" >                    
                                <%=Html.TextBox("DefaultValue_date", "", new {style="width: 150px"})%>
                                <%=Html.ValidationMessage("DefaultValue_date")%>
                            </span>
                        </td>
                    </tr>
                </table>                
            </td>
        </tr>
        <tr id="trMinValue">
            <td class="tcolumna1">
                Colores de Indices:
            </td>
            <td class="tcolumna2">
                <%= Html.TextBox(Model.Item.Type + "MinValue", Model.Item.MinValue)%>
                <%=Html.ValidationMessage(Model.Item.Type + "MinValue")%>
            </td>
        </tr>
    </table>
</div>

