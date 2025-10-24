

function zero(n) {
                return (n > 9 ? '' : '0') + n;
            }
function globaldate(global, stateDate) {

    var fecha1 = moment(stateDate, "DD-MM-YYYY HH:mm");
    var fecha2 = moment(global, "DD-MM-YYYY HH:mm");

		var i = 0;
            function move() {
                if (i == 0) {
                    i = 1;
                    var elem = document.getElementById("date");
                    var id = setInterval(frame, 1000);
                    function frame() {
                        var date = new Date();
                        var now = date.getFullYear() + "-" + zero(date.getMonth() + 1) + "-" + zero(date.getDate()) + " " + zero(date.getHours()) + ":" + zero(date.getMinutes()) + ":" + zero(date.getSeconds());
                        var actual = moment(now);
                        var diffactual = actual.diff(fecha1, 'seconds');
                        var diff = fecha2.diff(fecha1, 'seconds');
                        var valor = (diffactual * 100) / diff;
                        var width = valor;
                        var porcentaje = parseInt(width);
                        $("#date").css("color", "white");
                        if (width >= 100) {
                            document.getElementById("date").innerHTML = global;
                            $("#date").css("background-color", "red");
                            $("#date").css("color", "white");
                            const image = document.createElement('img');
                            var base = AppConfig.baseUrl;
                            image.src = base + 'Content/Images/alert.png'
                            document.querySelector('#date').appendChild(image);
                            clearInterval(id);
                            i = 0;
                        } else {
                            if (porcentaje < 0) {
                                document.getElementById("date").innerHTML = global;
                                $("#date").css("background-color", "red");
                                $("#date").css("color", "white");
                                const image = document.createElement('img');
                                var base = AppConfig.baseUrl;
                                image.src = base + 'Content/Images/alert.png'
                                document.querySelector('#date').appendChild(image);
                                clearInterval(id);
                            }
                            else {
                                 if (width > 100) {
                                    $("#date").css("background-color", "#FF0000");
                                    document.getElementById("myBar").innerHTML = global;
                                    $("#date").css("color", "white");
                                }
                            }
                        }
                    }
                }
            }
            move();
 

		var countDownDate = new Date(fecha2).getTime();

		var x = setInterval(function () {


		var now = new Date().getTime();


		var distance = countDownDate - now;


		var days = Math.floor(distance / (1000 * 60 * 60 * 24));
		var hours = Math.floor((distance % (1000 * 60 * 60 * 24)) / (1000 * 60 * 60));
		var minutes = Math.floor((distance % (1000 * 60 * 60)) / (1000 * 60));
		var seconds = Math.floor((distance % (1000 * 60)) / 1000);


		document.getElementById("date").innerHTML = days + "d " + hours + "h "
			+ minutes + "m " + seconds + "s ";

		if (distance < 0) {
			clearInterval(x);
            document.getElementById("date").innerHTML = global;
            $("#date").css("background-color", "red");
            $("#date").css("color", "white");
            const image = document.createElement('img');
            var base = AppConfig.baseUrl;
            image.src = base + 'Content/Images/alert.png'
            document.querySelector('#date').appendChild(image);
		}
		else {
            if (days==0) {
                $("#date").css("background-color", "#FFF064");
                $("#date").css("color", "black");
            }
		}
		
		}, 1000);
	
}