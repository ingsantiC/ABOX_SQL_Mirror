<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<Adapting.Network.Web.Models.Contents.FieldViewModel>" %>
<%@ Import Namespace="Adapting.Core.Metadata" %>
<%@ Import Namespace="Adapting.Core.Web.Metadata" %>
<style type="text/css">
    .group-item-defaultvalue
    {
        padding-left: 4px;
        padding-right: 0;
    }
</style>
<script type="text/javascript">

    $(document).ready(function () {

        $("#masterListCmb").change(function () {
            $("#MultipleMasterListDefaultValue-List").empty();
            createMasterListPopupOption_MultipleMasterListField('MultipleMasterListDefaultValueMasterList');
        });

        $('[name="saveButton"],[name="saveCloseButton"]').click(function (event) {
            var json = '[';
            var obj = $('div[id^="divMultipleMasterListDefaultValueMasterList_"]');
            $.each(obj, function (i, val) {
                json += createRow_MultipleMasterListField(val);
            });
            json = deleteLastChar(json);
            json += ']'
            if (json == "[]") json = "";
            $('#MultipleMasterListMinValue').val($("#masterListCmb").val());
            $('#MultipleMasterListDefaultValue').val(json);
        });

        initialAction_MultipleMasterListField();
    }); 

    function initialAction_MultipleMasterListField() {
        var rootMasterListId = $('#MultipleMasterListMinValue').val();
        $('#masterListCmb').val(rootMasterListId);
        createMasterListPopupOption_MultipleMasterListField('MultipleMasterListDefaultValueMasterList');
    }

    function createMasterListPopupOption_MultipleMasterListField(mainFieldName) {
        var fieldName = "MultipleMasterListDefaultValueMainPopUp";
        $("#" + fieldName + "-container").empty();
        $("#" + fieldName + "-container").append("<div id='div" + fieldName + "'>");
        $("#div" + fieldName).append('<input type="hidden" id="' + fieldName + '" name="' + fieldName + '" value="" />');
        $("#div" + fieldName).append('<a href="#" onclick="openMainMasterListPopUp_MultipleMasterListField(\''+mainFieldName+'\');return false;"> <%=Html.Resource("Core, AddEntity",new object[]{Html.Resource("Core, MasterListElement")}) %> </a>');
        $("#div" + fieldName).append("</div>");
        $("#" + fieldName + "-container").append("</div>");
    }

    function createRow_MultipleMasterListField(par) {
        var values = $(par).find('span>input[id^="internal"]');
        var row = '{type:"ml",values:[';
        $.each(values, function (i, val) {
            var value = val.value;
            if (value != null && value != '') {
                row += '"'+value + '",';
            }
        });
        row = deleteLastChar(row);
        row += ']},';
        return row;
    }

    function openMainMasterListPopUp_MultipleMasterListField(mainFieldName) {
        var popupId = "MultipleMasterListDefaultValueMasterList";
        var masterListId = $('#masterListCmb').val();
        if (masterListId != null && masterListId != "") {
            var selectedIds = idsByLastElementInSubLevel_MultipleMasterListField(mainFieldName, 1);
            createMasterListPopUp_MultipleMasterListField(masterListId, selectedIds, function () { addMasterListValue_MultipleMasterListField(popupId, masterListId); });
            openDialogPopupMasterListElements_MultipleMasterListField(popupId);
        } else {
            alert('No ha seleccionado una lista maestra.');
        }       
    }

    function openChildMasterListPopUp_MultipleMasterListField(mainFieldName, masterListId, level, subLevel) {
        var currentContainerMainItemId = "div" + mainFieldName + "_" + level;
        var itemsByLevel = $('#' + currentContainerMainItemId + ' > span[id^="span"]>input[id^="internal"]').slice(0, parseInt(subLevel) - 1);
        var baseSecuence = mainItemUniqueValue_MultipleMasterListField(itemsByLevel);
        var selectedIds = idsByLastElementInSubLevel_MultipleMasterListField(mainFieldName, subLevel, baseSecuence);
        createMasterListPopUp_MultipleMasterListField(masterListId, selectedIds, function () { addMasterListChildValue_MultipleMasterListField(mainFieldName, masterListId, level, subLevel); });
        openDialogPopupMasterListElements_MultipleMasterListField(mainFieldName);
    }

    function idsByLastElementInSubLevel_MultipleMasterListField(mainFieldName, subLevel, baseSecuence) {
        var nextSubLevel = (parseInt(subLevel) + 1);
        var elementsInSubLevelQuery = '#MultipleMasterListDefaultValue-List > [id^="div"]' +
                                                ':has([id^="span' + mainFieldName + '_' + nextSubLevel + '"]>[id^="internal"][value=""])' +
                                          ',#MultipleMasterListDefaultValue-List > [id^="div"]' +
                                                ':not(:has([id^="span' + mainFieldName + '_' + nextSubLevel + '"]))';
        var elementsInSubLevel = $(elementsInSubLevelQuery);
        var selectedIds = "";
        $.each(elementsInSubLevel, function (i, item) {
            if (baseSecuence != undefined) {
                var itemsByLevel = $(item).find('span[id^="span"]>input[id^="internal"]').slice(0,parseInt(subLevel)-1);
                var attemptedValue = mainItemUniqueValue_MultipleMasterListField(itemsByLevel);
                if (baseSecuence == attemptedValue) {
                    selectedIds += $(item).find('[id^="span' + mainFieldName + '_' + parseInt(subLevel) + '"]>[id^="internal"]').val() + ",";
                }
            } else {
                selectedIds += $(item).find('[id^="span' + mainFieldName + '_' + parseInt(subLevel) + '"]>[id^="internal"]').val() + ",";
            }
        });
        return selectedIds;
    }

    function createMasterListPopUp_MultipleMasterListField(masterListId, selectedIds, okFunction) {
        var fieldName = "MultipleMasterListDefaultValueMainPopUp";
        var popupId = "MultipleMasterListDefaultValueMasterList";
        $("#popup" + popupId).dialog({
            bgiframe: true,
            modal: true,
            open: function () { openPopupDialog_MultipleMasterListField(AppConfig.baseUrl + "Core/MasterListElementsExtension/ShowPopupMasterListElementMultipleSelection", 'popup' + popupId, '#h' + popupId, popupId, masterListId, selectedIds); },
            autoOpen: false,
            height: 666,
            width: 913,
            close: function () { $(this).dialog("destroy"); $(this).empty(); },
            buttons: {
                Cancel: function () { $(this).dialog('close'); },
                Ok: function () { okFunction(); $(this).dialog("close"); }
            }
        });
    }

    function addMasterListValue_MultipleMasterListField(mainFieldName, masterListId) {
        var selectedValues = $("#" + mainFieldName + "-picker-target-list > .row");
        $.each(selectedValues, function (i, item) {
            var selectedItemId = item.id.substr(item.id.lastIndexOf('_') + 1, item.id.length - item.id.lastIndexOf('_') - 1);
            var levelItems = $('div[id^="div' + mainFieldName + '_"]');
            var existingItem = existingMasterListValueSequence_MultipleMasterListField(levelItems, selectedItemId);
            if (!existingItem.length) {
                createPrimaryNode_MultipleMasterListField(mainFieldName, null, { id: selectedItemId, value: item.innerHTML }, true, masterListId);
            }
        });
    }

    function removeDefaultValueItem_MultipleMasterListField(idItemContainer) {
        $('#' + idItemContainer).fadeOut('slow', function () { $(this).remove(); });
    }

    function findMaxElement_MultipleMasterListField() {
        var max = 0;
        $("#MultipleMasterListDefaultValue-List > div").each(function () {
            var elementId = $(this).attr('id');
            var id = elementId.substr(elementId.lastIndexOf('_') + 1, elementId.length - elementId.lastIndexOf('_') - 1);
            var idInt = parseInt(id);
            if (idInt > max) {
                max = idInt;
            }
        });
        return max;
    }

    function addMasterListChildValue_MultipleMasterListField(mainFieldName, masterListId, level, subLevel) {        
        var selectedValues = $("#" + mainFieldName + "-picker-target-list > .row");
        if (selectedValues.length) {
            var valuesBase = createObjectsBaseByLevel_MultipleMasterListField(mainFieldName, level, subLevel);
            var selectedItemId = "";
            var selectedItemDisplayValue = "";
            var selectedItem = selectedValues[0];
            var selectedItemId = selectedItem.id.substr(selectedItem.id.lastIndexOf('_') + 1, selectedItem.id.length - selectedItem.id.lastIndexOf('_') - 1);
            var attemptedValue = buildAttemptedValue_MultipleMasterListField(mainFieldName, level, subLevel, selectedItemId);
            var levelItems = $('div[id^="div' + mainFieldName + '_"][id!="div' + mainFieldName + '_' + level + '"]');
            var existingItem = existingMasterListValueSequence_MultipleMasterListField(levelItems, attemptedValue);
            if (!existingItem.length) {               
                selectedItemDisplayValue = selectedItem.innerHTML;
                var internalGroupId = mainFieldName + "_" + subLevel + "-" + level;
                $("#selectedEntityName-" + internalGroupId).text('> ' + selectedItemDisplayValue);
                $("#internal" + internalGroupId).val(selectedItemId);
                if (!$('#clear' + internalGroupId).length) {
                    $('#link' + internalGroupId).after('<a id="clear' + internalGroupId + '" href="#" onclick="clearInternalNode_MultipleMasterListField(\'' + mainFieldName + '\',\'' + level + '\',\'' + subLevel + '\');return false;"  class="childMasterList" > (<%=Html.Resource("Core,Clear") %>) </a>');
                }
                CreateChildMasterList_MultipleMasterListField(selectedItemId, masterListId, level, subLevel, mainFieldName);
            }
            var selectedValuesAsObject = new Array();
            $.each(selectedValues, function (i, item) {
                if (i !== 0) {
                    var itemId = item.id.substr(item.id.lastIndexOf('_') + 1, item.id.length - item.id.lastIndexOf('_') - 1);
                    var itemValue = "> " + item.innerHTML;
                    selectedValuesAsObject[i - 1] = { id: itemId, value: itemValue, masterListId: masterListId };
                }
            });
            var node = $('#div' + mainFieldName + "_" + level);
            var indexReference = $('#MultipleMasterListDefaultValue-List > [id^="div"]').index(node) + 1;
            buildCopyItems_MultipleMasterListField(mainFieldName, valuesBase, selectedValuesAsObject, indexReference);
        }      
    }

    function createObjectsBaseByLevel_MultipleMasterListField(mainFieldName, level, roof) {
        var valuesResult = new Array();
        $('#div' + mainFieldName + "_" + level + '> span').each(function (i, item) {
            if(i<(roof-1)){
                var idValue = $(item).find('[id^="internal"]').val();
                var currentMasterListId = $(item).find('[id^="masterListId"]').val();
                if (idValue !== "") {
                    var value = $(item).find('[id^="selectedEntityName-"]').text();
                    valuesResult[i] = { id: idValue, value: value, masterListId: currentMasterListId };
                }
            }
        });
        return valuesResult;
    }

    function buildCopyItems_MultipleMasterListField(mainFieldName, baseSecuence, itemsToAdd, level) {
        var tmpLevel = level;
        $.each(itemsToAdd, function (i, item) {
            var levelItems = $('div[id^="div' + mainFieldName + '_"]');
            var attemtedValue = createUniqueValueByArray_MultipleMasterListField(baseSecuence, item.id);
            var existItem = existingMasterListValueSequence_MultipleMasterListField(levelItems, attemtedValue);
            if (!existItem.length) {
                createSecuence_MultipleMasterListField(mainFieldName, baseSecuence, item, tmpLevel);
                tmpLevel++;
            }
        });
    }

    function createUniqueValueByArray_MultipleMasterListField(array, lastId) {
        var result = "";
        $.each(array, function (i, item) {
            result += item.id + ",";
        });
        return result + lastId;
    }

    function createSecuence_MultipleMasterListField(mainFieldName, baseSecuence, itemToAdd, level) {
        if (baseSecuence.length) {
            var newLevel = createPrimaryNode_MultipleMasterListField(mainFieldName, level, baseSecuence[0], false, itemToAdd.masterListId);
            $.each(baseSecuence, function (i, item) {
                if (i != 0) {
                    createSecondaryNode_MultipleMasterListField(mainFieldName, newLevel, i + 1, item, false);
                }
            });
            createSecondaryNode_MultipleMasterListField(mainFieldName, newLevel, baseSecuence.length + 1, itemToAdd, true);
        }
    }

    function createSecondaryNode_MultipleMasterListField(mainFieldName, level, subLevel, item, createChild) {
        var internalGroupId = mainFieldName + "_" + subLevel + "-" + level;
        var currentContainerMainItemId = "div" + mainFieldName + "_" + level;
        $("#" + currentContainerMainItemId).append("<span class='group-item-defaultvalue' id='span" + internalGroupId + "'></span>");
        buildInternalSecondaryValue_MultipleMasterListField(internalGroupId, item.value, item.id, mainFieldName, item.masterListId, level, subLevel);
        $("#selectedEntityName-" + internalGroupId).text(item.value);
        $("#internal" + internalGroupId).val(item.id);
        $("#masterListId" + internalGroupId).val(item.masterListId);
        $('#link' + internalGroupId).after('<a id="clear' + internalGroupId + '" href="#" onclick="clearInternalNode_MultipleMasterListField(\'' + mainFieldName + '\',\'' + level + '\',\'' + subLevel + '\');return false;"  class="childMasterList" > (<%=Html.Resource("Core,Clear") %>) </a>');   
        if (createChild) {
            CreateChildMasterList_MultipleMasterListField(item.id, item.masterListId, level, subLevel, mainFieldName);
        }
    }

    function clearInternalNode_MultipleMasterListField(fieldNameBase, level, subLevel) {
        var currentContainerMainItemId = "div" + fieldNameBase + "_" + level;
        var attemptedItems = $('#' + currentContainerMainItemId + ' > span[id^="span"]>input[id^="internal"]:lt(' + (parseInt(subLevel) - 1) + ')');
        var attemptedValue = mainItemUniqueValue_MultipleMasterListField(attemptedItems);
        var levelItems = $('div[id^="div' + fieldNameBase + '_"][id!="div' + fieldNameBase + '_' + level + '"]');
        var existingItem = existingMasterListValueSequence_MultipleMasterListField(levelItems, attemptedValue);
        if (!existingItem.length) {
            var existingChildListItemsCount = $('#' + currentContainerMainItemId + ' > span[id^="span"]').length;
            for (var i = parseInt(subLevel) + 1; i <= existingChildListItemsCount; i++) {
                $('#span' + fieldNameBase + '_' + i + '-' + level).fadeOut('slow', function () { $(this).remove() });
            }
            var fieldName = fieldNameBase + "_" + subLevel + "-" + level;
            $('#span' + fieldNameBase + '_' + subLevel + '-' + level).fadeOut('slow', function () {
                $('#internal' + fieldName).val('');
                $('#selectedEntityName-' + fieldName).text('> <%=Html.Resource("Core,None") %>');
                $('#clear' + fieldName).remove();
                $(this).fadeIn('slow');
            });
        } else {
            alert('Ya existe una secuencia con los valores:\n' + valuePerIndex_MultipleMasterListField(existingItem[0]));
        }
    }

    function valuePerIndex_MultipleMasterListField(index) {
        var valueResult = "";
        $(index).find('span[id^="span"]>[id^="internal"][value!=""]').each(function (i, value) {
            valueResult += $(value).parent('span[id^="span"]').children('[id^="selectedEntityName-"]').text();
        });
        return valueResult;
    }

    function createPrimaryNode_MultipleMasterListField(mainFieldName, level, selectedItem, createChild, masterListId) {
        var max = findMaxElement_MultipleMasterListField();
        var newLevel = parseInt(max) + 1;
        var internalGroupId = mainFieldName + "_1-" + newLevel;
        var divItemId = "div" + mainFieldName + "_" + newLevel;
        var previousItemIndex=parseInt(level)-1;
        var previousItem = $('#MultipleMasterListDefaultValue-List > div[id^="div"]:eq(' + previousItemIndex + ')');
        
        var htmlToAdd = "<div id='" + divItemId + "'><span class='group-item-defaultvalue' id='span" + internalGroupId + "'></span></div>";
        if (previousItem.length) {
            previousItem.after(htmlToAdd);
        } else {
            $("#MultipleMasterListDefaultValue-List").append(htmlToAdd);
        }
        buildMainInternalValue_MultipleMasterListField(internalGroupId, " " + selectedItem.value + " ", selectedItem.id, masterListId);
        $('#' + divItemId).prepend('<a href="#" title="<%=Html.Resource("Core,Delete") %>" onclick="removeDefaultValueItem_MultipleMasterListField(\'' + divItemId + '\');return false;"><img alt=""  src=" <%=Url.Content("~/Content/Images/delete.png")%>"></a>');
        if (createChild) {
            CreateChildMasterList_MultipleMasterListField(selectedItem.id, masterListId, newLevel, 1, mainFieldName);
        }
        return newLevel;
    }

    function buildAttemptedValue_MultipleMasterListField(fieldName, level, subLevel, newValue) {
        var currentContainerMainItemId = "div" + fieldName + "_" + level;
        var currentSubLevelItem = $('#internal' + fieldName + '_' + subLevel + '-' + level);
        var currentSubLevelValue = currentSubLevelItem.val();
        currentSubLevelItem.val(newValue);
        var itemsByLevel = $('#' + currentContainerMainItemId + ' > span[id^="span"]>input[id^="internal"]');
        var attemptedValue = mainItemUniqueValue_MultipleMasterListField(itemsByLevel);
        currentSubLevelItem.val(currentSubLevelValue);
        return attemptedValue;
    }

    function existingMasterListValueSequence_MultipleMasterListField(levelItems, attemptedValue) {
        var arrayResult = new Array();
        var result = false;
        levelItems.each(function (i, value) {
            var itemsByLevel = $(value).find('span[id^="span"]>input[id^="internal"]');
            var currentMainItemUniqueValue = mainItemUniqueValue_MultipleMasterListField(itemsByLevel);
            if (attemptedValue == currentMainItemUniqueValue) {
                arrayResult[0] = value;
            }
        });
        return arrayResult;
    }

    function mainItemUniqueValue_MultipleMasterListField(itemsByLevel) {
        var itemUniqueValue = "";
        $(itemsByLevel).each(function (i, value) {
            if (value.value != null && value.value != "") {
                itemUniqueValue += value.value + ",";
            }
        });
        itemUniqueValue = deleteLastChar(itemUniqueValue);
        return itemUniqueValue;
    }

    function deleteLastChar(string) {
        var lastChar = string.charAt(string.length - 1);
        if (lastChar == ',') {
            string = string.substring(0, string.length - 1);
        }
        return string;
    }

    function CreateChildMasterList_MultipleMasterListField(reference, masterListId, level, subLevel, fieldName) {

        $.ajax({
            url: AppConfig.baseUrl + 'Core/Fields/GetChildMasterListData2',
            type: 'post',
            dataType: 'json',
            data: 'code=' + reference + '&masterListId=' + masterListId,
            success: function (data) {
                DeleteChildMasterList_MultipleMasterListField(fieldName, level, subLevel);
                if (data[1] != null) {
                    var currentContainerMainItemId = "div" + fieldName + "_" + level;
                    var newSubLevel = (parseInt(subLevel) + 1);
                    var newFieldName = fieldName + "_" + newSubLevel + "-" + level;
                    var newMasterListId = data[0].Id;
                    $("#" + currentContainerMainItemId).append("<span class=\"group-item-defaultvalue\" id='span" + newFieldName + "'></span>");
                    buildInternalSecondaryValue_MultipleMasterListField(newFieldName, '<%=Html.Resource("Core, None")%>', '', fieldName, newMasterListId, level, newSubLevel);
                }
            }
        });
    }

    function buildInternalSecondaryValue_MultipleMasterListField(internalGroupId, value, valueId, fieldName, masterListId, level, subLevel) {
        buildMainInternalValue_MultipleMasterListField(internalGroupId, '> ' + value, valueId, masterListId);
        var spanItem = $("#span" + internalGroupId);
        spanItem.append('<a id="link' + internalGroupId + '" href="#" onclick="openChildMasterListPopUp_MultipleMasterListField(\'' + fieldName + '\',\'' + masterListId + '\',\'' + level + '\',\'' + subLevel + '\');return false;"  class="childMasterList" > (<%=Html.Resource("Core, Edit")%>) </a>');
    }

    function buildMainInternalValue_MultipleMasterListField(internalGroupId, value, valueId, masterListId) {
        var spanItem = $("#span" + internalGroupId);
        spanItem.append("<input type='hidden' id='internal" + internalGroupId + "' name='internal" + internalGroupId + "' value='" + valueId + "'/>");
        spanItem.append("<input type='hidden' id='masterListId" + internalGroupId + "' name='masterListId" + internalGroupId + "' value='" + masterListId + "'/>");
        spanItem.append("<label id='selectedEntityName-" + internalGroupId + "'>" + value + "</label>");
    }

    function DeleteChildMasterList_MultipleMasterListField(fieldName, level, subLevel) {
        var currentContainerMainItemId = "div" + fieldName + "_" + level;
        var existingChildListItemsCount = $('#' + currentContainerMainItemId + ' > span[id^="span"]').length;
        for (i = (parseInt(subLevel) + 1); i <= existingChildListItemsCount; i++) {
            $('#span' + fieldName + '_' + i + '-' + level).remove();
        }
    }

    function openDialogPopupMasterListElements_MultipleMasterListField(fieldName) {
        $('.ui-dialog-buttonpane button:contains(Ok)').html($("#accept").val());
        $('.ui-dialog-buttonpane button:contains(Cancel)').html($("#cancel").val());
        $("#popup" + fieldName).dialog("open")
    }

    function openPopupDialog_MultipleMasterListField(url, dialog, idContainer, labelName, masterListId, selectedId) {
        $('.ui-dialog-buttonpane button:contains(Ok)').html($("#accept").val());
        $('.ui-dialog-buttonpane button:contains(Cancel)').html($("#cancel").val());
        var completeUrl = url + "?selectedIds=" + selectedId + "&popupName=" + labelName + "&masterListId=" + masterListId + "&labelName=" + labelName;
        $("#" + dialog).load(completeUrl);
    }

