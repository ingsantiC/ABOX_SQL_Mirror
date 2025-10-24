<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<Adapting.Network.Web.Models.Contents.FieldViewModel>" %> 
<%@ Import Namespace="Adapting.Document.Metadata" %>
<%@ Import Namespace="Adapting.Document.Utils" %>
<%@ Import Namespace="System.Web.Mvc" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<div>
    <% var dataVal = new SignPdfStringBuilder(Model.Item.MinValue); %>
     <% var dataValMax = new SignPdfStringBuilder(Model.Item.MaxValue); %>

    <table class="grid">
         <tr>
            <td class="tcolumna1">
                <%=Html.Resource("Core,EnabledStates") %>
             
            </td>
            <td class="tcolumna2">
                <%=Html.UniqueCodeTextbox("EnabledStates", dataValMax != null && dataValMax.EnabledStates!= null  ? dataValMax.EnabledStates : "", null)%>
              
            </td>
        </tr>
         <tr>
            <td class="tcolumna1">
                <%=Html.Resource("Core,CodeRoleLinkWithUser") %>
             
            </td>
            <td class="tcolumna2">
                <%=Html.UniqueCodeTextbox("usersInRolelinkFilter", dataValMax != null && dataValMax.SignatureRoles!= null &&  !dataValMax.SignatureRoles.Contains("uro_") ? dataValMax.SignatureRoles : "", Url.Action("IsCodeNotAvaliable", "Fields", new{}))%>
              
            </td>
        </tr>
        <tr id="trMaxValue">
            <td class="tcolumna1"><%=Html.Resource("Core, UserCodeSign") %>:</td>
            <td class="tcolumna2">
                <span >
                    <%= Html.TextBox("SignatureGraph", Model.Id != 0 && !string.IsNullOrEmpty(dataValMax.SignatureGraph) ? dataValMax.SignatureGraph : "") %>
                 <%=Html.Hidden(Model.Item.Type + "MaxValue", dataValMax.ToString()) %>
                </span>
            </td>
        </tr>
        <tr name="<%= Model.Item.Type %>divMinCodeFieldSignatureType">
            <td class="tcolumna1"><%=Html.Resource("Core, UserCodeTypeSign") %>:</td>
            <td class="tcolumna2">
                <input type="text" 
                    id="<%=Model.Item.Type+"MinCodeFieldSignatureType" %>"
                    name="<%=Model.Item.Type+"MinCodeFieldSignatureType" %>"
                    value="<%= dataVal.CodeFieldSignatureType %>" />

            </td>
        </tr>
        <tr id="tr2">
            <td class="tcolumna1"><%=Html.Resource("Core, TypeSign") %>:</td>
            <td class="tcolumna2">
                <span>
                    <%= Html.DropDownList(Model.Item.Type+"MinSignatureType",
                        new SelectList(new List<dynamic>() {
                                new { Value = "mechanics", Text = Html.Resource("Core, Mechanics"), Selected = true },
                                new { Value = "digital", Text = Html.Resource("Core, Digital") },
                                new { Value = "mechanicsInfo", Text = Html.Resource("Core, MechanicsInfo") }
                        }, "Value", "Text", dataVal.SignatureType)) %>
                    <%=Html.Hidden(Model.Item.Type + "MinValue", Model.Item.MinValue) %>
                </span>
            </td>  
        </tr>
        <tr id="<%= Model.Item.Type %>divMinMaxNumberSignature">
            <td class="tcolumna1"><%=Html.Resource("Core, MaxNumberSignature") %>:</td>
            <td class="tcolumna2">
                <input type="number" 
                    id="<%=Model.Item.Type+"MinMaxNumberOfSignature" %>"
                    name="<%=Model.Item.Type+"MinMaxNumberOfSignature" %>"
                    value="<%=string.IsNullOrEmpty(dataVal.MaxNumberOfSignature) ? "1" : dataVal.MaxNumberOfSignature %>" 
                    onkeypress="return Check(event)" 
                    min="1" max="14"/ style="padding: 4px 4px 4px 4px;margin-right: 4px;margin-left: 4px;">

            </td>
        </tr>

        <tr id="<%= Model.Item.Type %>divMinState">
            <td class="tcolumna1"><%=Html.Resource("Core, TransitionToConfirmAndValidateSignature") %>:</td>
            <td class="tcolumna2"><%= Html.TextBox(Model.Item.Type+"MinState", dataVal.ConfirmAndValidateSignature) %></td>
        </tr>
        <tr id="<%= Model.Item.Type %>divMinTransition">
            <td class="tcolumna1"><%=Html.Resource("Core, TransitonToActivelyRejectSignature") %>:</td>
            <td class="tcolumna2"><%= Html.TextBox(Model.Item.Type+"MinTransition", dataVal.AcivelyRejectSignature) %></td>
        </tr>
    </table>
</div>

<script type="text/javascript">

    $("#SignPdfMinSignatureType").on('change', function (e) {
        updateMinValue();
    });

    $("#SignPdfMinMaxNumberOfSignature").on('change', function (e) {
        updateMinValue();
    });

    $("#SignPdfMinCodeFieldSignatureType").on('change', function (e) {
        updateMinValue();
    });
    $("#SignPdfMinTransition").on('change', function (e) {
        updateMinValue();
    });
    $("#SignPdfMinState").on('change', function (e) {
        updateMinValue();
    });
    $("#usersInRolelinkFilter").on('change', function (e) {
        
        updateMaxValue();
    });
    $("#SignatureGraph").on('change', function (e) {
        
        updateMaxValue();
    });
    $("#EnabledStates").on('change', function (e) {

        updateMaxValue();
    });
    

    function Check(e) {
        let key = (document.all) ? e.keyCode : e.which;

        if (key == 8) {
            return true;
        }

        let pattern = /[0-9]/;
        let endkey = String.fromCharCode(key);
        return pattern.test(endkey);
    }

    function updateMinValue() {
        var signatureType = 'SignatureType=' + $('#SignPdfMinSignatureType').val();

        let valueNumberSignature = $("#SignPdfMinMaxNumberOfSignature").val();
        valueNumberSignature = valueNumberSignature === "" ? "0" : valueNumberSignature;

        var maxNumberSignature = 'MaxNumberOfSignature=' + valueNumberSignature;
        var confirmAndValidateSignature = 'ConfirmAndValidateSignature=' + $('#SignPdfMinState').val();
        var acivelyRejectSignature = 'AcivelyRejectSignature=' + $('#SignPdfMinTransition').val();
       
        var codeFieldSignatureType = "CodeFieldSignatureType=" + $('#SignPdfMinCodeFieldSignatureType').val()


        var format = signatureType + ";" + confirmAndValidateSignature + ";" + acivelyRejectSignature + ";" + maxNumberSignature + ";" + codeFieldSignatureType;

        $("#SignPdfMinValue").val(format);
    }
    function updateMaxValue() {
        
        var SignatureGraph = 'SignatureGraph=' + $('#SignatureGraph').val();

        var roleLinkMinValue = $('#usersInRolelinkFilter').val() != "undefined" ? $('#usersInRolelinkFilter').val() :""

        var SignatureRoles = 'SignatureRoles=' + roleLinkMinValue;
        var EnabledStatesStrign = $('#EnabledStates').val();
        var EnabledStates = 'EnabledStates=' + EnabledStatesStrign;

        var format = SignatureGraph + ";" + SignatureRoles + ";" + EnabledStates;
        
        $("#SignPdfMaxValue").val(format);
    }

    $(document).ready(function () {
        updateMinValue();
        updateMaxValue();
    });

</script>
