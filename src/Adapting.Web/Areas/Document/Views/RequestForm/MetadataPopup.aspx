<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/SelectPopup.Master" Inherits="System.Web.Mvc.ViewPage<Adapting.Document.Models.RequestFormViewModel>" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ScriptSetup" runat="server">
         
   <script type="text/javascript">

       $(document).ready(function () {
           $("#entityType").prop("selectedIndex", -1);
           $("#schemaEType").prop("selectedIndex", -1);
           $("#fieldEType").prop("selectedIndex", -1);
       });

       function filterSchemas() {
           var doctypeFilter = $("#entityType").find('option:selected').val();
           $("#option-schemas").children().appendTo("#schemaEType");
           var toMove = $("#schemaEType").children("[data-provider!='" + doctypeFilter + "']");
           toMove.appendTo("#option-schemas");
           $("#schemaEType").removeAttr("disabled");

           $("#schemaEType").prop("selectedIndex", -1);
           $("#fieldEType").attr("disabled", "disabled");
           $("#fieldEType").prop("selectedIndex", -1);
       };

       function filterMetadatas() {
           var schemaFilter = $("#schemaEType").find('option:selected').val();
           $("#option-metadatas").children().appendTo("#fieldEType");
           var toMove = $("#fieldEType").children("[data-provider!='" + schemaFilter + "']");
           toMove.appendTo("#option-metadatas");
           $("#fieldEType").removeAttr("disabled");

           $("#fieldEType").prop("selectedIndex", -1);
       };


       function DeleteRequestFormField(entTypeId, fieldId) {
           var rqFieldId = "<%=Model.FieldSelected.Id%>";
           
           if (rqFieldId.length > 0 && entTypeId.length > 0 && fieldId.length > 0) {
               $.ajax({
                   type: "POST",
                   url: AppConfig.baseUrl + "Document/RequestForm/DeleteRequestFormField",
                   data: "rqFieldId=" + rqFieldId + "&fieldId=" + fieldId + "&entTypeId=" + entTypeId,
                   success: function (data) {
                       if (!data.error) {
                           $("#field" + entTypeId + "_" + fieldId).remove();
                       } else {
                           alert(data.message);
                       }
                   }
               });
           } else {
               alert("Error inesperado");
           }
       };

       function AddRequestFormField() {
           var rqFieldId = "<%=Model.FieldSelected.Id%>";
           var entTypeId = $("#entityType").find('option:selected').val();
           var fieldId = $("#fieldEType").find('option:selected').val();

           if (rqFieldId.length > 0 && entTypeId.length > 0 && fieldId.length > 0) {
               $.ajax({
                   type: "POST",
                   url: AppConfig.baseUrl + "Document/RequestForm/AddRequestFormField",
                   data: "rqFieldId=" + rqFieldId + "&fieldId=" + fieldId + "&entTypeId=" + entTypeId,
                   success: function (data) {
                       if (!data.error) {
                           $("#entityType").prop("selectedIndex", -1);
                           $("#schemaEType").prop("selectedIndex", -1);
                           $("#fieldEType").prop("selectedIndex", -1);

                           var formatToDeleteLink = $("#deleteImgFormat").html();
                           var deleteTemplate = formatToDeleteLink.replace(/_ENTTYPEID_/g, entTypeId);
                           deleteTemplate = deleteTemplate.replace(/_FIELDID_/g, fieldId);

                           $("#resume").append("<div id=field" + entTypeId + "_" + fieldId + ">" + data.entitytype.name + " (" + data.entitytype.code + ") --> " + data.schema.name + " (" + data.schema.code + ") --> " + data.field.name + " (" + data.field.code + ")" + deleteTemplate + "<br/></div>");

                       } else {
                           alert(data.message);
                       }
                   }
               });
           } else {
               alert("Debe seleccionar un metadato");
           }
       };
   </script>

</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentBody" runat="server">
    
    <div id="resume">
        <% foreach (var dtypefield in Model.FieldSelected.DocTypeFieldCode)
           {%>
            <div id ="field<%=dtypefield.Key.Id + "_" + dtypefield.Value.Id%>">
             <%=dtypefield.Key.Name.SingleString + " (" + dtypefield.Key.Code + ") --> " + dtypefield.Value.Schema.Name.SingleString + " (" + dtypefield.Value.Code + ") --> "  + dtypefield.Value.Name.SingleString + " (" + dtypefield.Value.Code + ")" %>
                <%=Html.Image("~/Content/Images/delete.png",Html.Resource("Core, Delete"), new { onclick = "DeleteRequestFormField('" + dtypefield.Key.Id + "','" + dtypefield.Value.Id + "');"}) %>
                <br/>
           <%} %>
           </div>
    </div>
    
    
    <br/>
    <% string schemas = "", metadatas = ""; %>
    <select class="select" id="entityType" onchange="filterSchemas();">
    <% foreach (var doctype in Model.Item.DocTypes)
       {%>
           <option data-provider="<%=doctype.Id%>" value="<%=doctype.Id%>"><%=doctype.Name.SingleString%></option>
        
        <%
           var parent = doctype;
           while (parent != null)
           {
               foreach (var docTypeSchemas in parent.Schemas)
               {
                   schemas += "<option data-provider=\"" + doctype.Id + "\" value=\"" + docTypeSchemas.Id + "\">" + docTypeSchemas.Name.SingleString + "</option>";
                   foreach (var schFields in docTypeSchemas.Fields)
                   {
                       metadatas += "<option data-provider=\"" + docTypeSchemas.Id + "\" value=\"" + schFields.Id + "\">" + schFields.Name.SingleString + "</option>";
                   }
               }
               parent = parent.Parent;
           }
        } %>
    </select>
    
    <select class="select" id="schemaEType" onchange="filterMetadatas();" disabled="disabled"><%=schemas%></select>
    <select class="select" id="fieldEType" disabled="disabled"><%=metadatas%></select>
    <%=Html.Image("~/Content/Images/add.png",Html.Resource("Core, AddEntry"), new { onclick = "AddRequestFormField();"}) %>
    <span id="option-schemas" style="visibility: hidden; position:absolute;"></span>
    <span id="option-metadatas" style="visibility: hidden; position:absolute;"></span>
    <span id="deleteImgFormat" style="visibility: hidden; position:absolute;"><%=Html.Image("~/Content/Images/delete.png",Html.Resource("Core, Delete"), new { onclick = "DeleteRequestFormField('_ENTTYPEID_','_FIELDID_');"})%></span>
</asp:Content>
