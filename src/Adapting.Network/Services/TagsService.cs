namespace Adapting.Network.Services
{
    using System.Collections.Generic;
    using System.Web.Mvc;
    using Common.Attributes;
    using Common.Providers;
    using Core.Tags;
    using Core.Web.Extensions;

    [Service]
    public class TagsService : ITagsService
    {
        public void Initialize()
        {
            
        }

        public IDictionary<string, string> LoadLabelableEntities(Controller controller)
        {
            var result = new Dictionary<string, string>();

            foreach (var key in EntityRegistry.GetKeys(KnowTypes.LabeledTypes))
            {
                var moduleName = EntityRegistry.GetModuleName(KnowTypes.LabeledTypes, key);

                if (moduleName == "Network")
                {
                    moduleName = "Core";
                }

                result.Add(key, controller.Resource(string.Format("{0}, {1}", moduleName, key)));
            }
            return result;
        }
    }
}
