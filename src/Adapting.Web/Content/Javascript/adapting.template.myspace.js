(function ($) {
	$(document).ready(function() {
	    var tooltipSelector = $('a[rel=tooltip_miespacio]');
			//Select all anchor tag with rel set to tooltip
			tooltipSelector.mouseover(function(e) {
					//Grab the title attribute's value and assign it to a variable
					var tip = $(this).attr('title');        
					//Remove the title attribute's to avoid the native tooltip from the browser
					$(this).attr('title','');
					//Append the tooltip template and its value
					$(this).append('<div id="tooltip_miespacio_msg"><div class="tipHeader"></div><div class="tipBody">' + tip + '</div><div class="tipFooter"></div></div>');                
					//Show the tooltip with faceIn effect
					$('#tooltip_miespacio_msg').fadeIn('500');
					$('#tooltip_miespacio_msg').fadeTo('10', 0.9);
			}).mousemove(function(e) {

					//Keep changing the X and Y axis for the tooltip, thus, the tooltip move along with the mouse
			        //$('#tooltip_miespacio_msg').css('top', e.pageY + -50);
			        $('#tooltip_miespacio_msg').css('top', e.pageY - 10);
			        //$('#tooltip_miespacio_msg').css('left', e.pageX + -40);
			        $('#tooltip_miespacio_msg').css('left', e.pageX - 890);
					
			}).mouseout(function() {
					//Put back the title attribute's value
					$(this).attr('title',$('.tipBody').html());
					//Remove the appended tooltip template
					$(this).children('div#tooltip_miespacio_msg').remove();
			});
	});
}(jQuery));

$(document).ready(function () {
    
    $.ajax({

        type: "POST",
        url: AppConfig.baseUrl + "Core/Menus/ShowMySpace",
        contentType: "application/json; charset=utf-8",
        dataType: "json",

        success: function (response) {

            if (response) {
                $('#wrap_menu').show();
            } else {
                $('#wrap_menu').hide();
            }
        }
    });
});