var adapting = adapting || {};
(function (adapting) {
    adapting.namespace = function (ns_string) {
        var parts = ns_string.split('.'),
            parent = adapting,
            i;
        // strip redundant leading global
        if (parts[0] === "adapting") {
            parts = parts.slice(1);
        }
        for (i = 0; i < parts.length; i += 1) {
            // create a property if it doesn't exist
            if (typeof parent[parts[i]] === "undefined") {
                parent[parts[i]] = {};
            }
            parent = parent[parts[i]];
        }
        return parent;
    };

    adapting.namespace("adapting.common");
})(adapting);

(function($,adapting){
    adapting.common.events=adapting.common.events || {
        subscribeEvent: function(eventName,event){
            var property=this[eventName];
            if(property){
                if($.isArray(property)){
                    property.push(event);
                }
            }else{
                this[eventName]=new Array();
                this[eventName].push(event);
            }
        },
        performEvent:function(eventName,e){
            var property=this[eventName];
            if($.isArray(property)){
                $.each(property,function(index,value){
                    if($.isFunction(value)){
                        value(e);                       
                    }                    
                });
            }
        }
    };
}(jQuery,adapting));