</script>
<div>
    <table class="grid">
        <%=Html.Hidden("defaultValue",Model.Item.DefaultValue) %>
        <%=Html.Hidden("MultipleMasterListDefaultValue", Model.Item.DefaultValue)%>
        <% if (Model.MasterList != null)
           { %>
        <tr id="<%= FieldType.MasterList %>TR">
            <td class="tcolumna1">
                <%=Html.Resource("Core, MasterList") %>
            </td>
            <td class="tcolumna2">
                <span id="MultipleMasterListFieldMinValueSpan">
                    <%= Html.DropDownList("masterListCmb", Model.MasterList, Html.Resource("Core, SelectList"), new { name = "masterList" })%>&nbsp;
                    <br />
                    <%=Html.ValidationMessage("MultipleMasterListMinValue")%>
                </span>
            </td>
        </tr>
        <%} %>
        <tr id="trDefaultValue">
            <td class="tcolumna1">
                <%=Html.Resource("Core, DefaultValue") %>
            </td>
            <td class="tcolumna2">
    
                <div id="popupMultipleMasterListDefaultValueMasterList" title="<%=Html.Resource("Core, SelectEntity",new object[]{Html.Resource("Core, Value")}) %>">
                </div>
                <span id="MultipleMasterListDefaultValue"><span id="MultipleMasterListDefaultValueMainPopUp-container">
                </span>
                    <br />
                    <input type="hidden" id="MultipleMasterListMinValue" name="MultipleMasterListMinValue" value="<%= Model.Id != 0 && !string.IsNullOrEmpty(Model.Item.MinValue) ? Model.Item.MinValue : "" %>" />
                    <span id="MultipleMasterListDefaultValue-List">
                        
                        <%
                            var mainMasterList = Model.Item.MasterList;
                            if (mainMasterList != null)
                            {
                                var level = 1;                              
                                var multipleMasterListField = Model.Item as MultipleMasterListField;

                                if(multipleMasterListField!=null){
                                    foreach (var references in multipleMasterListField.ListValues)
                                    {
                                        var currentList = mainMasterList;
                                        var subLevel = 1;
                                        var rootReference = string.Empty;
                                        foreach (var reference in references)
                                        {
                                            var fieldNameBase = "MultipleMasterListDefaultValueMasterList";
                                            var fieldName = string.Format("{0}_{1}", fieldNameBase,
                                                                      subLevel);
                                            if (subLevel == 1)
                                            {
                                            var rootElement = (from e in currentList.ListElements
                                                           where e.Code == reference
                                                           select e).FirstOrDefault();
                                            var rootNameResult = (rootElement != null && rootElement.Value != null) ? rootElement.Value.SingleString : "";                                        

                             %>
                                        <div id='divMultipleMasterListDefaultValueMasterList_<%=level %>'>
                                            <a title="<%=Html.Resource("Core,Delete") %>" href="#" onclick="removeDefaultValueItem_MultipleMasterListField('divMultipleMasterListDefaultValueMasterList_<%=level %>');return false;"><img alt="" src=" <%=Url.Content("~/Content/Images/delete.png")%>"/></a>
                                            <span id="span<%=fieldName%>-<%=level %>" class="group-item-defaultvalue">
                                                <input type="hidden" id="internal<%=fieldName%>-<%=level %>" name="internal<%=fieldName%>-<%=level %>" value="<%=reference%>" />
                                                <label id="selectedEntityName-<%=fieldName%>-<%=level %>"><%=string.IsNullOrEmpty(rootNameResult)?"Ninguno":rootNameResult%></label>
                                            </span>
                              <%
                                    }
                                    else
                                    {
                                        var result =
                                            (currentList).ListElements.Where(
                                                x => x.Code == rootReference && x.ChildList != null).
                                                SingleOrDefault();

                                        if (result != null)
                                        {                                        
                                            currentList = result.ChildList;
                                            %>
                                        <span id='span<%=fieldName%>-<%=level %>' class="group-item-defaultvalue">
                                            <input type="hidden" id="internal<%=fieldName%>-<%=level %>" name="internal<%=fieldName%>-<%=level %>" value="<%=reference%>">
                                            <input type="hidden" id="masterListId<%=fieldName%>-<%=level %>" name="masterListId<%=fieldName%>-<%=level %>" value="<%=currentList.Id %>">
                                            <%
                                            var name =
                                                result.ChildList.ListElements.Where(x => x.Code == reference).
                                                    FirstOrDefault().Value.SingleString;%>
                                            <label id="selectedEntityName-<%=fieldName%>-<%=level %>"><%=string.Format("> {0}",name)%></label>
                                            <a id="link<%=fieldName %>-<%=level %>" href="#" onclick="openChildMasterListPopUp_MultipleMasterListField('<%=fieldNameBase %>','<%=currentList.Id %>','<%=level %>','<%=subLevel %>');return false;"  class='childMasterList' > (<%=Html.Resource("Core,Edit") %>) </a>
                                            <a id="clear<%=fieldName %>-<%=level %>" href="#" onclick="clearInternalNode_MultipleMasterListField('<%=fieldNameBase %>','<%=level %>','<%=subLevel %>');return false;"  class='childMasterList' > (<%=Html.Resource("Core,Clear") %>) </a>
                                        </span>
                                        <%
                                        }
                                    }

                                    rootReference = reference;
                                    subLevel++;
                                }
                                
                                %>
                                <script type="text/javascript">
                                    $(document).ready(function () {
                                        CreateChildMasterList_MultipleMasterListField('<%=rootReference%>', '<%=currentList.Id%>', '<%=level %>', '<%=subLevel-1%>', 'MultipleMasterListDefaultValueMasterList');
                                    });
                                </script>            
                                </div>
                                <%
                                        level++;
                                    }                               
                            }
                            }%>
                    </span>
                    <%=Html.ValidationMessage(FieldType.MasterList + "DefaultValue")%>
                </span>
            </td>
        </tr>
    </table>
</div>
