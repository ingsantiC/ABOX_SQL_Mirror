//Funciones generales para cualquier tipo de pagina de la aplicación.
$(document).ready(function () {
  let domain = window.location.toString().split(/[,.\/s]/).filter(e => e.includes("admin") || e.includes("intranet"));
  let collect = $("#ModuleTabs>li");

  //Admin
  let liCore = $("#liCore");
  let liDocument = $("#liDocument");
  let liArchive = $("#liArchive");
  let liWorkflow = $("#liWorkflow");
  let liReports = $("#liReports");
  let liWebmanager = $("#liWebmanager");
  let liHelpAdmin = $("#liHelp");
  

  //Intranet
    const intranetLi = $("#ModuleTabs > li");
    let liIntranetDocs = $("#liIntranetDocs");
    let liExtranetHome = $("#liExtranetHome");
    let lifondosabox = $('#lifondosabox');
    let liMenuArchivo = $('#liMenuArchivo');
    let lireports = $('#lireports');
    let liayuda_sspd = $('#liayuda-sspd');
  
  //Abre en una nueva ventana el link
  $('a[rel="external"]').click(function() {
    window.open($(this).attr("href"));
    return false;
  });

  console.info("domain", domain[0]);
  //Atajos
  $(document).on("keydown", function(e) {
    let key = e.which || e.keyCode;

    //Evaluar si se ha presionado ctrl o alt
    if (e.altKey) {
      e.preventDefault();
      if (domain[0].includes('admin')) {
        // alt + C - key code.
        if (key === 67) {
          e.preventDefault();
          e.stopImmediatePropagation();
          $("#ModuleTabs")
            .focus()
            .keypress(function(e) {
              if (e.target.href != null) {
                window.location.replace(e.target.href);
              }
            });

          liCore.addClass("e-mhover");
          }

        //alt + E - key code
        if (key === 69) {
          e.preventDefault();
          e.stopImmediatePropagation();
          Keyboard(liDocument)
        }

        //Alt + A - key code
        if (key === 65) {
            e.preventDefault();
            e.stopImmediatePropagation();
            Keyboard(liArchive);
          }

        //Alt + W - key code
        if (key === 87) {
            e.preventDefault();
            e.stopImmediatePropagation();
            Keyboard(liWorkflow)
          }

        //Alt + R - key code
        if (key === 82 ) {
            e.preventDefault();
            e.stopImmediatePropagation();
            Keyboard(liReports)
          }

        //Alt + M - key code
        if (key === 77) {
            e.preventDefault();
            e.stopImmediatePropagation();
            Keyboard(liWebmanager)
          }

        //Alt + H - key code
        if (key === 72) {
            e.preventDefault();
            e.stopImmediatePropagation();
            Keyboard(liHelpAdmin)
        }
      }

      if (domain[0].includes("intranet")) {
          //Alt + D - key code
          if (key === 68) {
              e.preventDefault();
              e.stopImmediatePropagation();
              //Element = liIntranetDocs ? liIntranetDocs : intranetLi[8];
              Keyboard(liIntranetDocs);
          }

          //Alt + E - key code
          if (key === 69) {
              e.preventDefault();
              e.stopImmediatePropagation();
              //Element = liExtranetHome ? liExtranetHome : intranetLi[9];
              Keyboard(liExtranetHome);
          }

          //Alt + V - key code
          if (key === 86) {
              e.preventDefault();
              e.stopImmediatePropagation();
              //Element = lifondosabox ? lifondosabox : intranetLi[11]
              Keyboard(lifondosabox);
          }

          //Alt + A - key code
          if (key === 65) {
              e.preventDefault();
              e.stopImmediatePropagation();
              //Element = liMenuArchivo ? liMenuArchivo : intranetLi[12];
              Keyboard(liMenuArchivo);
          }

          //Alt + R - key code
          if (key === 82) {
              e.preventDefault();
              e.stopImmediatePropagation();
              //Element = lireports ? lireports : intranetLi[13];
              Keyboard(lireports);
          }

          //Alt + H - key code
          if (key === 72) {
              e.preventDefault();
              e.stopImmediatePropagation();
              //Element = liayuda_sspd ? liayuda_sspd : intranetLi[14]
              Keyboard(liayuda_sspd);
          }
      }
    }

    //Limpia los elementos LI de la clase [e-mfocused]
    if (key === 40) {
      collect.each((i, e) => {
        if (e.classList.contains("e-mfocused")) {
          e.classList.remove("e-mfocused", "e-mhover");
        }
      });
    }
  });

    function Keyboard(e) {
        $("#ModuleTabs")
            .focus()
            .keypress(function (e) {
                if (e.target.href != null) {
                    window.location.replace(e.target.href);
                }
            });

        e.addClass("e-mhover");
        $("#ModuleTabs li:first-child").removeClass("e-mhover");
    }
});

