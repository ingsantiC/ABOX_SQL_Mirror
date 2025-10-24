(function ($) {
    var popups = adapting.namespace("adapting.network.popups");
    popups.permissions = popups.permissions || {
        getRoleImage: function (key) {
            var imageName;
            switch (key) {
                case 'hRoles':
                    imageName = "roles_16x16.png";
                    break;
                case 'hOrganizations':
                    imageName = "organizations_16x16.png";
                    break;
                default:
                    imageName = "user.png";
            }

            return "<img src='" + AppConfig.baseUrl + "Content/Images/" + imageName + "' alt='" + key + "' />";            
        }
    };
} (jQuery));