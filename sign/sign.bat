rem Firma el ejecutable con el nombre de adapting. Ha de llamarse en el mismo sitio donde esté el ejecutable
rem Parámetro 1: contraseña de adapting (misma que jupiter)
rem Parámetro 2: ruta donde esta el ejecutable

signtool sign /f ".\comodo.p12" /p %1 /t "http://timestamp.comodoca.com/authenticode" ".\%2"