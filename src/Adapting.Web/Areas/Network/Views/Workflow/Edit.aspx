<%@ Import Namespace="Adapting.Core.Contents" %>
<%@ Import Namespace="Adapting.Core.Web.Settings"%>
<%@ Import Namespace="System.Threading"%>
<%@ Import Namespace="Adapting.Common.Culture"%>
<%@ Import Namespace="Adapting.Core.Workflow" %>
<%@ Import Namespace="Adapting.Network" %>
<%@ Import Namespace="Adapting.Network.Controllers"%>
<%@ Import Namespace="Adapting.Network.Web.Helpers"%>
<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master" Inherits="System.Web.Mvc.ViewPage<Adapting.Core.Models.Workflow.WorkflowFormViewModel>" %>
<%@ Import Namespace="Adapting.Core.Membership" %>

<asp:Content ID="Content1" ContentPlaceHolderID="Head" runat="server">
	    <%= Html.AddScript(Url.Content("~/Content/Javascript/EditFunctions.js"),
                        Url.Content("~/Content/Javascript/TabFunctions.js"),
	                    Url.Content("~/Content/Javascript/PopupLib.js"),
                        Url.Content("~/Content/CodeMirror/codemirror.js"))%>
        <link rel="stylesheet" href="<%= Url.Content("~/Content/CodeMirror/style.css") %>" type="text/css" />  
   <style type="text/css">
        #PopupBpmn {
            padding: 0; /* quita padding extra */
            overflow: hidden; /* evita scroll doble */
        }

        #PopupBpmn iframe {
            width: 100%;
            height: 100%;
            border: none;
            display: block;
        }
    </style>
        <script type="text/javascript">
           
            $(document).ready(function () {
                $("#openBtn").click(function (event) {
                    event.preventDefault();
                    $("#PopupBpmn").dialog("open");
                    $("#PopupBpmn").dialog({
                        autoOpen: true,
                        modal: true,
                        bgiframe: true,
                        width: $(window).width() - 50,   // casi todo el ancho
                        height: $(window).height() - 50, // casi todo el alto
                        draggable: true,
                        resizable: true,
                        buttons: {
                            "Cerrar": function () {
                                $(this).dialog("close");
                            }
                        }

                    });
                });
                var editor = CodeMirror.fromTextArea('xmlContent', {
                    height: "330px",
                    parserfile: "parsexml.js",
                    stylesheet: '<%= Url.Content("~/Content/CodeMirror/xmlcolors.css") %>',
                    path: '<%= Url.Content("~/Content/CodeMirror/") %>',
                    continuousScanning: 500,
                    lineNumbers: true,
                    content: document.getElementById("xmlContent").value
                });

                $(".wf_img").each(function (index) {
                    var ref = $(this).attr("src");
                    $(this).wrap("<a href='" + ref + "'></a>");
                });
            });

        </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <%
        using (Html.BeginForm("Save", "Workflow", FormMethod.Post, new { id = "form", name = "form", enctype = "multipart/form-data" }))
        {
    %>
        <%= Html.HiddenFor(x => x.Id)%>
        <%= Html.Hidden("isDmn", Model.IsDMN) %>
           
        <%= Html.CustomFieldTabs(null, null, false)%>  
                   
        <% if (!Model.IsNew())
           { %>
            <%= Html.Tabs(Model.RigthTabsActions, "tabs1")%>
        <%} %>
    
       <div id="tabBasicData" class="tab-content">
            <table class="grid">         
                  <tr>
                <td class="tcolumna1"><%=Html.Label(Model.Item, "Code", Html.Resource("Core, Code")) %>:</td>
                <td class="tcolumna2">           
                    <% if (Model.IsNew() && Model.IsCodeEditable)
                       { %>
                        <%= Html.UniqueCodeTextbox("code", Model.Item.Code, Url.Action("IsCodeAvailable", "Workflow", new { oldCode = Model.Item.Code ?? "" }))%>
                        <%=Html.ValidationMessage("code")%>
                    <%}else{ %>
                        <%= Html.TextBox("code", Model.Item.Code) %>
                        <%= Html.ValidationMessage("code")%>
                    <%} %>
                </td>
            </tr> 
                
                <tr>
                    <td class="tcolumna1" style="width: 100px;">
                        <%= Html.Label(Model.Item, "Name", Html.Resource("Core, Name"))%>
                    </td>
                    <td class="tcolumna2">   
                        <% Html.RenderAction<DialogsController>(x => x.CreateLocalizationPopup("name", Model.Item.Name ?? new CultureString(Thread.CurrentThread.CurrentCulture.Name, ""), GlobalSettings.Current.AvailableCultures, false)); %>
                        <br />                                                         
                        <%//= Html.UniqueCodeTextbox("name", Model.Item.Name.SingleString, Url.Action("IsCodeAvailable", "Workflow", new { oldCode = Model.Item.Name.SingleString ?? "" }))%>
                        <%=Html.ValidationMessage("name")%>                    
                    </td>
                </tr>
                 <tr>
                    <td class="tcolumna1"><%= Html.Resource("Workflow, Entity")%></td>
                    <td class="tcolumna2">
                        <%= Html.DropDownList("entity", new SelectList(Model.Entities, "Key", "Value", Model.Item.EntityName), Html.Resource("Workflow, SelectEntity"))%>&nbsp;
                        <%=Html.ValidationMessage("name")%>   
                    </td>
                </tr> 
                
                <tr>
                    <td class="tcolumna1"><%= Html.Resource("Workflow, Available")%></td>
                    <td class="tcolumna2">
                        <%= Html.CheckBox("available", Model.Item.IsAvailable)%>&nbsp;
                        <%=Html.HelpTooltip("WorkflowAvailableHelp", 0)%>
                    </td>
                </tr> 
                
                <tr>
                    <td class="tcolumna1"><%= Html.Resource("Workflow, Frozen")%></td>
                    <td class="tcolumna2">
                        <%= Html.CheckBox("frozen", Model.Item.IsFrozen)%>&nbsp;
                        <%=Html.HelpTooltip("WorkflowFrozenHelp", 0)%>
                    </td>
                </tr> 
                    
                <% if (User.IsInRole(Role.SuperUser) || User.IsInRole(Role.Partner))
               { %>
                <tr>
                    <td class="tcolumna1">
                        <%=Html.Label(Model.Item, "IsProtected", Html.Resource("Core, Protected"))%>
                    </td>
                    <td class="tcolumna2">
                        <%= Html.CheckBox("isProtected", Model.Item.IsProtected) %>&nbsp;                  
                        <%= Html.HelpTooltip("IsProtectedHelp", 0)%>                        
                    </td>                
                </tr>
                <%} else {%>
                    <%= Html.Hidden("isProtected", Model.Item.IsProtected) %>
                <%} %>
                              
                <tr>
                    <td class="tcolumna1"><%=Html.Resource("Workflow, Workflowfile") %></td>
                    <td class="tcolumna2">
                        <%        
                        if (!Model.IsNew() && Model.Item.WorkflowFile != null)
                        {%>
                        <span id="workflowXmlFile">
                            <%= Html.FileImageActionLink(Model.Item.WorkflowFile, "GetFile", "File", new { id = Model.Item.WorkflowFile.Id, repository = Adapting.Network.NetworkModule.WorkflowRepository })%>
                            <%= Html.ActionLink<FileController>(x => x.GetFile(Model.Item.WorkflowFile.Id.ToString(), Adapting.Network.NetworkModule.WorkflowRepository), Model.Item.WorkflowFile.Name)%>
                            &nbsp; <% if (Model.HaveBpmnFile)
                                      { %>- <%= Html.ActionLink("Descargar BPMN", "GetBpmn", new {id = Model.Item.Id}) %>       &nbsp;&nbsp;  <% } %>                   
                            (<a href="#" onclick="$('#xmldiv').show()"><%=Html.Resource("Core, OnLineEdit")%></a>) 
                           
                                                      
                        </span>
                         <% if (Model.HaveBpmnFile) { %> -&nbsp;
                           <%-- <button id="openBtn">Ver Online BPMN </button>--%>
                                    <a href="https://bpmn.io/" target="_blank"><%=Html.Resource("Ver Online BPMN")%></a> - 
                                 <%= Html.ActionLink("Editar BPMN", "#", null, new { id = "openBtn" }) %>
                              <div id="PopupBpmn"  style="display:none;">
                                 <iframe src="https://demo.bpmn.io/" id="iframeWeb"></iframe>        
                              </div>
                        <% } %> 
                         <br /> 
                        <%} %>
                        <input type="file" id="workflowFile" name="workflowFile" value="<%= Model.Item.WorkflowFile == null ? string.Empty : Model.Item.WorkflowFile.Path %>"/>&nbsp;
                        <%=Html.ValidationMessage("workflowFile")%>
                    </td>
                </tr>
                <tr>
                    <td class="tcolumna1">
                        <%=Html.Label(Model.Item, "Image", Html.Resource("Core, Image")) %>
                    </td>
                    <td class="tcolumna2">
                        <% if (Model.IsNew())
                           {%>
                            <%=Html.ShowImageByEntityDeleteLink("workflowImage",String.Empty, Workflow.ImageSuffix, NetworkModule.WorkflowImagesRepository, "Workflow", "DeleteImage", "Network", String.Empty, String.Empty, "class='wf_img'", " " + Html.Resource("Core, Delete")) %>
                        <%}else
                           {%>
                                <%=Html.ShowImageByEntityDeleteLink("workflowImage",Model.Item.Id.ToString(), Workflow.ImageSuffix, NetworkModule.WorkflowImagesRepository, "Workflow", "DeleteImage", "Network", Model.Item.Name.ToString(), string.Empty, "class='wf_img', width='800' height='300'", " " + Html.Resource("Core, Delete"), false) %>
                           <%} %>
                    </td>
                </tr>     
                <tr>
                    <td class="tcolumna1">
                        <%=Html.Label("ExternalReport", Html.Resource("Core, ExternalReport")) %>
                    </td>
                    <td class="tcolumna2">
                       <%=Html.TextArea("ExternalReport",Model.Item.ExternalReport,new {style="width: 399px; height: 121px;" }) %>
                    </td>
                </tr>
            </table>
        </div>
        
        <br />        
        <div id="xmldiv" class="xmleditor" style="display:none">                
                <%= Html.TextArea("xmlContent", Model.XmlContent, 40, 100, new { style = "display:none" })%>        
        </div>
        <br />

        <div id="Caccionesficha">
            <%= Html.AntiForgeryToken() %>
            <%= Html.Hidden("actionToRedirect", "") %>
            <%= Html.Button("saveCloseButton", Html.Resource("Core, Save"), HtmlButtonType.Submit, string.Format("javaScript:saveCloseMethod(\'{0}\');", Url.Action("List")))%>
            <%= Html.SubmitButton("saveButton", Html.Resource("Core, SaveAndContinue")) %>                       
            <%= Html.ActionLink<WorkflowController>(x => x.List(null),Html.Resource("Core,Cancel")) %>
        </div>
        <%} %>

</asp:Content>
