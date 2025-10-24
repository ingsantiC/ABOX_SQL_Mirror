<%@ Page Language="C#" AutoEventWireup="true" Inherits="System.Web.Mvc.ViewPage<Adapting.Core.Portal.Menu>" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers"%>
<%@ Import Namespace="Adapting.Network.Web.Controllers"%>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
   <ul>
     <%
         // TODO :: entradas de menú limitadas de momento a 3 niveles
        foreach (var entry in Model.RootEntry.ChildEntries)
        { 
            %>
            <li><%=Html.MenuEntryLink(entry) %>
                <ul style="display:none;">
                <%
                    foreach (var subEntry in entry.ChildEntries)
                    {
                    %>
                    <li><%=Html.MenuEntryLink(subEntry)%>
                        <% if (subEntry.ChildEntries.Count > 0) { %>
                        <ul style="display:none;"><%
                            foreach (var subEntry2 in subEntry.ChildEntries)
                            {
                            %>
                            <li><%=Html.MenuEntryLink(subEntry2)%></li>
                            <%
                            }
                            %>
                        </ul>
                        <% } %>
                    </li>
                    <%                    
                    }
                    %>
                </ul>
            </li>
            <%
        } 
        %>
   </ul>
