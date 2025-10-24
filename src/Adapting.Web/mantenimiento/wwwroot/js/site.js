// Please see documentation at https://docs.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.


    function obtenerHoraActual() {
        var ahora = new Date();
        var hora = ahora.getHours();
        var minutos = ahora.getMinutes();
        var segundos = ahora.getSeconds();
        // Formatear la hora y los minutos con ceros a la izquierda si son menores que 10
        hora = hora < 10 ? "0" + hora : hora;
        minutos = minutos < 10 ? "0" + minutos : minutos;
        segundos = segundos < 10 ? "0" + segundos : segundos;
        return hora + ":" + minutos + ":" + segundos;
        }

    function calcularCuentaRegresiva() {
            var horaInicial = document.getElementById("horaInicial").value;
    var horaFinal = document.getElementById("horaFinal").value;

    var horaInicialSplit = horaInicial.split(":");
    var horaFinalSplit = horaFinal.split(":");

    var horaInicialObj = new Date();
    horaInicialObj.setHours(parseInt(horaInicialSplit[0]), parseInt(horaInicialSplit[1]), 0);

    var horaFinalObj = new Date();
    horaFinalObj.setHours(parseInt(horaFinalSplit[0]), parseInt(horaFinalSplit[1]), 0);

    var diferencia = horaFinalObj.getTime() - horaInicialObj.getTime();

    if (diferencia < 0) {
        // Si la hora final es antes de la hora inicial, se suma un día (en milisegundos)
        diferencia += 24 * 60 * 60 * 1000;
            }

    var horasRestantes = Math.floor(diferencia / (1000 * 60 * 60));
    var minutosRestantes = Math.floor((diferencia % (1000 * 60 * 60)) / (1000 * 60));


    document.getElementById("cuentaRegresiva").innerText = "Tiempo restante: " + horasRestantes + " horas y " + minutosRestantes + " minutos.";
        }

    function actualizarHoraInicial() {
        document.getElementById("horaInicial").value = obtenerHoraActual(); // Actualizar la hora inicial con la hora actual
}
    function iniciarActualizacionAutomatica() {
        actualizarHoraInicial(); // Actualizar la hora inicial al cargar la página
        calcularCuentaRegresiva(); // Calcular la cuenta regresiva al cargar la página
        setInterval(actualizarHoraInicial, 600); // Actualizar la hora inicial cada minuto (60000 milisegundos)
        setInterval(calcularCuentaRegresiva, 600); // Calcular la cuenta regresiva cada minuto (60000 milisegundos)
        }
