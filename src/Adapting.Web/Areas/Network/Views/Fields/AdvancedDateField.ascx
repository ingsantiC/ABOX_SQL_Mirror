<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<Adapting.Network.Web.Models.Contents.FieldViewModel>" %>
<%@ Import Namespace="Adapting.Core.Web.Metadata" %>
<link href="<%=Url.Content("~/Content/Css/adapting.ui.timepicker.css") %>" rel="stylesheet" type="text/css" />

<%= Html.AddScript(Url.Content("~/Content/Javascript/jquery-timepicker-addon.js"))%>
<script type="text/javascript">
    function ApplyChangesAfterEnableQuantifyTime() {
        $("#AdvancedDateFieldDefaultDays").slider("option", "disabled", false);
        $("#AdvancedDateFieldDefaultMonths").slider("option", "disabled", false);
        $("#AdvancedDateFieldDefaultYears").slider("option", "disabled", false);

        var selectedModeQuantifyTime = $('#AdvancedDateFieldDefaultDays').parents('table').find('#timeModeSelect');
        selectedModeQuantifyTime.attr('disabled', false);
        AssignOneOfTwoValues(selectedModeQuantifyTime.val(), 'AdvancedDateMaxValue', 1);
        DisableDateOrTimePicker('#AdvancedDateDefaultValue', true);
        ExchangeAdvancedDateFieldDefaultValue();
    }

    function ApplyChangesAfterDisableQuantifyTime() {

        $('#AdvancedDateFieldDefaultDays').parents('table').find('#timeModeSelect').attr('disabled', true);

        $('#AdvancedDateFieldDefaultDays').slider("option", "disabled", true);
        $("#AdvancedDateFieldDefaultDays").slider("option", "value", 0);
        $("#daysAmount").val('');

        $('#AdvancedDateFieldDefaultMonths').slider("option", "disabled", true);
        $("#AdvancedDateFieldDefaultMonths").slider("option", "value", 0);
        $("#monthsAmount").val('');

        $('#AdvancedDateFieldDefaultYears').slider("option", "disabled", true);
        $("#AdvancedDateFieldDefaultYears").slider("option", "value", 0);
        $("#yearsAmount").val('');
        DisableDateOrTimePicker('#AdvancedDateDefaultValueTmp', false);
        ExchangeAdvancedDateFieldDefaultValue();
        /**/
        var selectedHourFormat = $("#AdvancedDateMinValueHourFormat option:selected").val();
        var isNewValueWithHour = (selectedHourFormat != 'without');
        ChangeDatePickerDefaultValueByNewHourFormat(isNewValueWithHour, 'AdvancedDateDefaultValue');
        /**/

    }

    function AssignOneOfTreeValues(value, nodeId, pos) {
        var index = parseInt(pos);
        if (index >= 3) return;

        var node = $('#' + nodeId);
        var data = node.val().split('||');
        var longitud = parseInt(data.length);

        switch (longitud) {
            case 3:
                data[index] = value;
                node.val(data[0] + '||' + data[1] + '||' + data[2]);
                break;
            case 2:
                if (index == 0) {
                    node.val(value + '||' + data[0] + '||' + data[1]);
                }
                if (index == 1) {
                    node.val(data[0] + '||' + value + '||' + data[1]);
                }
                if (index == 2) {
                    node.val(data[0] + '||' + data[1] + '||' + value);
                }
                break;
            case 1:
                if (index == 0) {
                    node.val(value + '||' + data[0] + '||' + '0');
                }
                if (index == 1) {
                    node.val(data[0] + '||' + value + '||' + '0');
                }
                if (index == 2) {
                    node.val(data[0] + '||' + '0' + '||' + value);
                }
                break;
            default:
                node.val('0' + '||' + '0' + '||' + '0');
                break;
        }
    }

    function AssignOneOfTwoValues(value, nodeId, pos) {
        var index = parseInt(pos);
        if (index >= 2) return;

        var node = $('#' + nodeId);
        var data = node.val().split('||');
        var longitud = parseInt(data.length);

        switch (longitud) {
            case 2:
                data[index] = value;
                node.val(data[0] + '||' + data[1]);
                break;
            case 1:
                if (index == 0) {
                    node.val(value + '||' + data[0]);
                } else {
                    node.val(data[0] + '||' + value);
                }
                break;
            default:
                if (index == 0) {
                    node.val(value + '||' + '');
                } else {
                    node.val('' + '||' + value);
                }
                break;
        }
    }

    function AssignTwoValuesToNodes(sourceId, nodeId1, nodeId2) {
        nodeSource = $('#' + sourceId);
        var data = nodeSource.val().split('||');
        var longitud = parseInt(data.length);
        var node1 = $('#' + nodeId1);
        var node2 = $('#' + nodeId2);
        switch (longitud) {
            case 2:
                node1.val(data[0]);
                node2.val(data[1]);
                break;
            default:
                var defaultDateFormat = $("#AdvancedDateMinValueDateFormat option:selected").val();
                var defaultHourFormat = $("#AdvancedDateMinValueHourFormat option:selected").val();
                nodeSource.val(defaultDateFormat + "||" + defaultHourFormat);
                break;
        }
    }

    function AssignThreeValuesToNodes(sourceId, nodeId1, nodeId2, nodeId3) {
        nodeSource = $('#' + sourceId);
        var data = nodeSource.val().split('||');
        var longitud = parseInt(data.length);
        var node1 = $('#' + nodeId1);
        var node2 = $('#' + nodeId2);
        var node3 = $('#' + nodeId3);
        switch (longitud) {
            case 3:
                node1.val(data[0]);
                node2.val(data[1]);
                node3.val(data[2]);
                break;
            case 2:
                node1.val(data[0]);
                node2.val(data[1]);
                node3.val('0');
                break;
            case 1:
                node1.val(data[0]);
                node2.val('0');
                node3.val('0');
                break;
            default:
                break;
        }
    }

    function AssignThreeValuesToNodesSlider(sourceId, nodeId1, nodeId2, nodeId3) {
        nodeSource = $('#' + sourceId);
        var data = nodeSource.val().split('||');
        var longitud = parseInt(data.length);
        var node1 = $('#' + nodeId1);
        var node2 = $('#' + nodeId2);
        var node3 = $('#' + nodeId3);
        switch (longitud) {
            case 3:
                node1.slider("option", "value", data[0]);
                node2.slider("option", "value", data[1]);
                node3.slider("option", "value", data[2]);
                break;
            case 2:
                node1.slider("option", "value", data[0]);
                node2.slider("option", "value", data[1]);
                node3.slider("option", "value", '0');
                break;
            case 1:
                node1.slider("option", "value", data[0]);
                node2.slider("option", "value", '0');
                node3.slider("option", "value", '0');
                break;
            default:
                break;
        }
    }

    function AssignValuesQuantifyEnabledAndTimeMode(sourceId, nodeId1, nodeId2) {
        nodeSource = $('#' + sourceId);
        var data = nodeSource.val().split('||');
        var longitud = parseInt(data.length);
        var node1 = $('#' + nodeId1);
        var node2 = $('#' + nodeId2);
        switch (longitud) {
            case 2:
                if (data[0] == 'true') {
                    node1.attr('checked', true);
                } else {
                    node1.removeAttr("checked");
                }
                node2.val(data[1]);
                break;
            case 1:
                if (data[0] == 'true') {
                    node1.attr('checked', true);
                } else {
                    node1.removeAttr("checked");
                }
                node2.val(data[0]);
                break;
            default:
                break;
        }
        if (node1.is(':checked')) {
            var defaultValue = $('#AdvancedDateDefaultValue').val();
            ApplyChangesAfterEnableQuantifyTime();
            $('#AdvancedDateDefaultValue').val(defaultValue);

            AssignThreeValuesToNodes('AdvancedDateDefaultValue', 'daysAmount', 'monthsAmount', 'yearsAmount');
            AssignThreeValuesToNodesSlider('AdvancedDateDefaultValue', 'AdvancedDateFieldDefaultDays', 'AdvancedDateFieldDefaultMonths', 'AdvancedDateFieldDefaultYears');
            //$("#daysAmount").val(defaultValue);
            //$("#AdvancedDateFieldDefaultDays").slider("option", "value", defaultValue);
        }
    }

    function ChangeDatePickerDefaultValueByNewHourFormat(isNewValueWithHour, nodeId) {
        var pickerNode = $('#' + nodeId);

        if (isNewValueWithHour) {
            pickerNode.datepicker('destroy');
            pickerNode.datetimepicker({ showOn: 'both', buttonImage: '/Content/Images/calendar.png', buttonImageOnly: true, timeText: '<%=Html.Resource("Core, Hour")%>', hourText: '<%=Html.Resource("Core, Hour")%>', minuteText: '<%=Html.Resource("Core, Minute")%>', closeText: '<%=Html.Resource("Core, Accept")%>', currentText: '<%=Html.Resource("Core, Now")%>' });
        } else {
            pickerNode.datetimepicker('destroy');
            pickerNode.datepicker({ showOn: 'both', buttonImage: '/Content/Images/calendar.png', buttonImageOnly: true });
        }
    }

    function CreateOptionApplyAfterOrBeforeDate() {
        DisableDateOrTimePicker('#AdvancedDateDefaultValue', false);
        $('#checkDefaultDays').attr('checked', false);
        $('#AdvancedDateFieldDefaultDays').slider("option", "disabled", true);
        $('#AdvancedDateFieldDefaultDays').parents('table').find('#timeModeSelect').attr('disabled', true);

        $('#checkDefaultDays').click(function () {
            var isChecked = $('#checkDefaultDays').is(':checked');
            if (isChecked) {
                ApplyChangesAfterEnableQuantifyTime();
            } else {
                ApplyChangesAfterDisableQuantifyTime();
            }
            AssignOneOfTwoValues(isChecked, 'AdvancedDateMaxValue', 0);
        });
    }

    function CreateSliderDefaultQuantifyTime() {
        $("#AdvancedDateFieldDefaultDays").slider({
            value: 0,
            min: 0,
            max: 29,
            step: 1,
            disabled: true,
            slide: function (event, ui) {
                $("#daysAmount").val(ui.value);
                AssignOneOfTreeValues(ui.value, 'AdvancedDateDefaultValue', 0);
            }
        });
        $("#daysAmount").attr("disabled", true);

        $("#AdvancedDateFieldDefaultMonths").slider({
            value: 0,
            min: 0,
            max: 12,
            step: 1,
            disabled: true,
            slide: function (event, ui) {
                $("#monthsAmount").val(ui.value);
                AssignOneOfTreeValues(ui.value, 'AdvancedDateDefaultValue', 1);
            }
        });
        $("#monthsAmount").attr("disabled", true);

        $("#AdvancedDateFieldDefaultYears").slider({
            value: 0,
            min: 0,
            max: 29,
            step: 1,
            disabled: true,
            slide: function (event, ui) {
                $("#yearsAmount").val(ui.value);
                AssignOneOfTreeValues(ui.value, 'AdvancedDateDefaultValue', 2);
            }
        });
        $("#yearsAmount").attr("disabled", true);
    }

    function DisableDateOrTimePicker(datepickerId, flag) {
        if (flag) {
            $(datepickerId).attr('disabled', true);
            $(datepickerId).val('');
            $(datepickerId).parent().children('img.ui-datepicker-trigger').hide();
        } else {
            $(datepickerId).attr('disabled', false);
            $(datepickerId).parent().children('img.ui-datepicker-trigger').show();
        }
    }

    function ExchangeAdvancedDateFieldDefaultValue() {
        var advancedDateDefaultValueTmp = $("#AdvancedDateDefaultValueTmp");
        var advancedDateDefaultValue = $("#AdvancedDateDefaultValue");
        advancedDateDefaultValueTmp.val('');
        advancedDateDefaultValue.val('');
        advancedDateDefaultValue.attr('id', 'AdvancedDateDefaultValueTmp');
        advancedDateDefaultValue.attr('name', 'AdvancedDateDefaultValueTmp');
        advancedDateDefaultValueTmp.attr('id', 'AdvancedDateDefaultValue');
        advancedDateDefaultValueTmp.attr('name', 'AdvancedDateDefaultValue');
    }

    function InitializeTimeFormatSelectEvents() {
        $('#AdvancedDateMinValueDateFormat').change(
            function () {
                AssignOneOfTwoValues($(this).val(), 'AdvancedDateMinValueFormatDateAndHour', 0);
            }
        );

        $('#AdvancedDateMinValueHourFormat').change(
            function () {
                AssignOneOfTwoValues($(this).val(), 'AdvancedDateMinValueFormatDateAndHour', 1);
            }
        );
    }

    function InitializeValue() {
        AssignTwoValuesToNodes('AdvancedDateMinValueFormatDateAndHour', 'AdvancedDateMinValueDateFormat', 'AdvancedDateMinValueHourFormat');
        var selectedHourFormat = $("#AdvancedDateMinValueHourFormat option:selected").val();
        var isNewValueWithHour = selectedHourFormat != 'without';
        ChangeDatePickerDefaultValueByNewHourFormat(isNewValueWithHour, 'AdvancedDateDefaultValue');
        AssignValuesQuantifyEnabledAndTimeMode('AdvancedDateMaxValue', 'checkDefaultDays', 'timeModeSelect');
        var selectedModeQuantifyTime = $('#AdvancedDateFieldDefaultDays').parents('table').find('#timeModeSelect');
        selectedModeQuantifyTime.change(function () {
            AssignOneOfTwoValues($(this).val(), 'AdvancedDateMaxValue', 1);
        });
    }

    function InitializeValueWhenError() {
        var defaultValueElement = $('#AdvancedDateDefaultValue');
        var defaultValue = defaultValueElement.val();
        var isChecked = $('#checkDefaultDays').is(':checked');
        var splittedDefaulValue = defaultValue.split('||');
        var length = parseInt(splittedDefaulValue.length);
        if (!isChecked && length > 1) {
            defaultValueElement.val('');
        }
    }

    $(document).ready(function () {

        CreateOptionApplyAfterOrBeforeDate();

        CreateSliderDefaultQuantifyTime();

        InitializeValue();

        InitializeTimeFormatSelectEvents();

        InitializeValueWhenError();

        var previous;
        $("#AdvancedDateMinValueHourFormat").focus(function () {
            previous = this.value;
        }).change(function () {
            var isChecked = $('#checkDefaultDays').is(':checked');
            /**/
            if (!isChecked) {/**/
                var selectedHourFormat = $("#AdvancedDateMinValueHourFormat option:selected").val();
                var isOldValueWithHour = (previous != 'without');
                var isNewValueWithHour = (selectedHourFormat != 'without');
                if (isOldValueWithHour != isNewValueWithHour) {
                    ChangeDatePickerDefaultValueByNewHourFormat(isNewValueWithHour, 'AdvancedDateDefaultValue');
                    $('#AdvancedDateDefaultValue').val('');
                }
                /**/
            } /**/
            $("#AdvancedDateMinValueFormatDateAndHour").blur();
        });
        $('[name^="save"][name$="Button"]').mouseenter(function () {
            var result = $("#AdvancedDateMinValueFormatDateAndHour").val();
            
            $("#AdvancedDateMinValue").val(result + "," + GetLimitedValue("Up") + "," + GetLimitedValue("Down"));
        });
    });
    function GetLimitedValue(upOrDown) {
        /* esto no se esta usando de momento $("#metadataCodeLimited" + upOrDown).val() */ 
        var search = $("#activeLimited" + upOrDown).is(':checked') + "||||" + $("#daysLimited" + upOrDown).val() + "||" + $("#monthsLimited" + upOrDown).val() + "||" + $("#yearsLimited" + upOrDown).val();
        return search;
    }
