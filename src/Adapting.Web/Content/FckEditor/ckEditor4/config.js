/**
 * @license Copyright (c) 2003-2019, CKSource - Frederico Knabben. All rights reserved.
 * For licensing, see https://ckeditor.com/legal/ckeditor-oss-license
 */

CKEDITOR.editorConfig = function( config ) {
	// Define changes to default configuration here. For example:
	// config.language = 'fr';
	// config.uiColor = '#AADC6E';
	// config.toolbar = [[ 'Source', '-', 'Bold', 'Italic' ]	];
	config.extraPlugins = 'pastebase64,base64image';
	config.entities = false;
	config.entities_latin = false;
	config.entities_greek = false;
	config.basicEntities = false;
};
