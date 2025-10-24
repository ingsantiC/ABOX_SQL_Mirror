<%@Import Namespace="Adapting.Network.Models" %>
<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<LevelRiskPermissionViewModel>" %>
<script type="text/javascript">
    $(document).ready(function () {
        $('#ListOptions').text($("#RiskLevelInformation option:selected").text());
        $('#MotiveRisks').text($("#MotiveRisk").val());
        $('#DateExpiryRisks').text($('#DateExpiryRisk').val());
        $('#DateExpiryReserved').text($('#DateReserved').val());
        var Execute = '<%=Model.IsExecutePermission%>';
        var Assign = '<%=Model.IsAssignPermission%>';
        HashExpired(Execute, Assign);
        $("#RiskLevelInformation").change(function () {
            HashExpired(Execute, Assign);
        });
    });
    function CallController(val) {
        var URLdomain = window.location.host;
        var urlprotocol = location.protocol;
        var base = AppConfig.baseUrl;
        $.ajax({
            url: urlprotocol + "//" + URLdomain + base + "Document/LevelRiskPermission/AssignPermission",
            type: "post",
            dataType: "json",
            data: { Id: val, IsInheritChecks: 'False' },
            success: function (data) {
                if (data == "False") {
                    alert("No se han Asignado Permisos");
                } else {
                    alert(data);
                    location.reload();
                }
            },
            error: function (response) {
            }
        });

    }
    function HashExpired(Execute, Assign) {
        var Level = $("#RiskLevelInformation option:selected").text();
        var LevelAction = $("#ListOptions").text();
        if (Level.toLowerCase().includes("reservada") || LevelAction.toLowerCase().includes("reservada")) {
            if (Assign == 'True' && Execute == 'True') {
                $('#ExpiryDateRiskInformation').show();
                $('.DateRisk').show();
                $('#DateExpiryReserved').hide();
                $('#DateExpiryReserved').prop("disabled", true);
                $('.DateExpired').hide();
                //console.log('1');
                return;
            } else if (Assign == 'True' && Execute == 'False') {
                $('#ExpiryDateRiskInformation').hide();
                $('#DateExpiryReserved').show();
                $('#DateExpiryReserved').prop("disabled", false);
                $('.DateExpired').show();
                $('.DateRisk').hide();
                //console.log('2');
                return;
            } else if (Assign == 'False' && Execute == 'False') {
                $('#ExpiryDateRiskInformation').hide();
                $('#DateExpiryReserved').show();
                $('#DateExpiryReserved').prop("disabled", false);
                $('.DateExpired').show();
                $('.DateRisk').hide();
                //console.log('3');
                return;
            }
        } else {
            $('#DateExpiryReserved').hide();
            $('.DateExpired').hide();
            $('#DateExpiryReserved').prop("disabled", true);
            $('#ExpiryDateRiskInformation').show();
            $('.DateRisk').show();
            //console.log('4');
            return;
        }
    }
    function InheritLevelRisk(val) {
        var URLdomain = window.location.host;
        var urlprotocol = location.protocol;
        var base = AppConfig.baseUrl;
        $.ajax({
            url: urlprotocol + "//" + URLdomain + base + "Document/LevelRiskPermission/InheritLevelRisk",
            type: "post",
            dataType: "json",
            data: { Id: val },
            success: function (data) {
                location.reload();
            },
            error: function (response) {
            }
        });
    }
