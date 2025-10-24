namespace Adapting.Network.Services.CodeGenerators.BannerCodeGenerators
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Common.Attributes;
    using Common.Interfaces;
    using Core.Application;
    using Core.Banners;
    using Core.Contexts.CodeGenerators;

    [CodeGenerator(typeof(Banner), Name = "BasicCodeGenerator", Description = "XX (donde XX = número incremental)")]
    public class BannerCodeGenerator : ICodeGenerator
    {
        public string Generate(ICodeGenerationContext context)
        {
            return Generate(context, false);
        }

        public string Generate(ICodeGenerationContext context, bool commit)
        {
            var c = context as BannerCodeGenerationContext;

            if (c == null)
            {
                throw new ArgumentNullException(nameof(context));
            }

            var bannerService = c.BannerService;

            var lastBanner = bannerService.FindAllBanners().OrderByDescending(x => x.Code).FirstOrDefault();

            var lastCodeInt = "00";

            if (lastBanner != null)
            {
                lastCodeInt = lastBanner.Code.Split('_').Length > 1 ? lastBanner.Code.Split('_')[1] : "1";
            }

            var codeInt = 0;
            var bannerCode = string.Format("bann_{0}", codeInt.ToString("00"));

            if (int.TryParse(lastCodeInt, out codeInt))
            {
                codeInt += 1;
                bannerCode = string.Format("bann_{0}", codeInt.ToString("00"));
                while (bannerService.GetBanner(bannerCode) != null)
                {
                    codeInt += 1;
                }
                return bannerCode;
            }

            return bannerCode;
        }

        public List<string> GenerateMultiple(int count, ICodeGenerationContext context, bool commit = true)
        {
            throw new NotImplementedException();
        }

        public Tuple<int, int> GetEvaluatorForMultiple(string Entity, string Class, string Mode, int Increment)
        {
            throw new NotImplementedException();
        }

        public bool IsEditable()
        {
            return true;
        }

        public bool SetEvaluatorMultiple(string Entity, string Class, string Mode, string Id, int Last, int New)
        {
            throw new NotImplementedException();
        }
    }
}
