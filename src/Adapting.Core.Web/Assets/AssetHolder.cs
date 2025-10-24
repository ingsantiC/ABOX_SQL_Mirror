namespace Adapting.Core.Web.Assets
{
    public class AssetHolder
    {
        public Asset Asset { get; private set; }
        public string Content { get; private set; }
        
        public AssetHolder(Asset asset, string content)
        {
            this.Asset = asset;
            this.Content = content;
        }
    }
}
