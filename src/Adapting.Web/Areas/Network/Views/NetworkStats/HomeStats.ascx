<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<Adapting.Network.Models.Membership.NetworkStatsViewModel>" %>

<div id="Cestadisticas">
<table class="grid">
    <caption><%= Html.S("Statistics") %></caption>
    <tbody>
        <tr class="gridrow_alternate">
            <td>
                <div id="tabContent0" class="tab-content listadoentabs">    
                    <table class="grid">
	                    <thead>
	                        <tr>
	                            <td scope="col"></td>
	                            <th scope="col"><%= Html.Resource("Core, LastDays", 7) %></th>
	                            <th scope="col"><%= Html.Resource("Core, LastDays", 30) %></th>
	                            <th scope="col"><%= Html.Resource("Core, Total") %></th>
	                        </tr>
	                    </thead>
	                    <tbody>
	                        <tr class="gridrow">
	                            <th scope="row"><%= Html.Resource("Core, Users") %></th>
	                            <td><%= Model.Last7DaysUsers %></td>
	                            <td><%= Model.Last30DaysUsers %></td>
	                            <td><%= Model.TotalUsers %></td>
	                        </tr>
	                        <tr class="gridrow_alternate">
	                            <th scope="row"><%= Html.Resource("Core, Roles") %></th>
	                            <td><%= Model.Last7DaysRoles %></td>
	                            <td><%= Model.Last30DaysRoles %></td>
	                            <td><%= Model.TotalRoles %></td>
	                        </tr>	
	                        <tr class="gridrow">
	                            <th scope="row"><%= Html.Resource("Core, Organizations") %></th>
	                            <td><%= Model.Last7DaysOrganizations %></td>
	                            <td><%= Model.Last7DaysOrganizations %></td>
	                            <td><%= Model.TotalOrganizations %></td>
	                        </tr>   	
	                    </tbody>		
                    </table>
                </div>
                <div id="tabContent1" class="tab-content listadoentabs" style="display:none">
                    <%= Html.Image(Url.Action("AccessStatsChart", "AccessLog"), Html.S("AccessStats")) %>
                </div>
                <div class="tabs">
                    <ul>
                        <li id="li2">
                            <a href="#tabContent0" id="atabContent0" class="selected" onclick="ShowTab('tabContent0');return false;"><%= Html.S("BasicData") %></a>
                        </li>
                        <li id="li3">
                            <a href="#tabContent1" id="atabContent1"  onclick="ShowTab('tabContent1');return false;"><%= Html.S("AccessLog") %></a>
                        </li>
                    </ul>
                </div>
            </td>	            	
        </tr>        
    </tbody>
</table>
</div>
