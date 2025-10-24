namespace Adapting.Network.Helpers
{
    using Core.Portal;
    using Models.Portal;

    public static class MenuHelpers
    {
        public static LinkType GetMenuLinkType(Menu menu)
        {
            if (!string.IsNullOrEmpty(menu.DefaultRoute))
            {
                return menu.DefaultRoute.Contains("://") ? LinkType.External : LinkType.Internal;
            }
            
            return menu.StaticContent != null ? LinkType.WebPage : LinkType.NoContent;
        }

    }
}
