var BASE64_MARKER = ';base64,';
var currentPage = 0;
var getCoords = null;
var offsetCanvas = 0;
var offtopCanvas = 0;
var pageHeight = 0;
var pageWidth = 0;

function convertDataBase64ToBinary(dataBase64) {
    var base64Index = dataBase64.indexOf(BASE64_MARKER) + BASE64_MARKER.length;
    var base64 = dataBase64.substring(base64Index);
    var raw = window.atob(base64);
    var rawLength = raw.length;
    var array = new Uint8Array(new ArrayBuffer(rawLength));

    for (var i = 0; i < rawLength; i++) {
        array[i] = raw.charCodeAt(i);
    }
    return array;
}

function toArray(obj) {
    var array = [];
    // iterate backwards ensuring that length is an UInt32
    for (var i = obj.length >>> 0; i--;) {
        array[i] = obj[i];
    }
    return array;
}


function loadPDFJS() {
    var canvasContainer = document.getElementById('documentRender');

    var pdfjsLib = window['pdfjs-dist/build/pdf'];

    // The workerSrc property shall be specified.
    pdfjsLib.GlobalWorkerOptions.workerSrc = urlPdfWork;

    var pdfDoc = null,
        pageNum = 1,
        pageRendering = false,
        pageNumPending = null,
        scale = 1,
        canvas = document.createElement('canvas'),
        ctx = canvas.getContext('2d');

    /**
     * Get page info from document, resize canvas accordingly, and render page.
     * @param {any} num
     */
    function renderPage(num) {
        pageRendering = true;

        // Using promise to fetch the page
        pdfDoc.getPage(num).then(function (page) {

            var viewport = page.getViewport({ scale: scale });
            canvas.height = viewport.height;
            canvas.width = viewport.width;

            canvasContainer.append(canvas);

            // Render PDF page into canvas context
            var renderContext = {
                canvasContext: ctx,
                viewport: viewport
            };

            var renderTask = page.render(renderContext);

            renderTask.promise.then(function () {
                pageRendering = false;
                if (pageNumPending !== null) {
                    // New page rendering is pending
                    renderPage(pageNumPending);
                    pageNumPending = null;
                }
            }).then(function () {
                return page.getTextContent();
            }).then(function (textContent) {
                var textLayer = document.getElementById('text-layer');

                textLayer.style.left = canvas.offsetLeft + 'px';
                textLayer.style.top = canvas.offsetTop + 'px';
                textLayer.style.height = canvas.offsetHeight + 'px';
                textLayer.style.width = canvas.offsetWidth + 'px';
                // Se guarda el offset del canvas para que la posicion
                // de la firma sea mas exacto
                offsetCanvas = canvas.offsetLeft;
                offtopCanvas = canvas.offsetTop;
                pdfjsLib.renderTextLayer({
                    textContent: textContent,
                    container: textLayer,
                    viewport: viewport,
                    textDivs: []
                });
            });

            getCoords = function () {
                var pageRect = canvas.getClientRects()[0];
                // pagina actual del pdf
                currentPage = page._pageIndex + 1;
                // width - height del pdf
                pageHeight = pageRect.height;
                pageWidth = pageRect.width;
            }
        });

        // Update page counters
        document.getElementById('pageNumber').textContent = num;
    }

    /**
     * If another page rendering in progress, waits until the rendering is
     * finised. Otherwise, executes rendering inmediately.
     * @param {any} num
     */
    function queueRenderPage(num) {
        if (pageRendering) {
            pageNumPending = num;
        }
        else {
            renderPage(num);
        }
    }

    /**
     * Displays previous page.
     */
    function onPrevPage() {
        $('#digitalSignature').remove();
        if (pageNum <= 1) {
            return;
        }
        pageNum--;
        queueRenderPage(pageNum);
    }
    document.getElementById('previous').addEventListener('click', onPrevPage);

    /**
     * Displays next page.
     */
    function onNextPage() {       
        $('#digitalSignature').remove();
        if (pageNum >= pdfDoc.numPages) {
            return;
        }
        pageNum++;
        queueRenderPage(pageNum);
    
    }
    document.getElementById('next').addEventListener('click', onNextPage);

    function onInitPage() {
        $('#digitalSignature').remove();        
        queueRenderPage(1);
		pageNum = "1";
    }
    document.getElementById('initial').addEventListener('click', onInitPage);
    function onLastPage() {
        $('#digitalSignature').remove();     
        queueRenderPage(pdfDoc.numPages);
		pageNum = pdfDoc.numPages;
		

    }
    document.getElementById('last').addEventListener('click', onLastPage);
    pdfjsLib.getDocument(convertDataBase64ToBinary(pdfData)).promise.then(function (pdfDoc_) {
        pdfDoc = pdfDoc_;
        document.getElementById('page_count').textContent = pdfDoc.numPages;

        // Initial/first page rendering
        renderPage(pageNum);
    });
}

