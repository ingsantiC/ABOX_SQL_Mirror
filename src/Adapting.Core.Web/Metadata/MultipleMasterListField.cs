using Adapting.Common.Util;

namespace Adapting.Core.Web.Metadata{

    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web.Mvc;
    using Core.Attributes;
    using Core.Contents;
    using Core.Metadata;
    using Extensions;
    using Microsoft.Practices.ServiceLocation;
    using Newtonsoft.Json.Linq;

    [FieldImpl("MultipleMasterList", Description = "Lista maestra con selección múltiple")]
    public class MultipleMasterListField : Field
    {
        public override string Type
        {
            get { return FieldType.MultipleMasterList; }
        }

        public override IDictionary<string, string> ValidateDefinition()
        {
            var result = new Dictionary<string, string>();
            if (String.IsNullOrEmpty(MinValue))
            {
                result.Add("MinValue", "No ha seleccionado una lista valida.");
            }

            return result;
        }

        public override string ValidateValue(string attemptedValue)
        {
            if (this.Compulsory && String.IsNullOrEmpty(attemptedValue))
            {
                return System.Web.HttpContext.Current.Resource("Core,NotEmpty");
            }
            return String.Empty;
        }

        public override object Clone()
        {
            var multipleMasterList = new MultipleMasterListField();
            return CloneValues(multipleMasterList);
        }

        public override MvcHtmlString DrawHtml(HtmlHelper helper, Field field, FieldValue fieldValue, StaticContent content)
        {
            UrlHelper urlHelper = new UrlHelper(helper.ViewContext.RequestContext);
            var mainFieldName = string.Format("field{0}_{1}", field.Id, field.Schema.Id);
            var html = "<div id=\"popup" + mainFieldName + "\" title=\"" +
                       helper.Resource("Core, SelectEntity", new object[] { helper.Resource("Core, Value") }) +
                       "\"></div>" +
                       "<span id=\"mainContainer" + mainFieldName + "\">" +
                       "<span id=\"" + mainFieldName + "popup-container\"></span><br/>" +
                       "<span id=\"" + mainFieldName + "-List\">";
            var mainMasterList = MasterList;
            if (mainMasterList != null)
            {
                html += "<input type=\"hidden\" id=\"rootMasterListId" + mainFieldName + "\" name=\"rootMasterListId" + mainFieldName + "\" value=\"" +
                    mainMasterList.Id + "\" />";
                html += "<input type=\"hidden\" id=\"" + mainFieldName + "\" name=\"" + mainFieldName + "\" value=\"\" />";
                var level = 1;
                var listValuesMasetrlist = ParseJsonToListValues(fieldValue.Value);
                foreach (var references in listValuesMasetrlist)
                {
                    var currentList = mainMasterList;
                    int subLevel = 1;
                    var rootReference = string.Empty;
                    html += "<div id='div" + mainFieldName + "_" + level + "'>";
                    var isAnyValue = false;
                    foreach (var reference in references)
                    {
                        var fieldName = string.Format("{0}_{1}", mainFieldName,
                                                  subLevel);
                        var referenceTmp = reference;
                        if (subLevel == 1)
                        {
                            var rootElement = (from e in currentList.ListElements
                                               where "" + e.Code == referenceTmp
                                               select e).FirstOrDefault();
                            var rootNameResult = (rootElement != null && rootElement.Value != null) ? string.Format("{0} [{1}]",rootElement.Value.SingleString,rootElement.Code) : "";
                            if (!string.IsNullOrEmpty(rootNameResult))
                            {
                                if (rootElement.IsInactive)
                                {
                                    rootNameResult = string.Format("{0} (Inactivo)", rootNameResult);
                                }

                                isAnyValue = true;
                                html += "<a title=\"" + helper.Resource("Core,Delete") + "\" href=\"#\" onclick=\"removeDefaultValueItem_MultipleMasterListField('div" + mainFieldName + "_" +
                                    level + "');return false;\"><img alt=\"\" src=\"" + urlHelper.Content("~/Content/Images/delete.png") + "\"/></a>" +
                                    "<span id=\"span" + fieldName + "-" + level +
                                    "\" class=\"group-item-defaultvalue\">" +
                                    "<input type=\"hidden\" id=\"internal" + fieldName + "-" + level + "\" name=\"internal" +
                                    fieldName + "-" + level + "\" value=\"" + reference + "\" />" +
                                    "<label id=\"selectedEntityName-" + fieldName + "\">" +
                                    (string.IsNullOrEmpty(rootNameResult)
                                         ? "Ninguno"
                                         : rootNameResult) + "</label>" +
                                    "</span>";

                            }
                        }
                        else
                        {
                            var result =
                                (currentList).ListElements.Where(
                                    x => "" + x.Code == rootReference && x.ChildList != null).
                                    SingleOrDefault();

                            if (result != null)
                            {
                                isAnyValue = true;
                                currentList = result.ChildList;
                                var element =
                                     result.ChildList.ListElements.Where(x => "" + x.Code == referenceTmp).
                                         FirstOrDefault();
                                var name = element != null
                                               ? string.Format("{0} [{1}]", element.Value.SingleString, element.Code)
                                               : "";

                                if (element != null && !name.IsNullOrEmpty() && element.IsInactive)
                                {
                                    name = string.Format("{0} (Inactivo)", name);
                                }

                                html += "<span id=\"span" + fieldName + "-" + level +
                                        "\" class=\"group-item-defaultvalue\">" +
                                        "<input type=\"hidden\" id=\"internal" + fieldName + "-" + level + "\" name=\"internal" +
                                        fieldName + "-" + level + "\" value=\"" + reference + "\">" +
                                        "<input type=\"hidden\" id=\"masterListId" + fieldName + "-" + level + "\" name=\"masterListId" + fieldName + "-" + level + "\" value=\"" + currentList.Id + "\">" +
                                        "<label id=\"selectedEntityName-" + fieldName + "-" + level + "\">" +
                                        String.Format("> {0}", name) + "</label>" +
                                        "<a id=\"link" + fieldName + "-" + level +
                                        "\" href=\"#\" onclick=\"openChildMasterListPopUp_MultipleMasterListField('" + mainFieldName + "','" + currentList.Id + "','" +
                                        level + "','" + subLevel +
                                        "');return false;\"  class=\"childMasterList\" > (" + helper.Resource("Core, Edit") + ") </a>" +
                                        "<a id=\"clear" + fieldName + "-" + level + "\" href=\"#\" onclick=\"clearInternalNode_MultipleMasterListField('" + mainFieldName + "','" + level + "','" + subLevel + "');return false;\"  class=\"childMasterList\" > (" + helper.Resource("Core,Clear") + ") </a>" +
                                        "</span>";
                            }
                        }

                        rootReference = reference;
                        subLevel++;
                    }

                    html += (isAnyValue) ? "<script type=\"text/javascript\">" +
                            "$(document).ready(function () {" +
                            "CreateChildMasterList_MultipleMasterListField('" + rootReference + "', '" + currentList.Id + "', '" + level + "', '" + (subLevel - 1) + "', '" + mainFieldName + "');" +
                            "});" +
                            "</script>" +
                            "</div>" : "";
                    level++;
                }
            }
            html += "</span>" +
       "</span>";
            return MvcHtmlString.Create(DrawScript(helper, mainFieldName, field) + html);
        }

