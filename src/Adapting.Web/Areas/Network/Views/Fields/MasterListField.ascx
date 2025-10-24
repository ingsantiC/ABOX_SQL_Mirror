<%@ Import Namespace="Adapting.Core.Metadata" %>
<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<Adapting.Network.Web.Models.Contents.FieldViewModel>" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<script type="text/javascript">
    $(document).ready(function () {
        $(".miclass").live('click', function () {
            var id = $(this).attr("id");
            openDialogPopupMasterListElements(id);
            return false;
        });

        $('.ClearMetadata').live('click', function () {
            var id = $(this).attr('id');
            var strNone = "<%=Html.Resource("Core, None")%>";
            var fieldName = id.substring(6, id.lastIndexOf("_"));
            var order = id.substring(id.lastIndexOf("_") + 1, id.length);
            $('#selectedEntityName-' + fieldName + "_" + order).text(strNone);
            $('#' + fieldName + "_" + order).val('');
            
            //order--;
            DeleteChildMasterList(fieldName, order);
            return false;
           });

         var fieldId = $("#fieldId").val();

         $("#masterListCmb").change(function () {
             $("#MasterListDefaultValue").val("");
             var id = $(this).val();

             $.ajax({
                 url: AppConfig.baseUrl + "Core/Fields/GetMasterListDefinitionElements?id=" + id,
                 data: "id=" + id,
                 type: "post",
                 success: function (data) {
                     $('#containerDefaultValue').html(data.html);
                 }
             });

          var fieldName = '<%=string.Format("{0}DefaultValue",FieldType.MasterList)%>';

         });
    });

   function CreatePopup(fieldName, masterListId, reference, level, fieldId) {
       $('#popup' + fieldName).dialog({
           bgiframe: true,
           modal: true,
           open: function () { loadPopupMasterListElementContent(masterListId, fieldName, reference); },
           autoOpen: false,
           height: 666,
           width: 913,
           buttons: {
               Cancel: function () { $(this).dialog('close'); },
               Ok: function () { updateMasterListElementPopup(this, fieldName, masterListId, level, fieldId); }
           }
       });
   }


   function openDialogPopupMasterListElements(fieldName) {
       $('.ui-dialog-buttonpane button:contains(Ok)').html($("#accept").val());
       $('.ui-dialog-buttonpane button:contains(Cancel)').html($("#cancel").val());

       $("#popup" + fieldName).dialog("open");
   }


   function loadPopupMasterListElementContent(masterListId, fieldName, reference) {
       openPopupDialog(AppConfig.baseUrl + "Core/MasterListElements/ShowPopupMasterListElement", 'popup' + fieldName, '#h' + fieldName, fieldName, masterListId, reference);
   }


   function openPopupDialog(url, dialog, idContainer, labelName, masterListId, selectedId) {
       $('.ui-dialog-buttonpane button:contains(Ok)').html($("#accept").val());
       $('.ui-dialog-buttonpane button:contains(Cancel)').html($("#cancel").val());
       var completeUrl = url + "?selectedIds=" + selectedId + "&popupName=" + labelName + "&masterListId=" + masterListId + "&labelName=" + labelName;
       $("#" + dialog).load(completeUrl);
   }

   function updateMasterListElementPopup(dialog, fieldName, masterListId, order, fieldId) {
       updatePopupDialog(fieldName, dialog, fieldName, masterListId, order, fieldId);
   }

   function updatePopupDialog(itemName, dialog, dialogId, masterListId, order, fieldId) {
       var obj = $("#" + dialogId + "-picker-target-list > .row");
       var ids = "";
       $("span[id*=target-" + itemName + "]").remove();
       $("#picker-target-holder > span").remove();
       if (obj.length == 1) {
           var val = obj[0];
           var id = val.id.substr(val.id.indexOf('_') + 1, val.id.length - val.id.indexOf('_') - 1);
           ids = id;
       }
       $('#selectedEntityName-' + itemName).empty();
       $('#selectedEntityName-' + itemName).append(val.innerHTML);


       if ($('#MasterListDefaultValue').val().length > 0) {

           if ($("#" + itemName).val() != "" && ($("#MasterListDefaultValue").val().indexOf("," + $("#" + itemName).val())) != -1) {
               var newDefaultValue = $("#MasterListDefaultValue").val().replace("," + $("#" + itemName).val(), "");
               $('#MasterListDefaultValue').val(newDefaultValue + ',' + ids);
           }
           else {

               if ($("#" + itemName).val() != "" && ($("#MasterListDefaultValue").val().indexOf($("#" + itemName).val())) != -1) {
                   var newDefaultValue = $("#MasterListDefaultValue").val().replace($("#" + itemName).val(), ids);
                   $('#MasterListDefaultValue').val(newDefaultValue);
               }
               else {
                   $("#MasterListDefaultValue").val($("#MasterListDefaultValue").val() + ',' + ids);
               }
           }

       }
       else {
           $('#MasterListDefaultValue').val(ids);
       }

       $("#" + itemName).val(ids);

       CreateChildMasterList(ids, masterListId, order, itemName, ids);
       $('#' + dialogId).val(ids);
       $(dialog).dialog("close");
   }



   function CreateChildMasterList(reference, masterListId, order, fieldName, fieldId) {
       fieldName = fieldName.substring(0, fieldName.lastIndexOf("_"));
       var showChildren = $("#showChildLists").is(":checked");
       order++;
       $.ajax({
           url: AppConfig.baseUrl + 'Core/Fields/GetChildMasterListData2',
           type: 'post',
           dataType: 'json',
           data: 'id=' + reference + '&showChildLists=' + showChildren + '&masterListId=' + masterListId + '&fieldId=' + fieldId,

           success: function (data) {

               if (data != false && data[1].hasElements) {
                   DeleteChildMasterList(fieldName, order);
                   var newFieldName = fieldName + "_" + order;
                   var newMasterListId = data[0].Id;
                   $("#MasterListDefaultValue-List").append("<div id='div" + newFieldName + "'></div>");
                   $("#div" + newFieldName).append("<input type='hidden' id='" + fieldName + "' name='" + newFieldName + "'>");
                   $("#div" + newFieldName).append("<label id='selectedEntityName-" + newFieldName + "'>Ninguno</label>");
                   $('#div' + newFieldName).append("<a id='" + newFieldName + "' href='#'  class='miclass' > (Editar) </a>");
                   $('#div' + newFieldName).append("<a id='" + newFieldName + "' href='#'  class='ClearMetadata' > (Limpiar) </a>");
                   $('#div' + newFieldName).append("<div id='popup" + newFieldName + "' title='Seleccione valor'>");
                   $("#div" + newFieldName).append("</div>");

                   CreatePopup(newFieldName, newMasterListId, reference, order, fieldId);
               }
               else {
                   DeleteChildMasterList(fieldName, order);
               }

           }
       });
   }

   function DeleteChildMasterList(fieldName, order) {
       while ($("#" + fieldName + "_" + order).length > 0) {
           if ($("#MasterListDefaultValue").val().indexOf(",") != -1) {
               //Eliminamos del valor por defecto, el valor del hidden que se borra
               var newDefaultValue = $("#MasterListDefaultValue").val().replace("," + $("#MasterListDefaultValue_" + order).val(), "");
               $("#MasterListDefaultValue").val(newDefaultValue);
               $("#popup" + fieldName + "_" + order).dialog("destroy");
               $("#popup" + fieldName + "_" + order).remove();
               $("#div" + fieldName + "_" + order).remove();
           } else {
               $("#MasterListDefaultValue").val("");
           }
           
           order++;
       }
   }

