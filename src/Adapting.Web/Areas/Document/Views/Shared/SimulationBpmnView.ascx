<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl" %>
<!DOCTYPE html>
<html lang="en">
<head>
    <meta charset="utf-8">

    <link rel="stylesheet" href="<%= Url.Content("~/Content/Css/normalize.css") %>" />
    <link rel="stylesheet" href="<%= Url.Content("~/Content/Css/diagram-js.css") %>" />
    <link rel="stylesheet" href="<%= Url.Content("~/Content/Css/bpmn-embedded.css") %>" />
    <link rel="stylesheet" href="<%= Url.Content("~/Content/Css/bpmn-js-token-simulation.css") %>" />
    <script>
        var urlBpmn = "<%= Url.Content("~/Data/Config/Simulation/Resources/adapting.txt") %>";
        var urlJson = "<%= Url.Content("~/Data/Config/Simulation/Resources/travel.json") %>";

        var fileJson = null;

		// Evita error de transformar el elemento en endEvent
		var oldType = null;
		var lastElement = null;

		// Logs, Task and count(task)
		var countPath = 0;
		var arrLogs = [];
		var arrTasks = [];

		// CallActivity
		var currentCallActivity = [];

		// Toggle
		var countParticipant = 0;

		// ResetSimulation
		var elementRestSimulation = [];
		var elementsequenceFlow = [];
    </script>

    <title>Viewer</title>

    <style>
        #modeler-link {
            position: absolute;
            top: 20px;
            right: 20px;
            color: #000;
            display: block;
            padding: 6px;
            font-size: 16px;
            border-radius: 2px;
            box-shadow: 0 1px 2px rgba(0,0,0,0.3);
            background-color: #FAFAFA;
            text-decoration: none;
        }

            #modeler-link:hover {
                color: #FFF;
                background-color: #52B415;
            }
    </style>
</head>
<body>
    <div id="open-modal" class="modal-window">
        <div>
          <a title="Close" id="modal-close" style="cursor:pointer;" class="modal-close">Close</a>
          <h1 id="log-title">Log</h1>
          <div id="log-notifications">
          </div>
        </div>
    </div>
    <div id="canvas"></div>
    <!--<script src="./Javascript/viewer.bundle.js"></script>-->
    <%= Html.AddScript(Url.Content("~/Content/Javascript/viewer.bundle.js"))%>
</body>
</html>