        private static string DrawScript(HtmlHelper helper, string mainFieldName, Field field)
        {
            UrlHelper urlHelper = new UrlHelper(helper.ViewContext.RequestContext);
            return
                "<style type=\"text/css\">" +
                    ".group-item-defaultvalue{padding-left: 4px;padding-right: 0;}" +
                "</style>" +
                "<script type=\"text/javascript\">" +


                    "$(document).ready(function () {" +
                        "$('[name^=\"save\"][name$=\"Button\"]').mouseenter(function (event) {" +
                            "var json = '[';" +
                            "var obj = $('div[id^=\"div" + mainFieldName + "_\"]');" +
                            "$.each(obj, function (i, val) {" +
                                "json += createRow_MultipleMasterListField(val);" +
                            "});" +
                            "json = deleteLastChar(json);" +
                            "json += ']';" +
                            "if (json == \"[]\") json = \"\";" +
                            "$(\"#" + mainFieldName + "\").val(json);" +
                        "});" +
                        "initialAction_MultipleMasterListField" + mainFieldName + "();" +
                    "});" +

                    "function initialAction_MultipleMasterListField" + mainFieldName + "() {" +
                        "var rootMasterListId = $('#rootMasterListId" + mainFieldName + "').val();" +
                        "createMasterListPopupOption_MultipleMasterListField" + mainFieldName + "('" + mainFieldName + "');" +
                    "}" +

                    "function createMasterListPopupOption_MultipleMasterListField" + mainFieldName + "(mainFieldName) {" +
                        "var fieldName = mainFieldName+\"popup\";" +
                        "var mainMasterListId = $('#rootMasterListId" + mainFieldName + "').val();" +
                        "$(\"#\"+ fieldName+ \"-container\").empty();" +
                        "$(\"#\"+ fieldName+ \"-container\").append('<div id=\"div' + fieldName+ '\">');\n" +
                        "$(\"#div\" + fieldName).append('<a href=\"#\" onclick=\"openMainMasterListPopUp_MultipleMasterListField(\\''+mainMasterListId+'\\',\\'' + mainFieldName + '\\');return false;\">" + helper.Resource("Core, AddEntity", new object[] { helper.Resource("Core, MasterListElement") }) + "</a>');\n" +
                        "$(\"#div\" + fieldName).append(\"</div>\");\n" +
                        "$(\"#\" + fieldName + \"-container\").append(\"</div>\");" +
                    "}" +

                    "function createRow_MultipleMasterListField(par) {" +
                        "var values = $(par).find('span>input[id^=\"internal\"]');" +
                        "var row = '{type:\"ml\",values:[';" +
                        "$.each(values, function (i, val) {" +
                            "var value = val.value;" +
                            "if (value != null && value != '') {" +
                                "row += '\"'+value + '\",';" +
                            "}" +
                        "});" +
                        "row = deleteLastChar(row);" +
                        "row += ']},';" +
                        "return row;" +
                   "}" +

                    "function openMainMasterListPopUp_MultipleMasterListField(masterListId,mainFieldName) {" +
                        "var selectedIds = idsByLastElementInSubLevel_MultipleMasterListField(mainFieldName, 1);" +
                        "createMasterListPopUp_MultipleMasterListField(mainFieldName,masterListId,selectedIds, function () { addMasterListValue_MultipleMasterListField(mainFieldName, masterListId); });" +
                        "openDialogPopupMasterListElements_MultipleMasterListField(mainFieldName);" +
                    "}" +

                    "function openChildMasterListPopUp_MultipleMasterListField(mainFieldName,masterListId, level, subLevel) {" +
                        "var currentContainerMainItemId = \"div\" + mainFieldName + \"_\" + level;" +
                        "var itemsByLevel = $('#' + currentContainerMainItemId + ' > span[id^=\"span\"]>input[id^=\"internal\"]').slice(0, parseInt(subLevel) - 1);" +
                        "var baseSecuence = mainItemUniqueValue_MultipleMasterListField(itemsByLevel);" +
                        "var selectedIds = idsByLastElementInSubLevel_MultipleMasterListField(mainFieldName, subLevel, baseSecuence);" +
                        "createMasterListPopUp_MultipleMasterListField(mainFieldName,masterListId,selectedIds, function () { addMasterListChildValue_MultipleMasterListField(mainFieldName, masterListId, level, subLevel); });" +
                        "openDialogPopupMasterListElements_MultipleMasterListField(mainFieldName);" +
                    "}" +

                    "function idsByLastElementInSubLevel_MultipleMasterListField(mainFieldName, subLevel, baseSecuence) {" +
                        "var nextSubLevel = (parseInt(subLevel) + 1);" +
                        "var elementsInSubLevelQuery = '#'+mainFieldName+'-List > [id^=\"div\"]' +" +
                                                "':has([id^=\"span' + mainFieldName + '_' + nextSubLevel + '\"]>[id^=\"internal\"][value=\"\"])' +" +
                                          "',#'+mainFieldName+'-List > [id^=\"div\"]' +" +
                                                "':not(:has([id^=\"span' + mainFieldName + '_' + nextSubLevel + '\"]))';" +
                        "var elementsInSubLevel = $(elementsInSubLevelQuery);" +
                        "var selectedIds = \"\";" +
                        "$.each(elementsInSubLevel, function (i, item) {" +
                        "if (baseSecuence != undefined) {" +
                                "var itemsByLevel = $(item).find('span[id^=\"span\"]>input[id^=\"internal\"]').slice(0,parseInt(subLevel)-1);" +
                                "var attemptedValue = mainItemUniqueValue_MultipleMasterListField(itemsByLevel);" +
                                "if (baseSecuence == attemptedValue) {" +
                                    "selectedIds += $(item).find('[id^=\"span' + mainFieldName + '_' + parseInt(subLevel) + '\"]>[id^=\"internal\"]').val() + \",\";" +
                                "}" +
                            "} else {" +
                                "selectedIds += $(item).find('[id^=\"span' + mainFieldName + '_' + parseInt(subLevel) + '\"]>[id^=\"internal\"]').val() + \",\";" +
                            "}" +
                        "});" +
                        "return selectedIds;" +
                    "}" +

                    "function createMasterListPopUp_MultipleMasterListField(mainFieldName,masterListId,selectedIds, okFunction) {" +
                        "$(\"#popup\" + mainFieldName).dialog({" +
                            "bgiframe: true," +
                            "modal: true," +
                            "open: function () { openPopupDialog_MultipleMasterListField(AppConfig.baseUrl + \"Core/MasterListElementsExtension/ShowPopupMasterListElementMultipleSelection\", 'popup' + mainFieldName, '#h' + mainFieldName, mainFieldName, masterListId, selectedIds); }," +
                            "autoOpen: false," +
                            "height: 666," +
                            "width: 913," +
                            "close: function () { $(this).dialog(\"destroy\"); $(this).empty(); }," +
                            "buttons: {" +
                                "Cancel: function () { $(this).dialog('close'); }," +
                                "Ok: function () { okFunction(); $(this).dialog(\"close\"); }" +
                            "}" +
                        "});" +
                    "}" +

                    "function addMasterListValue_MultipleMasterListField(mainFieldName, masterListId) {" +
                        "var selectedValues = $(\"#\" + mainFieldName + \"-picker-target-list > .row\");" +
                        "$.each(selectedValues, function (i, item) {" +
                            "var selectedItemId = item.id.substr(item.id.lastIndexOf('_') + 1, item.id.length - item.id.lastIndexOf('_') - 1);" +
                            "var levelItems = $('div[id^=\"div' + mainFieldName + '_\"]');" +
                            "var existingItem = existingMasterListValueSequence_MultipleMasterListField(levelItems, selectedItemId);" +
                            "if (!existingItem.length) {" +
                                "createPrimaryNode_MultipleMasterListField(mainFieldName, null, { id: selectedItemId, value: item.innerHTML }, true, masterListId);" +
                            "}" +
                        "});" +
                    "}" +

                    "function removeDefaultValueItem_MultipleMasterListField(idItemContainer) {" +
                        "$('#' + idItemContainer).fadeOut('slow',function(){$(this).remove();});" +
                    "}" +

                    "function findMaxElement_MultipleMasterListField(mainFieldName) {" +
                        "var max = 0;" +
                        "$('#'+mainFieldName+'-List > div').each(function () {" +
                            "var elementId = $(this).attr('id');" +
                            "var id = elementId.substr(elementId.lastIndexOf('_') + 1, elementId.length - elementId.lastIndexOf('_') - 1);" +
                            "var idInt = parseInt(id);" +
                            "if (idInt > max) {" +
                                "max = idInt;" +
                            "}" +
                        "});" +
                        "return max;" +
                    "}" +

                    "function addMasterListChildValue_MultipleMasterListField(mainFieldName, masterListId, level, subLevel) {" +
                        "var selectedValues = $(\"#\" + mainFieldName + \"-picker-target-list > .row\");" +
                        "if (selectedValues.length) {" +
                            "var valuesBase = createObjectsBaseByLevel_MultipleMasterListField(mainFieldName, level, subLevel);" +
                            "var selectedItemId = \"\";" +
                            "var selectedItemDisplayValue = \"\";" +
                            "selectedItem = selectedValues[0];" +
                            "selectedItemId = selectedItem.id.substr(selectedItem.id.lastIndexOf('_') + 1, selectedItem.id.length - selectedItem.id.lastIndexOf('_') - 1);" +
                            "var attemptedValue = buildAttemptedValue_MultipleMasterListField(mainFieldName, level, subLevel, selectedItemId);" +
                            "var levelItems = $('div[id^=\"div' + mainFieldName + '_\"][id!=\"div' + mainFieldName + '_' + level + '\"]');" +
                            "var existingItem = existingMasterListValueSequence_MultipleMasterListField(levelItems, attemptedValue);" +
                            "if (!existingItem.length) {" +
                                "selectedItemDisplayValue = selectedItem.innerHTML;" +
                                "var internalGroupId = mainFieldName + \"_\" + subLevel + \"-\" + level;" +
                                "$(\"#selectedEntityName-\" + internalGroupId).html('> ' + selectedItemDisplayValue + ' ['+selectedItemId+']');" +
                                "$(\"#internal\"+internalGroupId).val(selectedItemId);" +
                                "if (!$('#clear' + internalGroupId).length) {" +
                                    "$('#link' + internalGroupId).after('<a id=\"clear' + internalGroupId + '\" href=\"#\" onclick=\"clearInternalNode_MultipleMasterListField(\\'' + mainFieldName + '\\',\\'' + level + '\\',\\'' + subLevel + '\\');return false;\"  class=\"childMasterList\" > (" + helper.Resource("Core,Clear") + ") </a>');" +
                                "}" +
                                "CreateChildMasterList_MultipleMasterListField(selectedItemId, masterListId, level, subLevel, mainFieldName);" +
                            "}" +
                            "var selectedValuesAsObject = new Array();" +
                            "$.each(selectedValues, function (i, item) {" +
                                "if (i !== 0) {" +
                                    "var itemId = item.id.substr(item.id.lastIndexOf('_') + 1, item.id.length - item.id.lastIndexOf('_') - 1);" +
                                    "var itemValue = \"> \" + item.innerHTML;" +
                                    "selectedValuesAsObject[i - 1] = { id: itemId, value: itemValue, masterListId: masterListId };" +
                                "}" +
                            "});" +
                            "var node = $('#div' + mainFieldName + \"_\" + level);" +
                            "var indexReference = $('#'+mainFieldName+'-List > [id^=\"div\"]').index(node) + 1;" +
                            "buildCopyItems_MultipleMasterListField(mainFieldName, valuesBase, selectedValuesAsObject, indexReference);" +
                        "}" +
                    "}" +

                    "function createObjectsBaseByLevel_MultipleMasterListField(mainFieldName, level, roof) {" +
                        "var valuesResult = new Array();" +
                        "$('#div' + mainFieldName + \"_\" + level + '> span').each(function (i, item) {" +
                            "if(i<(roof-1)){" +
                                "var idValue = $(item).find('[id^=\"internal\"]').val();" +
                                "var currentMasterListId = $(item).find('[id^=\"masterListId\"]').val();" +
                                "if (idValue !== \"\") {" +
                                    "var value = $(item).find('[id^=\"selectedEntityName-\"]').text();" +
                                    "valuesResult[i] = { id: idValue, value: value, masterListId: currentMasterListId };" +
                                "}" +
                            "}" +
                        "});" +
                        "return valuesResult;" +
                    "}" +

                    "function buildCopyItems_MultipleMasterListField(mainFieldName, baseSecuence, itemsToAdd, level) {" +
                        "var tmpLevel = level;" +
                        "$.each(itemsToAdd, function (i, item) {" +
                            "var levelItems = $('div[id^=\"div' + mainFieldName + '_\"]');" +
                            "var attemtedValue = createUniqueValueByArray_MultipleMasterListField(baseSecuence, item.id);" +
                            "var existItem = existingMasterListValueSequence_MultipleMasterListField(levelItems, attemtedValue);" +
                            "if (!existItem.length) {" +
                                "createSecuence_MultipleMasterListField(mainFieldName, baseSecuence, item, tmpLevel);" +
                                "tmpLevel++;" +
                            "}" +
                        "});" +
                    "}" +

                    "function createUniqueValueByArray_MultipleMasterListField(array, lastId) {" +
                        "var result = \"\";" +
                        "$.each(array, function (i, item) {" +
                            "result += item.id + \",\";" +
                        "});" +
                        "return result + lastId;" +
                    "}" +

                    "function createSecuence_MultipleMasterListField(mainFieldName, baseSecuence, itemToAdd, level) {" +
                        "if (baseSecuence.length) {" +
                            "var newLevel = createPrimaryNode_MultipleMasterListField(mainFieldName, level, baseSecuence[0], false, itemToAdd.masterListId);" +
                            "$.each(baseSecuence, function (i, item) {" +
                                "if (i != 0) {" +
                                    "createSecondaryNode_MultipleMasterListField(mainFieldName, newLevel, i + 1, item, false);" +
                                "}" +
                            "});" +
                            "createSecondaryNode_MultipleMasterListField(mainFieldName, newLevel, baseSecuence.length + 1, itemToAdd, true);" +
                        "}" +
                    "}" +

                    "function createSecondaryNode_MultipleMasterListField(mainFieldName, level, subLevel, item, createChild) {" +
                        "var internalGroupId = mainFieldName + \"_\" + subLevel + \"-\" + level;" +
                        "var currentContainerMainItemId = \"div\" + mainFieldName + \"_\" + level;" +
                        "$(\"#\" + currentContainerMainItemId).append(\"<span class='group-item-defaultvalue' id='span\" + internalGroupId + \"'></span>\");" +
                        "buildInternalSecondaryValue_MultipleMasterListField(internalGroupId, item.value, item.id, mainFieldName, item.masterListId, level, subLevel);" +
                        "$(\"#selectedEntityName-\" + internalGroupId).text(item.value + '['+ item.id +']');" +
                        "$(\"#internal\" + internalGroupId).val(item.id);" +
                        "$(\"#masterListId\" + internalGroupId).val(item.masterListId);" +
                        "$('#link' + internalGroupId).after('<a id=\"clear' + internalGroupId + '\" href=\"#\" onclick=\"clearInternalNode_MultipleMasterListField(\\'' + mainFieldName + '\\',\\'' + level + '\\',\\'' + subLevel + '\\');return false;\"  class=\"childMasterList\" > (" + helper.Resource("Core,Clear") + ") </a>');" +
                        "if (createChild) {" +
                            "CreateChildMasterList_MultipleMasterListField(item.id, item.masterListId, level, subLevel, mainFieldName);" +
                        "}" +
                    "}" +

                    "function clearInternalNode_MultipleMasterListField(fieldNameBase, level, subLevel) {" +
                        "var currentContainerMainItemId = \"div\" + fieldNameBase + \"_\" + level;" +
                        "var attemptedItems = $('#' + currentContainerMainItemId + ' > span[id^=\"span\"]>input[id^=\"internal\"]:lt(' + (parseInt(subLevel) - 1) + ')');" +
                        "var attemptedValue = mainItemUniqueValue_MultipleMasterListField(attemptedItems);" +
                        "var levelItems = $('div[id^=\"div' + fieldNameBase + '_\"][id!=\"div' + fieldNameBase + '_' + level + '\"]');" +
                        "var existingItem = existingMasterListValueSequence_MultipleMasterListField(levelItems, attemptedValue);" +
                        "if (!existingItem.length) {" +
                            "var existingChildListItemsCount = $('#'+currentContainerMainItemId+' > span[id^=\"span\"]').length;" +
                            "for (var i = parseInt(subLevel) + 1; i <= existingChildListItemsCount; i++) {" +
                                "$('#span' + fieldNameBase + '_' + i + '-' + level).fadeOut('slow', function () { $(this).remove()});" +
                            "}" +
                            "var fieldName=fieldNameBase+\"_\"+subLevel+\"-\"+level;" +
                            " $('#span' + fieldNameBase + '_' + subLevel + '-' + level).fadeOut('slow', function () {" +
                                "$('#internal' + fieldName).val('');" +
                                "$('#selectedEntityName-' + fieldName).html('> " + helper.Resource("Core,None") + "');" +
                                "$('#clear' + fieldName).remove();" +
                                "$(this).fadeIn('slow');" +
                            "});" +
                         "} else {" +
                            "alert(\"Ya existe una secuencia con los valores:\\n\" + valuePerIndex_MultipleMasterListField(existingItem[0]));" +
                        "}" +
                    "}" +

                    "function valuePerIndex_MultipleMasterListField(fieldName, element) {" +
                        "var valueResult = \"\";" +
                        "$(element).find('span[id^=\"span\"]>[id^=\"internal\"][value!=\"\"]').each(function (i, value) {" +
                            "valueResult += $(value).parent('span[id^=\"span\"]').children('[id^=\"selectedEntityName-\"]').text();" +
                        "});" +
                        "return valueResult;" +
                    "}" +

                    "function createPrimaryNode_MultipleMasterListField(mainFieldName, level, selectedItem, createChild, masterListId) {" +
                        "var max = findMaxElement_MultipleMasterListField(mainFieldName);" +
                        "var newLevel = parseInt(max) + 1;" +
                        "var internalGroupId = mainFieldName + \"_1-\" + newLevel;" +
                        "var divItemId = \"div\" + mainFieldName + \"_\" + newLevel;" +
                        "var previousItemIndex=parseInt(level)-1;" +
                        "var previousItem = $('#'+mainFieldName+'-List > div[id^=\"div\"]:eq(' + previousItemIndex + ')');" +
                        "var htmlToAdd = \"<div id='\" + divItemId + \"'><span class='group-item-defaultvalue' id='span\" + internalGroupId + \"'></span></div>\";" +
                        "if (previousItem.length) {" +
                            "previousItem.after(htmlToAdd);" +
                        "} else {" +
                            "$(\"#\"+mainFieldName+\"-List\").append(htmlToAdd);" +
                        "}" +
                        "buildMainInternalValue_MultipleMasterListField(internalGroupId, selectedItem.value , selectedItem.id, masterListId);" +
                        "$('#' + divItemId).prepend('<a href=\"#\" title=\"" + helper.Resource("Core,Delete") + "\" onclick=\"removeDefaultValueItem_MultipleMasterListField(\\'' + divItemId + '\\');return false;\"><img alt=\"\"  src=\"" + urlHelper.Content("~/Content/Images/delete.png") + "\"></a>');" +
                        "if (createChild) {" +
                            "CreateChildMasterList_MultipleMasterListField(selectedItem.id, masterListId, newLevel, 1, mainFieldName);" +
                        "}" +
                        "return newLevel;" +
                    "}" +

                    "function buildAttemptedValue_MultipleMasterListField(fieldName,level,subLevel,newValue) {" +
                        "var currentContainerMainItemId = \"div\" + fieldName + \"_\" + level;" +
                        "var currentSubLevelItem = $('#internal' + fieldName + '_' + subLevel + '-' + level);" +
                        "var currentSubLevelValue = currentSubLevelItem.val();" +
                        "currentSubLevelItem.val(newValue);" +
                        "var itemsByLevel = $('#'+currentContainerMainItemId + ' > span[id^=\"span\"]>input[id^=\"internal\"]');" +
                        "var attemptedValue = mainItemUniqueValue_MultipleMasterListField(itemsByLevel);" +
                        "currentSubLevelItem.val(currentSubLevelValue);" +
                        "return attemptedValue;" +
                    "}" +

                    "function existingMasterListValueSequence_MultipleMasterListField(levelItems, attemptedValue) {" +
                        "var arrayResult = new Array();" +
                        "var result = false;" +
                        "levelItems.each(function (i, value) {" +
                            "var itemsByLevel = $(value).find('span[id^=\"span\"]>input[id^=\"internal\"]');" +
                            "var currentMainItemUniqueValue = mainItemUniqueValue_MultipleMasterListField(itemsByLevel);" +
                            "if (attemptedValue == currentMainItemUniqueValue) {" +
                                "arrayResult[0] = value;" +
                            "}" +
                        "});" +
                        "return arrayResult;" +
                    "}" +

                    "function mainItemUniqueValue_MultipleMasterListField(itemsByLevel) {" +
                        "var itemUniqueValue = \"\";" +
                        "$(itemsByLevel).each(function (i, value) {" +
                            "if (value.value != null && value.value != \"\") {" +
                                "itemUniqueValue += value.value + \",\";" +
                            "}" +
                        "});" +
                        "itemUniqueValue = deleteLastChar(itemUniqueValue);" +
                        "return itemUniqueValue;" +
                    "}" +

                    "function deleteLastChar(string) {" +
                        "var lastChar = string.charAt(string.length - 1);" +
                        "if (lastChar == ',') {" +
                            "string = string.substring(0, string.length - 1);" +
                        "}" +
                        "return string;" +
                    "}" +

                    "function CreateChildMasterList_MultipleMasterListField(reference, masterListId, level, subLevel, fieldName) {" +
                        "$.ajax({" +
                            "url: AppConfig.baseUrl + 'Core/Fields/GetChildMasterListData2'," +
                            "type: 'post'," +
                            "dataType: 'json'," +
                            "data: 'id=' + reference + '&showChildLists=true&masterListId=' + masterListId+ '&fieldId=" + field.Id + "'," +
                            "success: function (data) {" +
                                "DeleteChildMasterList_MultipleMasterListField(fieldName, level, subLevel);" +
                                "if (data != false && data[1].hasElements) {" +
                                    "var currentContainerMainItemId = \"div\" + fieldName + \"_\" + level;" +
                                    "var newSubLevel = (parseInt(subLevel) + 1);" +
                                    "var newFieldName = fieldName + \"_\" + newSubLevel + \"-\" + level;" +
                                    "var newMasterListId = data[0].Id;" +
                                    "$(\"#\" + currentContainerMainItemId).append(\"<span class='group-item-defaultvalue' id='span\" + newFieldName + \"'></span>\");" +
                                    "buildInternalSecondaryValue_MultipleMasterListField(newFieldName,'" + helper.Resource("Core, None") + "','',fieldName,newMasterListId,level,newSubLevel);" +
                                "}" +
                            "}" +
                        "});" +
                    "}" +

                    "function buildInternalSecondaryValue_MultipleMasterListField(internalGroupId,value,valueId,fieldName,masterListId,level,subLevel){" +
                        "buildMainInternalValue_MultipleMasterListField(internalGroupId,'> '+value,valueId,masterListId);" +
                        "var spanItem = $(\"#span\" + internalGroupId);" +
                        "spanItem.append('<a id=\"link' + internalGroupId + '\" href=\"#\" onclick=\"openChildMasterListPopUp_MultipleMasterListField(\\''+fieldName+'\\',\\'' + masterListId + '\\',\\'' + level + '\\',\\'' + subLevel + '\\');return false;\"  class=\"childMasterList\" > (" + helper.Resource("Core, Edit") + ") </a>\');" +
                    "}" +

                    "function buildMainInternalValue_MultipleMasterListField(internalGroupId,value,valueId,masterListId){" +
                        "var spanItem = $(\"#span\" + internalGroupId);" +
                        "spanItem.append(\"<input type='hidden' id='internal\" + internalGroupId + \"' name='internal\" + internalGroupId + \"' value='\"+valueId+\"'/>\");" +
                        "spanItem.append(\"<input type='hidden' id='masterListId\" + internalGroupId + \"' name='masterListId\" + internalGroupId + \"' value='\" + masterListId + \"'/>\");" +
                        "spanItem.append(\"<label id='selectedEntityName-\" + internalGroupId + \"'>\"+value+\" [\"+valueId+\"]</label>\");" +
                    "}" +

                    "function DeleteChildMasterList_MultipleMasterListField(fieldName, level, subLevel) {" +
                        "var currentContainerMainItemId = \"div\" + fieldName + \"_\" + level;" +
                        "var existingChildListItemsCount = $('#'+currentContainerMainItemId + ' > span[id^=\"span\"]').length;" +
                        "for (i = (parseInt(subLevel) + 1); i <= existingChildListItemsCount; i++) {" +
                            "$('#span' + fieldName + '_' + i + '-' + level).remove();" +
                        "}" +
                    "}" +

                    "function openDialogPopupMasterListElements_MultipleMasterListField(fieldName) {" +
                        "$('.ui-dialog-buttonpane button:contains(Ok)').html($(\"#accept\").val());" +
                        "$('.ui-dialog-buttonpane button:contains(Cancel)').html($(\"#cancel\").val());" +
                        "$(\"#popup\" + fieldName).dialog(\"open\")" +
                    "}" +

                    "function openPopupDialog_MultipleMasterListField(url, dialog, idContainer, labelName, masterListId, selectedId) {" +
                        "$('.ui-dialog-buttonpane button:contains(Ok)').html($(\"#accept\").val());" +
                        "$('.ui-dialog-buttonpane button:contains(Cancel)').html($(\"#cancel\").val());" +
                        "var completeUrl = url + \"?selectedIds=\" + selectedId + \"&popupName=\" + labelName + \"&masterListId=\" + masterListId + \"&labelName=\" + labelName;" +
                        "$(\"#\" + dialog).load(completeUrl);" +
                    "}" +

                "</script>";
        }