</script>
<div>
    
    <table class="grid">
        <%=Html.Hidden("defaultValue",Model.Item.DefaultValue) %>
        <%=Html.Hidden("fieldId",Model.Item.Id) %>
        <% if (Model.MasterList != null)
           { %>
        <tr id="<%= FieldType.MasterList %>TR">
            <td class="tcolumna1">
                <%=Html.Resource("Core, MasterList") %>
            </td>
            <td class="tcolumna2">
                
                <%if (Model.Id == 0)
                  { %>
                <%= Html.DropDownList("masterListCmb", Model.MasterList,
                                                               Html.Resource("Core, SelectList"), new { name = "masterList" })%>&nbsp;
                <%= Html.CheckBox("showChildLists", Model.Item.ShowChildLists)%>
                <%= Html.Resource("Core, RelatedLists")%>
                <% }
                  else
                  {%>
                <%=Model.Item.MasterList.Name%>
                <%=Html.Hidden("masterListCmb",Model.Item.MasterList.Id)%>
                <%= Html.HelpTooltip("NoEditMasterList", 0, true, "masterListHelp")%>
                <%= Html.CheckBox("showChildLists", Model.Item.ShowChildLists)%>
                <%= Html.Resource("Core, RelatedLists")%>
                <% } %>
            </td>
        </tr>
        <%} %>
        <tr id="trDefaultValue">
            <td class="tcolumna1">
                <%=Html.Resource("Core, DefaultValue") %>
            </td>
            <td id="containerDefaultValue" class="tcolumna2">
                <%= Model.MasterListDefinitionHtml  %>
            </td>
        </tr>
        <tr id="<%= Model.Item.Type %>MinMax">
            <td class="tcolumna1">
                <%=Html.Resource("Core, MetadataCodeForUserMasterList")%>:
            </td>
            <td class="tcolumna2">
                <%= Html.TextBox(Model.Item.Type + "MinValue", Model.Item.MinValue)%>
            </td>
        </tr>
    </table>
</div>
