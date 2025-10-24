<%@ Import Namespace="System.Threading"%>
<%@ Import Namespace="Adapting.Common.Culture"%>
<%@ Import Namespace="Adapting.Network.Controllers"%>
<%@ Import Namespace="Adapting.Network.Web.Helpers"%>
<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/TwoColumn.Master" AutoEventWireup="true" Inherits="System.Web.Mvc.ViewPage<Adapting.Network.Models.Contents.SchemaFormViewModel>" %>
<%@ Import Namespace="Adapting.Core.Membership" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
<%=Html.Include().Scripts(new[] { "EditFunctions.js", "PopupLib.js"}).Join().Compress().Render()%>

     <script type="text/javascript">

         $(document).ready(function () {
             var columnvalue =  <%=Model.Item.NumbersColumns%>;


             $("#NumbersColumns option[value='" +columnvalue+"']").attr("selected", true);
             console.log(typeof (cantidad));



       });

     </script>
<%
    using (Html.BeginForm("Save", "Schemas",new {entity=Model.EntityName}, FormMethod.Post, new {  name = "form" }))
    {%>
    
    
    <% = Html.Tabs(Model.LeftTabsActions,"tabs") %>
    <% if (!Model.IsNew())
       { %>
        <% = Html.Tabs(Model.RigthTabsActions, "tabs1")%>
    <%} %>
    
    <%= Html.HiddenFor(x => x.Id) %>   
    <%= Html.Hidden("hEntity", Model.EntityName) %>
    <div id="tabBasicData" class="tab-content">    
        <table class="grid" >    
            <tr>
                <td class="tcolumna1">
                    <%=Html.Label(Model.Item,"Code",Html.Resource("Core, Code")) %>
                </td>
                <td class="tcolumna2">
                    <%if (Model.IsCodeEditable)
                    { %>
                        <%=Html.UniqueCodeTextbox("code", Model.Item.Code ?? "", Url.Action("IsCodeAvaliable", "Schemas"))%>
                        <%=Html.ValidationMessage("code")%>
                    <%}
                    else
                    {%>
                        <%=Model.Item.Code%>
                        <%=Html.Hidden("code", Model.Item.Code)%>
                    <%}%>
                </td>
            </tr>   
            <tr>
                <td class="tcolumna1"><%=Html.Label(Model.Item, "Name", Html.Resource("Core, Name")) %></td>
                <td class="tcolumna2">
                    <% Html.RenderAction<DialogsController>(x => x.CreateLocalizationPopup("name", Model.Item.Name ?? new CultureString(Thread.CurrentThread.CurrentCulture.Name, ""), Model.Cultures, true)); %>
                    <%=Html.ValidationMessage("name")%>
                </td>
            </tr>
             <tr>
                <td class="tcolumna1">
                    <%=Html.Resource("Core, Entity")%>
                </td>
                <td class="tcolumna2">
                    <%= Html.Resource("Core, " + Model.EntityName)%>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1"><%=Html.Resource("Core, Hidden") %></td>
                <td class="tcolumna2">
                    <%= Html.CheckBox("hidden", Model.Item.Hidden) %>              
                </td>
            </tr>
            <tr>
                <td class="tcolumna1"><%=Html.Resource("Core, ShowInForm") %></td>
                <td class="tcolumna2">
                    <%= Html.CheckBox("showInForm", Model.Item.ShowInForm)%>  <%=Html.HelpTooltip("helpShowInForm",3,true,"ShowInForm") %> 
                               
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
             
            <td class="tcolumna1">
                        <%=Html.Label(Model.Item, "NumbersColumns", Html.Resource("Core, NumbersColumns"))%>
                    </td>
                    <td class="tcolumna2">
                         <% var ListOptions=CustomFieldExtensions.ReadDescriptions(); %>
                        <%=Html.DropDownList("NumbersColumns", ListOptions,"Seleccionar",new { @class="form-control"})%> 

            </td> 
            </tr>
            <tr>
            <% if ((new[] { "document", "casefolder", "webPage", "article", "service" }).Contains(Model.EntityName.ToLower()))
               { %>

            <td class="tcolumna1">
                        <%=Html.Label(Model.Item, "StatesWithoutEdition", Html.Resource("Core, StatesWithoutEdition"))%>
                    </td>
                    <td class="tcolumna2">
                        <%= Html.TextBox("statesWithoutEdition", Model.Item.StatesWithoutEdition) %> 
                        <%=Html.ValidationMessage("StatesWithoutEdition")%>
                        <%= Html.HelpTooltip("StatesWithoutEditionHelp", 0)%>                        
                    </td> 
            </tr>
            
            <%} else {%>
                    <%= Html.Hidden("statesWithoutEdition", Model.Item.StatesWithoutEdition) %>
                <%} %>
            <tr>
                <td class="tcolumna1"><%=Html.Label(Model.Item, "Description", Html.Resource("Core, Description")) %>:</td>
                <td class="tcolumna2">
                    <%=Html.TextArea("description", Model.Item.Description, new{cols=103})%>
                    <%=Html.ValidationMessage("description")%>
                </td>
            </tr>        
           
        </table>   
    </div>      
    <div id="Caccionesficha">
        <%= Html.AntiForgeryToken() %>
        <%= Html.Hidden("actionToRedirect", "") %>
        <%= Html.Hidden("params", "") %>
        <%=Html.Button("saveCloseButton", Html.Resource("Core, Save"), HtmlButtonType.Submit,"saveCloseMethod(\'" + Url.Action("List", "Schemas", new { entity = Model.EntityName }) + "')")%>
    
        <%=Html.SubmitButton("saveButton", Html.Resource("Core, SaveAndContinue"))%>        
        
        <%= Html.ActionLink(Html.Resource("Core, Cancel"), "List", "Schemas", new { entity = Model.EntityName }, null)%>
    </div>  
    
  
<%} %>
</asp:Content>