        public override MasterList MasterList
        {
            get
            {
                try
                {
                    var mainMasterListId = MinValue;
                    var customFieldService = ServiceLocator.Current.GetInstance<ICustomFieldService>();
                    var masterList = customFieldService.GetMasterList(new Guid(mainMasterListId));
                    return masterList;
                }
                catch (Exception)
                {
                    //Código para capturar excepción
                }

                return base.MasterList;
            }
        }

        public virtual List<List<string>> ListValues
        {
            get
            {
                return ParseJsonToListValues(DefaultValue);
            }
        }

        private static List<List<string>> ParseJsonToListValues(string json)
        {
            var jsonDecode = System.Net.WebUtility.HtmlDecode(json);
            var listResult = new List<List<string>>();
            try
            {
                var jsonArray = JArray.Parse(jsonDecode);
                foreach (var value in jsonArray)
                {
                    var valuesRow = value["values"].Value<JArray>();
                    var listRow = valuesRow.Select(row => row.Value<String>()).ToList();
                    listResult.Add(listRow);
                }
                return listResult;
            }
            catch (Exception)
            {
                //Código para capturar excepción 
            } 
                return listResult;
        }

        public override string StringValue(HtmlHelper helper, string value, StaticContent content)
        {
            var masterList = MasterList;
            var listValues = ParseJsonToListValues(value);
            var nameResultMML = new List<string>();
            foreach (var listValue in listValues)
            {
                var listlevelMML = 1;
                var currentListMML = masterList;

                if (masterList != null)
                {
                    foreach (var reference in listValue)
                    {
                        if (listlevelMML == 1)
                        {
                            var rootElement = (from e in masterList.ListElements
                                               where e.Code == reference
                                               select e).FirstOrDefault();
                            if (rootElement == null)
                            {
                                return string.Join("\r\n", nameResultMML);
                            }
                            nameResultMML.Add(rootElement.Code+"-"+rootElement.Value.SingleString);
                            currentListMML = rootElement.ChildList;
                        }
                        else
                        {
                            var resultMML = currentListMML.ListElements.SingleOrDefault(x => "" + x.Code == reference);

                            if (resultMML != null)
                            {
                                currentListMML = resultMML.ChildList;
                                nameResultMML.Add(resultMML.Value.SingleString);
                            }
                        }
                        listlevelMML++;
                    }
                }
            }
            return string.Join("\r\n", nameResultMML);
        }