</script>
<%using (Html.BeginForm("IsAssignPermission", "LevelRiskPermission", FormMethod.Post, new { id = "form", name = "form" }))
          {%>
                <%=Html.Hidden("id", Model.Id)%>
                <%=Html.Hidden("DateReserved", Model.expirydaterisk_reserved)%>
                <%=Html.Hidden("MotiveRisk", Model.MotiveRiskInformation)%>
                <%=Html.Hidden("DateExpiryRisk", Model.ExpiryDateRiskInformation)%>
                

        <div id="tabBasicData" class="tab-content">
            <table class="grid">
                <caption><%=Html.Resource("Core, CaptionLevelRiskPermission")%></caption>
                    <tbody>
                       <%if(Model.CanPermission_All){%>
                         <%if(bool.Parse(Model.IsAssignPermission)){ %>
                            <tr>
                                <td class="tcolumna1" style="width: 150px"><%=Html.Resource("Core, LabelLevelRiskPermission")%></td>
                                <td class="tcolumn2">
                                    <span id="ListOptions"></span>
                                        <% var DefaultRisk=Html.Resource("Core, DefaultLevelRisk");
                               				var ListOptions=Model.GetRiskLevelInformation(DefaultRisk); %>
                           				<%=Html.DropDownList("RiskLevelInformation", ListOptions, new { @class="form-control", @style="visibility:hidden"})%>
                                </td>
                            </tr>
                            <tr>
                                <td class="tcolumna1" style="width: 150px"><%=Html.Resource("Core, LabelMotiveRiskPermission")%></td>
                                <td class="tcolumn2">
                                    <span id="MotiveRisks"></span>
                                </td>
                            </tr>
                            <tr class="DateExpired">
                                <td class="tcolumna1" style="width: 150px" ><%=Html.Resource("Core, LabelExpiryDateRiskReserved")%></td>
                                <td class="tcolumna2">
                                    <span id="DateExpiryReserved"></span>
                                </td>                     
                            </tr>
                            <tr class="DateRisk">
                                <td class="tcolumna1" style="width: 150px"><%=Html.Resource("Core, LabelExpiryDateRiskPermission")%></td>
                                <td class="tcolumna2">
                                    <span id="DateExpiryRisks"></span>
                                </td>                     
                            </tr>
                        <%}else{ %>
                            <tr>
					            <td class="tcolumna1" style="width: 150px"><%=Html.Resource("Core, LabelLevelRiskPermission")%></td>
					            <td class="tcolumna2">
					                <% var DefaultRisk=Html.Resource("Core, DefaultLevelRisk");
                               			var ListOptions=Model.GetRiskLevelInformation(DefaultRisk); %>
                           			<%=Html.DropDownList("RiskLevelInformation", ListOptions, new { @class="form-control"})%>
					            </td>
				            </tr>
                            <tr>
					            <td class="tcolumna1" style="width: 150px"><%=Html.Resource("Core, LabelMotiveRiskPermission")%></td>
					            <td class="tcolumn2"><%=Html.TextArea("MotiveRiskInformation", Model.MotiveRiskInformation ?? "", new {maxlength = "255"})%></td>
				            </tr>
                            <tr class="DateExpired">
                                <td class="tcolumna1" style="width: 150px"><%=Html.Resource("Core, LabelExpiryDateRiskReserved")%></td>
                                <td class="tcolumna2">
                                    <input type="number" id="DateExpiryReserved" value="<%=Model.expirydaterisk_reserved%>" name="DateExpiryReserved" min="1" required="required">
                                </td>                     
                            </tr>
                            <tr class="DateRisk">
					            <td class="tcolumna1" style="width: 150px"><%=Html.Resource("Core, LabelExpiryDateRiskPermission")%></td>
					            <td class="tcolumna2"><input type="date" value="<%=Model.ExpiryDateRiskInformation%>" id="ExpiryDateRiskInformation" name="ExpiryDateRiskInformation"/></td>
				            </tr>
                        <%} %>
                        <tr>
	                        <%if(bool.Parse(Model.IsAssignPermission)){%>
                                <%if(bool.Parse(Model.IsExecutePermission)){ %>
                                    <td class="tcolumna1" style="width: 150px"><input type="submit" name="AssignPermission" value="<%=Html.Resource("Core, QuitPermission")%>"></td>
                                    
                            <%}else{ %>
                                    <td class="tcolumna1" style="width: 150px"><input type="submit" name="AssignPermission" value="<%=Html.Resource("Core, ReturnPermission")%>"></td>
                                <%} %>
		                            
	                        <%}else{%>
		                            <td class="tcolumna1" style="width: 150px"><input type="submit" name="AssignPermission" value="<%=Html.Resource("Core, AssignPermission")%>"></td>
                                    <td class="tcolumna2"><a href="#" onclick="InheritLevelRisk('<%=Model.Id%>')"><%=Html.Resource("Core, InheritRiskLevel")%></a></td>
		                    <%}%>    
                            <%if(!bool.Parse(Model.IsExecutePermission) && bool.Parse(Model.IsAssignPermission)){%>
		                        <td class="tcolumna2"><input type="button" name="ExecutePermission" value="<%=Html.Resource("Core, ExecutePermission")%>" onclick="CallController('<%=Model.Id%>')" /></td>
		                    <%}%>        
                        </tr>
                       <%}else{%>
                                <%if(!Model.CanPermission_Edit && !Model.CanPermission_New && !Model.CanPermission_Delete){ %>
                                    <tr>
                                        <td class="tcolumna1" style="width: 150px"><%=Html.Resource("Core, LabelLevelRiskPermission")%></td>
                                        <td class="tcolumna2">
                                            <span id="ListOptions"></span>
                                            <%var DefaultRisk=Html.Resource("Core, DefaultLevelRisk");
                                               var ListOptions=Model.GetRiskLevelInformation(DefaultRisk); %>
                                           <%=Html.DropDownList("RiskLevelInformation", ListOptions, new { @class="form-control", @style="visibility:hidden"})%>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td class="tcolumna1" style="width: 150px"><%=Html.Resource("Core, LabelMotiveRiskPermission")%></td>
                                        <td class="tcolumna2">
                                           <span id="MotiveRisks"></span>
                                        </td>
                                    </tr>
                                    <tr class="DateExpired">
                                            <td class="tcolumna1"  style="width: 150px"><%=Html.Resource("Core, LabelExpiryDateRiskReserved")%></td>
                                            <td class="tcolumna2" >
                                                <span id="DateExpiryReserved"></span>
                                            </td>                     
                                        </tr>
                                    <tr class="DateRisk">
                                       <td class="tcolumna1" style="width: 150px"><%=Html.Resource("Core, LabelExpiryDateRiskPermission")%></td>
                                       <td class="tcolumna2">
                                            <span id="DateExpiryRisks"></span>
                                       </td>                     
                                    </tr>
                                <%}else{%>
                                    <%if(bool.Parse(Model.IsAssignPermission)){ %>
                                        <tr>
                                            <td class="tcolumna1" style="width: 150px"><%=Html.Resource("Core, LabelLevelRiskPermission")%></td>
                                            <td class="tcolumna2">
                                                <span id="ListOptions"></span>
                                                    <% var DefaultRisk=Html.Resource("Core, DefaultLevelRisk");
                               					        var ListOptions=Model.GetRiskLevelInformation(DefaultRisk); %>
                           					        <%=Html.DropDownList("RiskLevelInformation", ListOptions, new { @class="form-control", @style="visibility:hidden"})%>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="tcolumna1" style="width: 150px"><%=Html.Resource("Core, LabelMotiveRiskPermission")%></td>
                                            <td class="tcolumna2">
                                                <span id="MotiveRisks"></span>
                                            </td>
                                        </tr>
                                        <tr class="DateExpired">
                                            <td class="tcolumna1"  style="width: 150px"><%=Html.Resource("Core, LabelExpiryDateRiskReserved")%></td>
                                            <td class="tcolumna2" >
                                                <span id="DateExpiryReserved"></span>
                                            </td>                     
                                        </tr>
                                        <tr class="DateRisk">
                                            <td class="tcolumna1" style="width: 150px"><%=Html.Resource("Core, LabelExpiryDateRiskPermission")%></td>
                                            <td class="tcolumna2">
                                                <span id="DateExpiryRisks"></span>
                                            </td>                     
                                        </tr>
                                    <%}else{ %>
                                        <tr>
					                        <td class="tcolumna1" style="width: 150px"><%=Html.Resource("Core, LabelLevelRiskPermission")%></td>
					                        <td class="tcolumna2">
					                            <% var DefaultRisk=Html.Resource("Core, DefaultLevelRisk");
                               					    var ListOptions=Model.GetRiskLevelInformation(DefaultRisk); %>
                           					    <%=Html.DropDownList("RiskLevelInformation", ListOptions, new { @class="form-control"})%>
					                        </td>
				                        </tr>
                                        <tr>
					                        <td class="tcolumna1" style="width: 150px"><%=Html.Resource("Core, LabelMotiveRiskPermission")%></td>
					                        <td class="tcolumn2"><%=Html.TextArea("MotiveRiskInformation", Model.MotiveRiskInformation ?? "", new {maxlength = "255"})%></td>
				                        </tr>
                                        <tr class="DateExpired">
					                        <td class="tcolumna1" style="width: 150px"><%=Html.Resource("Core, LabelExpiryDateRiskReserved")%></td>
					                        <td class="tcolumna2"><input type="number" id="DateExpiryReserved" value="<%=Model.expirydaterisk_reserved%>" name="DateExpiryReserved" min="1" required="required"></td>
                                        </tr>
                                        <tr class="DateRisk">
					                        <td class="tcolumna1" style="width: 150px"><%=Html.Resource("Core, LabelExpiryDateRiskPermission")%></td>
					                        <td class="tcolumna2"><input type="date" value="<%=Model.ExpiryDateRiskInformation%>" id="ExpiryDateRiskInformation" name="ExpiryDateRiskInformation"/></td>
                                        </tr>
                                    <%} %>
                                    <tr>
                                        <%if(Model.CanPermission_New && !(bool.Parse(Model.IsAssignPermission))){%>
                                            <td class="tcolumna1" style="width: 150px"><input type="submit" name="AssignPermission" value="<%=Html.Resource("Core, AssignPermission")%>"></td>
                                             <%if(Model.CanPermission_Edit) {%>
                                                <td class="tcolumna2"><a href="#" onclick="InheritLevelRisk('<%=Model.Id%>')"><%=Html.Resource("Core, InheritRiskLevel")%></a></td>
                                             <%}%>
                                        <%}%>
                                        <%if(Model.CanPermission_Delete && (bool.Parse(Model.IsAssignPermission))){%>
                                            <%if(bool.Parse(Model.IsExecutePermission)){ %>
                                                <td class="tcolumna1" style="width: 150px"><input type="submit" name="AssignPermission" value="<%=Html.Resource("Core, QuitPermission")%>"></td>
                                            <%}else{ %>
                                                <td class="tcolumna1" style="width: 150px"><input type="submit" name="AssignPermission" value="<%=Html.Resource("Core, ReturnPermission")%>"></td>
                                            <%} %>
                                        <%}%>
                                        <%if(!(bool.Parse(Model.IsExecutePermission)) && bool.Parse(Model.IsAssignPermission) && Model.CanPermission_Edit){ %>
                                        
                                            <td class="tcolumna1"><input type="button" name="ExecutePermission" value="<%=Html.Resource("Core, ExecutePermission")%>" onclick="CallController('<%=Model.Id%>')" /></td>
                                        <%}%>
                                    </tr>
                                <%}%>
                       <%}%>
                         
                    </tbody>
            </table>
            <p> * Los niveles de riesgo tienen una configuración predefinida que se aplica por flujo o manualmente. Si incluye una fecha de vencimiento, el sistema eliminará el nivel de riesgo asignado automáticamente al llegar a la fecha y el contenido regresará a su estado inicial (riesgo no asignado).</p>
        </div>
    <%}%>