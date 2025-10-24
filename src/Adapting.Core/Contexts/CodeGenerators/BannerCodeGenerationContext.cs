namespace Adapting.Core.Contexts.CodeGenerators
{
    using Banners;
    using Common.Interfaces;

    public class BannerCodeGenerationContext: ICodeGenerationContext
    {
        public IBannerService BannerService { get; set; }

        public BannerCodeGenerationContext(IBannerService bannerService)
        {
            this.BannerService = bannerService;
        }
    }
}
