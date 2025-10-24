// Añade un tooltip con el nombre del workflow junto al título del cuadro de acciones relacionadas que contiene las transiciones del workflow
$(document).ready(function () {

    var workflowGroupTag = $("#workflowGroupTag").val();

    if ($("#workflowTooltipText").val() != "" && workflowGroupTag != null && workflowGroupTag != "") {

        //$("#Cacciones-workflow").append(' <%= Html.Image("~/Content/Images/help.png") %>');

        $("#Caccionesname-" + workflowGroupTag.toLowerCase()).tooltip(
            { 
                track: true, delay: 0,
                showURL: false, opacity: 1,
                fixPNG: true, showBody: ' - ',
                extraClass: 'pretty fancy',
                top: -15,
                left: 5,
                bodyHandler: function () { return $("#workflowTooltipText").val(); }
            });
    }
});