$('#sign').click(function (e) {
    e.preventDefault();

    if ($("#digitalSignature").length < 1) {
        $('#documentRender').prepend("<img src=\"" + base64Img + "\" class=\"img-fluid signature-item digital-signature\" id=\"digitalSignature\"  style = \"transform: translate(20px, 20px);\" >");
        //interact('.digital-signature img')
        interact('.digital-signature')
            .resizable({
                // resize from all edges and corners
                edges: { left: true, right: true, bottom: true, top: true },

                listeners: {
                    move(event) {
                        var target = event.target
                        var x = (parseFloat(target.getAttribute('data-x')) || 0)
                        var y = (parseFloat(target.getAttribute('data-y')) || 0)

                        // update the element's style
                        target.style.width = event.rect.width + 'px'
                        target.style.height = event.rect.height + 'px'

                        // translate when resizing from top or left edges
                        x += event.deltaRect.left
                        y += event.deltaRect.top

                        target.style.transform = 'translate(' + x + 'px,' + y + 'px)'
                        console.log("x " + x +" Y" + y)
                        target.setAttribute('data-x', x)
                        target.setAttribute('data-y', y)
                       // target.textContent = Math.round(event.rect.width) + '\u00D7' + Math.round(event.rect.height)
                    }
                },
                modifiers: [
                    // keep the edges inside the parent
                    interact.modifiers.restrictEdges({
                        outer: 'parent'
                    }),

                    // minimum size
                    interact.modifiers.restrictSize({
                     //   min: { width: 100, height: 50 }
                    })
                ],

                inertia: true
            })           
            .draggable({
                // enable inertial throwing
                inertia: true,
                // keep the element within the area of it's parent
                modifiers: [
                    interact.modifiers.restrictRect({
                        restriction: 'parent',
                        endOnly: true
                    })
                ],
                // enable autoScroll
                autoScroll: true,

                listeners: {
                    // call this function on every dragmove event
                    move: dragMoveListener,

                    // call this function on every dragend event
                    end(event) {
                       
                    }
                }
            })

        //interact('.digital-signature')
        //    .draggable({
        //        inertia: true,
        //        restrict: {
        //            restriction: "parent",
        //            endOnly: true,
        //            elementRect: { top: 0, left: 0, bottom: 1, right: 1 }
        //        },
        //        autoScroll: true,
        //        onmove: function (event) {
        //            var target = event.target,
        //                x = (parseFloat(target.getAttribute('data-x')) || 0) + event.dx,
        //                y = (parseFloat(target.getAttribute('data-y')) || 0) + event.dy;

        //            target.style.webkitTransform = target.style.transform = 'translate(' + x + 'px, ' + y + 'px)';
        //            console.log("x " + x + "Y " + y);
        //            target.setAttribute('data-x', x);
        //            target.setAttribute('data-y', y);
        //        },
        //        onend: function (event) {
        //            var target = event.target;
        //            //target.classList.add('digital-signature--remove')
        //        }
        //    });
        //interact('.digital-signature img')
        //    .resizable({
        //        preserveAspectRatio: false,
        //        edges: { left: true, right: true, bottom: true, top: true }
        //    })
        //    .on('resizemove', function (event) {
        //        var target = event.target,
        //            x = (parseFloat(target.getAttribute('data-x')) || 0) + event.dx,
        //            y = (parseFloat(target.getAttribute('data-y')) || 0) + event.dy;

        //        // update the element's style
        //        target.style.width = event.rect.width + 'px';
        //        target.style.height = event.rect.height + 'px';

        //        target.style.webkitTransform = target.style.transform = 'translate(' + x + 'px, ' + y + 'px)';
        //        console.log("XResize " + x + " YResize " + y);
        //        target.setAttribute('data-x', x);
        //        target.setAttribute('data-y', y);
        //        //target.textContent = event.rect.width + '×' + event.rect.height;
        //        console.log("TAMAÑO: "+event.rect.width + '×' + event.rect.height)
        //    });

        ////interact('.digital-signature')
        ////    .draggable({
        ////        onmove: window.dragMoveListener
        ////    })
            

        function dragMoveListener(event) {
            var target = event.target
            // keep the dragged position in the data-x/data-y attributes
            var x = (parseFloat(target.getAttribute('data-x')) || 0) + event.dx
            var y = (parseFloat(target.getAttribute('data-y')) || 0) + event.dy

            // translate the element
            target.style.transform = 'translate(' + x + 'px, ' + y + 'px)'
            console.log("x " + x + " Y" + y)
            // update the posiion attributes
            target.setAttribute('data-x', x)
            target.setAttribute('data-y', y)
        }

        // this function is used later in the resizing and gesture demos
        window.dragMoveListener = dragMoveListener
           
    }
});

