var oldXml;

function addcontent(htmlID, param) {
	var div=document.getElementById(htmlID);
	var jsElement=Xonomy.harvestElement(div);
	jsElement.addText(param);
	Xonomy.replace(htmlID, jsElement);
}
function deletecontent(htmlID, param) {
	var div=document.getElementById(htmlID);
	var jsElement=Xonomy.harvestElement(div);
	jsElement.children=[];
	Xonomy.replace(htmlID, jsElement);
}
function add_type(htmlID, param){
	var div=document.getElementById(htmlID);
	var jsElement=Xonomy.harvestElement(div);
	if(jsElement.hasChildElement('lastDefaultValue')){
		var newID = jsElement.getChildElements('lastDefaultValue')[0].htmlID;
		Xonomy.newElementBefore(newID,param);
	}else{
		Xonomy.newElementChild(htmlID, param);
	}
}


function start(xml) {
	//var xml="<list><item label='one'/><item label='two'/></list>";
	var editor=document.getElementById("editor");
	var listMetadata=["DatosRetDisp.CT", "DatosRetDisp.Elim", "DatosRetDisp.MT", "DatosRetDisp.PlazoRetAG", "DatosRetDisp.PlazoRetAC", "DatosRetDisp.porcent", "DatosRetDisp.Selec","DatosRetDisp.OF.productora"];
	var docSpec={
		onchange: function(){
			//console.log("I been changed now!")
			var xmlEdit = orderXML().replace(/<comment>/gi, "<!--").replace(/<\/comment>/gi, "-->");
			var headXml = "<?xml version='1.0' encoding='utf-8'?>";
			xmlEdit = headXml+xmlEdit;
			xmlEdit = xmlEdit.replace(/'/gi,'\"').replace(/&quot;/gi,'\"');
			document.getElementById("xmlContent").value = xmlEdit;
		},
		validate: function(obj){
			//console.log("I be validatin' now!")
		},
		elements: {
			"document": {
				collapsed: function(jsElement){return true;},
				canDropTo: ["trd"],
				menu: [{
					caption: "Añadir un <metadata>",
					action: Xonomy.newElementChild,
					actionParameter: "<metadata code='' type=''/>"
				}]
			},
			"casefolder": {
				collapsed: function(jsElement){return true;},
				canDropTo: ["trd"],
				menu: [{
					caption: "Añadir un <metadata>",
					action: Xonomy.newElementChild,
					actionParameter: "<metadata code='' type=''/>"
				}]
			},
			"folder": {
				collapsed: function(jsElement){return true;},
				canDropTo: ["trd","metadata"],				
				menu: [{
					caption: "Añadir un <metadata>",
					action: Xonomy.newElementChild,
					actionParameter: "<metadata code='' type=''/>",
					hideIf: function(jsElement){
					return jsElement.parent().name!='trd';
					}
				},
				{
					caption: "Eliminar este <folder>",
					action: Xonomy.deleteElement,
					hideIf: function(jsElement){
					return jsElement.parent().name=='trd';
					}
				},
				{
					caption: "Añadir @code=\"something\"",
					action: Xonomy.newAttribute,
					actionParameter: {name: "code", value: "something"},
					hideIf: function(jsElement){
						return jsElement.parent().name=='trd'||(jsElement.parent().name!='trd'&&jsElement.hasAttribute("code"));
					}
				},
				{
					caption: "Añadir contenido a <folder>",
					action: addcontent,
					actionParameter: "something",
					hideIf: function(jsElement){
						return jsElement.parent().name=='trd'||(jsElement.parent().name!='trd'&&jsElement.getText());
					}
				},
				{
					caption: "Eliminar contenido de <folder>",
					action: deletecontent,
					//actionParameter: "",
					hideIf: function(jsElement){
						return jsElement.parent().name=='trd'||(jsElement.parent().name!='trd'&&!jsElement.getText());;
					}
				}],
			attributes: {
				"code": {
					asker: Xonomy.askString,
						/*menu: [{
							caption: "Delete this @code",
							action: Xonomy.deleteAttribute
						}]*/
				}
			}
			},
			"metadata": {
			collapsed: function(jsElement){return true;},
			backgroundColour: function(jsElement){
				if(listMetadata.indexOf(jsElement.getAttributeValue('code'))>-1){
					return "#d6d6ff";
				}
			},
			menu: [
			{
				caption: "Añadir @code=\"something\"",
				action: Xonomy.newAttribute,
				actionParameter: {name: "code", value: "something"},
				hideIf: function(jsElement){
					return jsElement.hasAttribute("code");
				}
			}, {
				caption: "Añadir @type=\"something\"",
				action: Xonomy.newAttribute,
				actionParameter: {name: "type", value: "something"},
				hideIf: function(jsElement){
					return jsElement.hasAttribute("type");
				}
			}, {
				caption: "Eliminar este <metadata>",
				action: Xonomy.deleteElement
			}, {
				caption: "Nuevo <metadata> antes de",
				action: Xonomy.newElementBefore,
				actionParameter: "<metadata code='' type=''/>"
			}, {
				caption: "Nuevo <metadata> despues de",
				action: Xonomy.newElementAfter,
				actionParameter: "<metadata code='' type=''/>"
			}, {
				caption: "Añadir un <type>",
				action: add_type,
				actionParameter: "<type code=''/>"
			}, {
				caption: "Añadir un <folder>",
				action: add_type,
				actionParameter: "<folder code=''/>"
			}, {
				caption: "Añadir un <lastDefaultValue>",
				action: Xonomy.newElementChild,
				actionParameter: "<lastDefaultValue/>",
				hideIf: function(jsElement){
					return jsElement.getChildElements('lastDefaultValue').length>0;
				}
			}],
			canDropTo: ["document","casefolder","folder"],
			attributes: {
				"code": {
					asker: Xonomy.askString,
						/*menu: [{
							caption: "Delete this @code",
							action: Xonomy.deleteAttribute
						}]*/
				},
				"type": {
					asker: Xonomy.askString,
						/*menu: [{
							caption: "Delete this @code",
							action: Xonomy.deleteAttribute
						}]*/
				}
			}
		},
		"type": {
			collapsed: function(jsElement){return true;},
			canDropTo: ["metadata"],
			menu: [
			{
				caption: "Eliminar este <type>",
				action: Xonomy.deleteElement
			},
			{
				caption: "Añadir @code=\"something\"",
				action: Xonomy.newAttribute,
				actionParameter: {name: "code", value: "something"},
				hideIf: function(jsElement){
					return jsElement.hasAttribute("code");
				}
			},
			{
				caption: "Añadir contenido a <type>",
				action: addcontent,
				actionParameter: "something",
				hideIf: function(jsElement){
					return jsElement.getText();
				}
			},
			{
				caption: "Eliminar contenido de <type>",
				action: deletecontent,
				//actionParameter: "",
				hideIf: function(jsElement){
					return !jsElement.getText();
				}
			}],
			attributes: {
				"code": {
					asker: Xonomy.askString,
						/*menu: [{
							caption: "Delete this @code",
							action: Xonomy.deleteAttribute
						}]*/
				}
			}
		},
		"lastDefaultValue": {
			collapsed: function(jsElement){return true;},
			canDropTo: ["metadata"],
			menu: [
			{
				caption: "Eliminar este <lastDefaultValue>",
				action: Xonomy.deleteElement
			},
			{
				caption: "Añadir contenido a <lastDefaultValue>",
				action: addcontent,
				actionParameter: "something",
				hideIf: function(jsElement){
					return jsElement.getText();
				}
			},
			{
				caption: "Eliminar contenido de <lastDefaultValue>",
				action: deletecontent,
				//actionParameter: "",
				hideIf: function(jsElement){
					return !jsElement.getText();
				}
			}],
			
		},
		"comment": {
			collapsed: function(jsElement){return true;},
			isInvisible: function(jsElement){return true;}
		}
	}
};
Xonomy.lang = 'es';
Xonomy.keyNav = true;
Xonomy.render(xml, editor, docSpec);
divSearch();
styles();
document.getElementById("cancelarEditor").style.display = "inline-block";

window.addEventListener("keypress", function(event){
    if (event.keyCode == 13){
        event.preventDefault();
    }
}, false);
};

function editOnline(){
	//$('#editor').children().remove();
	var outXml = '';
/*	$.ajax({
	    url : '/TRD/TRD/outXML',
	    //data : { id : 123 },
	    type : 'GET',
	    async: false,
	    //dataType : 'json',
	    success : function(data) {
	    	//debugger;
	    	data = data.split(/\r\n/);
	    	$.each(data,function(i,e){
	    		data[i] = e.trim();
	    	})
	    	outXml = data.join("");
	    },
	    error : function(xhr, status) {
	    	alert('No se pudo cargar el archivo XML');
	    }
	});*/

	outXml = document.getElementById("xmlContent").value;
	outXml = outXml.split(/\n/);
	$.each(outXml,function(i,e){
		outXml[i] = e.trim();
	})
	outXml = outXml.join("");
	outXml = outXml.replace(/<!--/gi, "<comment>").replace(/-->/gi, "</comment>");
	if(!oldXml){oldXml = outXml};
	outXml = oldXml ? oldXml : outXml;
	if(outXml){start(outXml)};
}

function cancelarEditor(){
	document.getElementById("editor").style.display = "none";
	document.getElementById("cancelarEditor").style.display = "none";
}

function orderXML() {
	var rootElement=$(".xonomy .element").first().toArray()[0];
	var js=Xonomy.harvestElement(rootElement);
	return htmlToXml(js);	
};

function htmlToXml(js){
	if(js.type=="text") {
		return Xonomy.xmlEscape(js.value);
	} else if(js.type=="attribute") {
		return js.name+"='"+Xonomy.xmlEscape(js.value)+"'";
	} else if(js.type=="element") {
		var xml="\n"+"\t".repeat(levelNode(js.htmlID))+"<"+js.name;
		for(var i=0; i<js.attributes.length; i++) {
			var att=js.attributes[i];
			xml+=" "+att.name+"='"+Xonomy.xmlEscape(att.value)+"'";
		}
		if(js.children.length>0) {
			xml+=">";
			for(var i=0; i<js.children.length; i++) {
				var child=js.children[i];
				if(child.type=="text") xml+=Xonomy.xmlEscape(child.value); //text node
				else if(child.type=="element") xml+=htmlToXml(child); //element node
			}
			xml+= (xml.charAt(xml.length-1).indexOf('>')>-1)?"\n"+"\t".repeat(levelNode(js.htmlID)):"";
			xml+= "</"+js.name+">";
		} else {
			xml+="/>";
		}
		return xml;
	}
}

function levelNode(id){
	var parent = $('#'+id).parent().parent()[0];
	var parentName = parent.dataset.name;
	var level = 0;
	while(parentName){
		level++;
		parent = $('#'+parent.id).parent().parent()[0];
		parentName = parent.dataset.name;
	}
	return level;
}

function searchInText (code) {
	var codes = Object.values(Xonomy.harvestCache).filter((i)=>i.name=='code');
	var filter = codes.filter((i)=>i.value.indexOf(code)>-1);
	return filter;
}

function divSearch(){
	var div = $('<div class="search"><input id="text" type="text"><input id="search" value="Buscar" type="button"><input id="next" value="Siguiente" type="button"></div>');
	$('#editor').prepend(div);
	$('.search #search').off();$('.search #next').off();
	$('.search #search').click(function(){
		var code = $('.search #text').val();
		var result = searchInText(code);
		if(result.length==0){alert('No se encontró el elemento.');return false};
		var contResult = 0;
		openAndFocus(result[contResult]);
		$('.search #next').off();
		$('.search #next').click(function(){
			contResult++;
			if(contResult >= result.length-1){alert('Ha completado la búsqueda.');contResult=0;return false};
			var ele = result[contResult];
			openAndFocus(ele);			
		});
	})
	$('#editor .search').css({
		'position': 'absolute',
		'right': '30px',
		'z-index': 1,
		'margin-top': '10px'
	});
	
}

function openAndFocus(element){
	$('.element').not('[data-name="trd"]').addClass('collapsed');
	var idParent = element.internalParent.internalParent.htmlID;
	var idTag = element.internalParent.htmlID;
	var idScroll = idTag;
	var parentIsMetadata = element.internalParent.internalParent.name == 'metadata';
	if(parentIsMetadata){
		var _idParent = element.internalParent.internalParent.internalParent.htmlID;
		$('#'+_idParent).removeClass('collapsed');
		idScroll = idParent;
	};
	$('#'+idParent).removeClass('collapsed');
	//$('#'+idParent).show();
	//Xonomy.setFocus(idTag,'rollouter');
	setTimeout(function(){
		$('#'+idTag).addClass('current');
		$('#editor').scrollTop($('#'+idScroll).position().top);
	},10);
	
}

function styles(){
	$('.element').css({'font-size': '12px','margin':'0px'});
	$('.childrenCollapsed').css({'font-size': '12px'});
	$('.search').css({'font-size': '12px'});
}