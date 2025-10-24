<%@ Import Namespace="Adapting.Core.Web.Metadata"%>
<%@ Import Namespace="Adapting.Network.Controllers"%>
<%@ Import Namespace="Adapting.Common.Culture"%>
<%@ Import Namespace="System.Threading"%>
<%@ Import Namespace="Adapting.Network.Web.Helpers"%>
<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<Adapting.Network.Web.Models.Contents.FieldViewModel>" %>

<%= Html.AddScript(Url.Content("~/Content/Javascript/ListElementsFunctions.js")) %>

<div id="divListElements" >
    <table class="grid">
        <tr>
            <td class="tcolumna2" colspan = "2">
                <b><%=Html.Resource("Core, ListElements") %> </b>
                
                <input type="button" class="iBoton1" name="Button" value="Nuevo elemento" onclick="javascript:CreateListElement('','<%=Model.Cultures.ParseArrayStringToString() %>');" />
                <br />
                <input type="hidden" name="listValues" id="listValues" value="<%= Model.ListValues %>" /><br />
                
                <ul id="ulListElements" class="dragdroplist">
                    <%
                        var item = Model.Item as ListField;
                        if (item != null && item.ListElements.Count > 0)
                        {
                            foreach (var element in item.ListElements)
                            {
                                %>
                                <li id="liElement<%=element.Id%>" class="item">
                                    <% Html.RenderAction<DialogsController>(x => x.CreateLocalizationPopup("listElement" + element.Id, element.Value, Model.Cultures, false));%>                                            
                                    <img src="<%= Url.Content("~/Content/Images/delete.png") %>" alt="Borrar elemento" onclick="RemoveListElement('<%=element.Id %>', '<%= Url.Action("CanRemoveEntry", "MasterLists", new { entryId = element.Id, isMasterList = "False"}) %>');" />
                                    <span><b>Código:</b><%= Html.TextBox("listElementCode"+element.Id, string.IsNullOrEmpty(element.Code) ? element.Id.ToString() : element.Code, new { style = "margin-top: .2rem", onChange = "isValidCode('listElementCode"+element.Code+"','/Core/Fields/IsListElementCodeAvaliable?&code="+element.Code+"&idElement="+element.Id+"','Código no válido')"}) %></span> <span> <b>Id: </b><%= element.Id %></span>
                                </li>
                                <%
                            }
                        }
                        else
                        {%>
                            <li id="liElementNew1" class="item">
                                <% Html.RenderAction<DialogsController>(x => x.CreateLocalizationPopup("listElementNew1", new CultureString(Thread.CurrentThread.CurrentCulture.Name,""), Model.Cultures, false));%>                                
                                <span><b>Código:</b><%= Html.TextBox("listElementCodeNew1", 1, new { style = "margin-top: .2rem", onChange = "isValidCode('listElementCodeNew1','/Core/Fields/IsListElementCodeAvaliable?&code=1&idElement=1','Código no válido')"}) %></span> <span> <b>Id: </b></span>
                            </li>
                        <%}%>
                </ul> 
                <input type="hidden" name="listOrder" id="listOrder" value="<%=Model.ListOrder %>" />
                
                <% if (item != null)
                   {%>
                        <input type="hidden" name="listElementsCount" id="listElementsCount" value="<%= item.ListElements.Count == 0 ? 1 : item.ListElements.Count %>" /> 
                <% }
                   else
                   { %>
                        <input type="hidden" name="listElementsCount" id="listElementsCount" value="0" /> 
                <% } %>         
            </td>
            </tr>

            <%if (item != null && item.ListElements.Count > 0)
              {%>
                  <tr id="trDefaultValue">
                    <td class="tcolumna1">
                        <%=Html.Resource("Core, DefaultValue")%>
                    </td>
                    <td class="tcolumna2">
                         <%=Html.DropDownList(Model.Item.Type + "DefaultValue", new SelectList(item.ListElements, "Id", "Value.SingleString", Model.Item.DefaultValue), "Seleccione valor por defecto")%>
                         <%=Html.ValidationMessage(Model.Item.Type + "DefaultValue")%>
                    </td>
                </tr>
             <% }
              else
              { %>
            <tr id="trDefaultValue" style="display:none">
                <td class="tcolumna1">
                    <%=Html.Resource("Core, DefaultValue")%>
                </td>
                <td class="tcolumna2">
                     <%=Html.Hidden(Model.Item.Type + "DefaultValue", Model.Item.DefaultValue)%>
                </td>
            </tr>
            <% } %>
    </table>
</div>