</script>

<div>
    <table class="grid">
        <tr id="trAdvancedDateFormat">
            <td class="tcolumna1">
                <%=String.Format("{0} {1} {2}",Html.Resource("Core, Format"), Html.Resource("Core, of") , Html.Resource("Core, Date"))%>
            </td>
            <td class="tcolumna2">
                <%=AdvancedDateField.DropDownDateFormats(Html, "AdvancedDateMinValueDateFormat")%>
            </td>
        </tr>
        <tr id="tr1">
            <td class="tcolumna1">
                <%=String.Format("{0} {1} {2}",Html.Resource("Core, Format"), Html.Resource("Core, of") , Html.Resource("Core, Hour"))%>
            </td>
            <td class="tcolumna2">
                <%=AdvancedDateField.DropDownHourFormats(Html, "AdvancedDateMinValueHourFormat")%>
            </td>
        </tr>
        <tr id="trDefaultValue">
            <td class="tcolumna1">
                <%=Html.Resource("Core, DefaultValue") %>
            </td>
            <td class="tcolumna2">
                <span id="AdvancedDateFieldDefaultValueSpan">
                    <%=Html.DatePicker("AdvancedDateDefaultValue", (object)(Model.Id != 0 && !string.IsNullOrEmpty(Model.Item.DefaultValue) ? Model.Item.DefaultValue : ""))%>
                    <%=Html.ValidationMessage("AdvancedDateDefaultValue")%>
                </span>
            </td>
        </tr>
        <tr id="trDefaultDays">
            <td class="tcolumna1">
                <%=Html.CheckBox("checkDefaultDays") %>
            </td>
            <td class="tcolumna2">
                <input id="AdvancedDateDefaultValueTmp" type="hidden" name="AdvancedDateDefaultValueTmp"
                    value="" />
                <%=Html.Hidden("AdvancedDateMinValue",Model.Item.MinValue) %>
                <input id="AdvancedDateMinValueFormatDateAndHour" type="hidden" name="AdvancedDateMinValueFormatDateAndHour" value="<%= Model.Id != 0 && !string.IsNullOrEmpty(((AdvancedDateField)Model.Item).GetFormatDateAndHour()) ? ((AdvancedDateField)Model.Item).GetFormatDateAndHour() : "" %>" />
                <input id="AdvancedDateMaxValue" type="hidden" name="AdvancedDateMaxValue" value="<%=Model.Id != 0 && !string.IsNullOrEmpty(Model.Item.MaxValue) ? Model.Item.MaxValue : "" %>" />
                <%=AdvancedDateField.DropDownTimeModeOptions(Html, "timeModeSelect")%>
                <table style="text-align: right;">
                    <tr>
                        <td style="width: 165px;">
                            <div id="AdvancedDateFieldDefaultDays" style="width: 160px;">
                            </div>
                        </td>
                        <td class="tcolumna2">
                            <label for="daysAmount">
                                Dias:</label>
                            <input type="text" id="daysAmount" style="border: 0; color: #f6931f; font-weight: bold;" />
                        </td>
                    </tr>

                    <tr>
                        <td style="width: 165px;">
                            <div id="AdvancedDateFieldDefaultMonths" style="width: 160px;">
                            </div>
                        </td>
                        <td class="tcolumna2">
                            <label for="mountsAmount">
                                Meses:</label>
                            <input type="text" id="monthsAmount" style="border: 0; color: #f6931f; font-weight: bold;" />
                        </td>
                    </tr>

                    <tr>
                        <td style="width: 165px;">
                            <div id="AdvancedDateFieldDefaultYears" style="width: 160px;">
                            </div>
                        </td>
                        <td class="tcolumna2">
                            <label for="yearsAmount">
                                Años:</label>
                            <input type="text" id="yearsAmount" style="border: 0; color: #f6931f; font-weight: bold;" />
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td class="tcolumna1"><%=Html.Resource("Core, LimitedUP") %></td>
            <td class="tcolumna2">
                <table style="text-align: left;">
                    <tr>
                        <td><%=Html.CheckBox("activeLimitedUp",((AdvancedDateField)Model.Item).IsActiveLimitedUp()) %>
                            <%--<%=Html.Resource("Core, MetadataCode") %>: <%=Html.TextBox("metadataCodeLimitedUp",((AdvancedDateField)Model.Item).GetMetadataCodeLimitedUp()) --%></td>
                    </tr>
                    <tr>
                        <td class="tcolumna2">
                            <%=Html.Resource("Core, Days") %>:
                            <%=Html.NumberBox("daysLimitedUp",((AdvancedDateField)Model.Item).GetDayLimitedUp()) %>
                        </td>
                    </tr>
                    <tr>
                        <td class="tcolumna2">
                            <%=Html.Resource("Core, Months") %>:
                            <%=Html.NumberBox("monthsLimitedUp",((AdvancedDateField)Model.Item).GetMonthLimitedUp()) %>
                        </td>
                    </tr>
                    <tr>
                        <td class="tcolumna2">
                            <%=Html.Resource("Core, Years") %>:
                            <%=Html.NumberBox("yearsLimitedUp",((AdvancedDateField)Model.Item).GetYearLimitedUp()) %>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td class="tcolumna1"><%=Html.Resource("Core, LimitedDown") %></td>
            <td class="tcolumna2">
                <table style="text-align: left;">
                    <tr>
                        <td><%=Html.CheckBox("activeLimitedDown",((AdvancedDateField)Model.Item).IsActiveLimitedDown()) %>
                            <%--<%=Html.Resource("Core, MetadataCode") %>: <%=Html.TextBox("metadataCodeLimitedDown",((AdvancedDateField)Model.Item).GetMetadataCodeLimitedDown()) --%></td>
                    </tr>
                    <tr>
                        <td class="tcolumna2">
                            <%=Html.Resource("Core, Days") %>:
                            <%=Html.NumberBox("daysLimitedDown",((AdvancedDateField)Model.Item).GetDayLimitedDown()) %>
                        </td>
                    </tr>
                    <tr>
                        <td class="tcolumna2">
                            <%=Html.Resource("Core, Months") %>:
                            <%=Html.NumberBox("monthsLimitedDown",((AdvancedDateField)Model.Item).GetMonthLimitedDown()) %>
                        </td>
                    </tr>
                    <tr>
                        <td class="tcolumna2">
                            <%=Html.Resource("Core, Years") %>:
                            <%=Html.NumberBox("yearsLimitedDown",((AdvancedDateField)Model.Item).GetYearLimitedDown()) %>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
</div>