function signPdf() {
    getCoords();

    var img = $('#digitalSignature');

    var imgPos = $('#digitalSignature').position()
    var posX = 0;
    var posY = 0;
   
    if ($("#sign").val().toLowerCase().includes("mecánica")) {
        //mecanica
        posX = Math.floor((Math.abs(imgPos.left - offsetCanvas)));//.toString().replace('.', ',');// - positionX;
        posY = Math.floor((Math.abs((imgPos.top - pageHeight)) - img.outerHeight()));//.toString().replace('.', ',');// + positionX;
    } else
    {
        //digital
        posX  = imgPos.left - offsetCanvas;//.toString().replace('.', ',');// - positionX;
        posY = imgPos.top - offtopCanvas;
    }



    // var posY = Math.floor((Math.abs((imgPos.top - pageHeight)) - img.outerHeight()));//.toString().replace('.', ',');// + positionX;
    console.log("posX", posX)
    console.log("posY", posY)
    var imgWidth = img.width();//.toString().replace('.', ',');
    var imgHeight = img.height();//.toString().replace('.', ',');

    var obj = [{ PosX: posX, PosY: posY, Width: imgWidth, Height: imgHeight, CurrentPage: currentPage }];

    let idDocument = $('#idDocument').val();
    let idField = $('#idField').val();
    let pswrd = $(".passwordsign").val();
   

    var dataJson = JSON.stringify({ 'positions': obj, 'idDocument': idDocument, 'idField': idField, "pswrd": pswrd });

    $.ajax({
        type: "POST",
        url: urlSign,
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        data: dataJson,
    })
    .done(function (response) {
        things = [];
        $('#digitalSignature').remove();
        setTimeout(function(){window.location.reload();},100);
    });
}

$(document).ready(function () {

    if (base64Img === "") {
        alert("Firma no configurada.");
        $("#wrapper-pdf").hide();
        return;
    }
    if (pdfData === "") {
        alert("No tiene anexo principal o el documento no es un pdf");
        $("#wrapper-pdf").hide();
        return;
    }

    loadPDFJS();
});