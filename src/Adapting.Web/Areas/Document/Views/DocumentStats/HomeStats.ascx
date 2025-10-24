<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<Adapting.Document.Models.DocumentStatsViewModel>" %>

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
	                            <th scope="row"><%= Html.Resource("Document, Documents") %></th>
	                            <td><%= Model.Last7DaysDocuments %></td>
	                            <td><%= Model.Last30DaysDocuments %></td>
	                            <td><%= Model.TotalDocuments %></td>
	                        </tr>
	                        <tr class="gridrow_alternate">
	                            <th scope="row"><%= Html.Resource("Document, CaseFolders") %></th>
	                            <td><%= Model.Last7DaysCaseFolders %></td>
	                            <td><%= Model.Last30DaysCaseFolders %></td>
	                            <td><%= Model.TotalCaseFolders %></td>
	                        </tr>	
	                        <tr class="gridrow">
	                            <th scope="row"><%= Html.Resource("Document, DocumentTypes") %></th>
	                            <td><%= Model.Last7DaysDocumentTypes %></td>
	                            <td><%= Model.Last30DaysDocumentTypes %></td>
	                            <td><%= Model.TotalDocumentTypes %></td>
	                        </tr> 
	                    </tbody>
                        <tfoot>
                            <tr>
                                <th><%= Html.Resource("Core, Total") %></th>
                                <td><%= Model.Last7DaysDocuments + Model.Last7DaysCaseFolders + Model.Last7DaysDocumentTypes %></td>
                                <td><%= Model.Last30DaysDocuments + Model.Last30DaysCaseFolders + Model.Last30DaysDocumentTypes %></td>
                                <td><%= Model.TotalDocuments + Model.TotalCaseFolders + Model.TotalDocumentTypes %></td>
                            </tr>
                        </tfoot>		
                    </table>
                </div>
                <div id="tabContent1" class="tab-content listadoentabs" style="display:none">               
                    <%= Html.Image(Url.Action("HardDiskSpace", "DocumentStats", new { area = "Document" }), Html.S("DiskSpace"))%>
                </div>
                <div class="tabs">
                    <ul>
                        <li id="li2">
                            <a href="#tabContent0" id="atabContent0" class="selected" onclick="$('#tabContent1').toggle();$('#tabContent0').toggle();$('#atabContent0').addClass('selected');$('#atabContent1').removeClass('selected');return false;"><%= Html.S("BasicData") %></a>
                        </li>
                        <li id="li3">
                            <a href="#tabContent1" id="atabContent1"  onclick="$('#tabContent1').toggle();$('#tabContent0').toggle();$('#atabContent1').addClass('selected');$('#atabContent0').removeClass('selected');return false;"><%= Html.S("Storage") %></a>
                        </li>
                    </ul>
                </div>
            </td>	            	
        </tr>        
    </tbody>
</table>
</div>