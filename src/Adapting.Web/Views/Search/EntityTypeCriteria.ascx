<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<EntityTypeCriteriaModel>" %>

<%@ Import Namespace="Adapting.Core.Web.Models.Search" %>
<%@ Import Namespace="Adapting.Common.Lucene" %>
<%@ Import Namespace="Adapting.Core.Metadata" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="Adapting.Document" %>

<%= Html.AddScript(Url.Content("~/Content/Javascript/PopupLib.js")) %>

<script>
    $(document).ready(function() {
        <% if (Model.SelectedOperator.Equals(OperatorSearchType.Contains) || Model.SelectedOperator.Equals(OperatorSearchType.NotContains))
           { %>
                $("#treeType").hide();
                $("#textType").show();
        <% }
           else
           { %> 
                $("#textType").hide();
        <% }%>

           $("#operator_EntityType").change(function() {
               if ($("#operator_EntityType").val() == "Contains" || $("#operator_EntityType").val() == "NotContains") {
                $("#treeType").hide();
                $("#textType").show();
                $("#value_EntityType").val("");
            } else {
                $("#treeType").show();
                $("#textType").hide();
            }
        });
    });
</script>

<tr id="tr-<%=Model.Name%>">

    <td class="tcolumna1">
        <%=Html.Resource(Model.Label) %>
    </td>

    <td class="tcolumna2">

        <%=Html.Hidden("horderDocumentTypesByName", DocumentSettings.Current.OrderDocumentTypesByName)%>
        <%=Html.DropDownList("operator_" + Model.Name, new SelectList(Model.Operators ?? new Dictionary<OperatorSearchType, string>(), "Key", "Value", Model.SelectedOperator))%>
        
        <!--%=Html.DropDownList(string.Format("value_{0}", Model.Name), new SelectList(Model.AllTypes, "Id", "Name.SingleString", Model.TypeBase != null ? Model.TypeBase.Id.ToString() : ""), Html.Resource("Core, SelectEntity", Html.Resource("Core, EntityType")))%-->
        <!--%=Html.TreeEntityTypeDropDownList(Model.AllTypes, string.Format("value_{0}", Model.Name), Model.TypeBase, Html.Resource("Core, SelectEntity", Html.Resource(Model.Label)), new { Class = "updateInput" ,onChange="$('#"+Model.Name+"_changed').val(true);"})%-->
        <!--%=Html.ModalPopupWithUniqueResult<EntityTypeBase, Guid>("hDocumentTypeId", Url.Action("ShowPopupDocumentTypeSelection", "DocumentTypes", new { id = Guid.Empty, newMode = true, hasNotLinkedDocumentTypes = true }),  Html.Resource("Core, SelectType"), null, "720", "500")%-->

        <% 
            switch (Model.EntityName.ToLower())
            {
                case "document":%>
                  
                   <span id="treeType">
                    <%=Html.ModalPopupWithUniqueResult<EntityTypeBase, Guid>("hDocumentTypeId", Url.Action("ShowPopupDocumentTypeSelection", "DocumentTypes", new { Area = "Document", Id = Guid.Empty, hasNotLinkedDocumentTypes = true }), Html.Resource("Core, SelectType"), null, "720", "500")%>
                    &nbsp;
                    <%=Html.ActionLink(string.Format("({0})",Html.Resource("Core, Clear")), "Show", "DocumentTypes", new { }, new { id = "ClearEntityTypeCriteria" })%>
                     
                    </span>
                   
                    <span id="textType" hidden="">
                    <%=Html.TextBox(string.Format("value_{0}",Model.Name))%>
                    </span>

                    <%break;
                    
                case "folder":%>
                    <%=Html.TreeEntityTypeDropDownList(Model.AllTypes, string.Format("value_{0}", Model.Name), Model.TypeBase, Html.Resource("Core, SelectEntity", Html.Resource(Model.Label)), new { Class = "updateInput" , onChange = "$('#"+Model.Name+"_changed').val(true);"})%>
                    <%break;

                case "casefolder":%>
                <span id="treeType">
                    <%=Html.ModalPopupWithUniqueResult<EntityTypeBase, Guid>("hCaseFolderTypeId", Url.Action("ShowPopupCaseFolderTypeSelection", "CaseFolderTypes", new { Area = "Document", hasExcludedCaseFolderTypes = false }), Html.Resource("Core, SelectType"), null, "740", "500")%>
                    &nbsp;
                    <%=Html.ActionLink(string.Format("({0})",Html.Resource("Core, Clear")), "Show", "CaseFolders", new { }, new { id = "ClearEntityTypeCriteria" })%>
                 </span>
                   
                    <span id="textType" hidden="">
                    <%=Html.TextBox(string.Format("value_{0}",Model.Name))%>
                    </span>    
                    <%break;

                 // -------------   MÓDULO DE ARCHIVO -----------------------------------      
                case "container":%>
                    <%=Html.TreeEntityTypeDropDownList(Model.AllTypes, string.Format("value_{0}", Model.Name), Model.TypeBase, Html.Resource("Core, SelectEntity", Html.Resource(Model.Label)), new { Class = "updateInput" , onChange = "$('#"+Model.Name+"_changed').val(true);"})%>
                    <%break;
                // -------------   FINALIZA MÓDULO DE ARCHIVO -----------------------------------
            }
        %>
        
        <%=Html.Hidden(Model.Name + "_changed") %>
        <%=Html.HelpTooltip("EntityTypeSearchHelp", 0)%>

    </td>

</tr>

<script type="text/javascript">

    $(document).ready(function () {

        //$("#value_<%=Model.Name%>").change(function () {
          //  $("#<%=Model.Name%>_changed").val(true);
        //});

        $("#txthDocumentTypeId").text('<%=Model.DocumentTypeName %>');
        $("#txthCaseFolderTypeId").text('<%=Model.DocumentTypeName %>');

        $("#ClearEntityTypeCriteria").click(function () {

            var strNone = '<%=Html.Resource("Core, None") %>';

            $("#txthDocumentTypeId").text(strNone);
            $("#hDocumentTypeId").val("");

            $("#txthCaseFolderTypeId").text(strNone);
            $("#hCaseFolderTypeId").val("");

            $("#value_<%=Model.Name%>").val("");

            return false;
        });
    })  

</script>