        public override MvcHtmlString ViewValue(HtmlHelper helper, string value)
        {
            var listValues = ParseJsonToListValues(value);
            var masterList = MasterList;
            var nameResult = string.Empty;
            foreach (var listValue in listValues)
            {
                var listlevel = 1;
                if (string.IsNullOrEmpty(value))
                {
                    return MvcHtmlString.Empty;
                }

                var currentList = masterList;

                if (masterList != null)
                {
                    foreach (var reference in listValue)
                    {
                        if (listlevel == 1)
                        {
                            var rootElement = (from e in masterList.ListElements
                                               where "" + e.Code == reference
                                               select e).FirstOrDefault();
                            if (rootElement == null)
                            {
                                return MvcHtmlString.Empty;
                            }
                            nameResult += string.Format("{0} [{1}]",rootElement.Value.SingleString,rootElement.Code);

                            if (!nameResult.IsNullOrEmpty() && rootElement.IsInactive)
                            {
                                nameResult = string.Format("{0} (Inactivo)", nameResult);
                            }
                            currentList = rootElement.ChildList;
                        }  
                        else
                        {
                            var result =
                                currentList.ListElements.Where(x => "" + x.Code == reference).
                                    SingleOrDefault();

                            if (result != null)
                            {
                                currentList = result.ChildList;

                                nameResult = nameResult + ", " + string.Format("{0} [{1}]",result.Value.SingleString,result.Code);

                                if (!nameResult.IsNullOrEmpty() && result.IsInactive)
                                {
                                    nameResult = string.Format("{0} (Inactivo)", nameResult);
                                }

                            }
                        }

                        listlevel++;
                    }
                    nameResult += "<br/>";

                }
            }

            return MvcHtmlString.Create(nameResult);
        }

        public override MvcHtmlString ViewMinMaxValues(HtmlHelper helper, Field field)
        {
            return MvcHtmlString.Create(MasterList.Name);
        }
    }
}
