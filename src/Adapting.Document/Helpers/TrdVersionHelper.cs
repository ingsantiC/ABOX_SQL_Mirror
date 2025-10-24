using Adapting.Document.Domain;
using Adapting.Document.Services;
using Microsoft.Practices.ServiceLocation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Adapting.Document.Helpers
{
    public static class TrdVersionHelper
    {
        private static ITrdVersionService _trdVersionService;

        private static ITrdVersionService TrdVersionService
        {
            get
            {
                return _trdVersionService ??
                    (_trdVersionService = ServiceLocator.Current.GetInstance<ITrdVersionService>());
            }
        }

        private static ITrdService _trdService;

        private static  ITrdService TrdService
        {
            get
            {
                return _trdService ??
                    (_trdService = ServiceLocator.Current.GetInstance<ITrdService>());
            }
        }

        public static TrdVersion GetTrdVersionByType(Guid typeId, string entity)
        {
             const TrdVersion version = null;

            if (entity == "abox")
            {
                var trd = TrdService.GetTrdByEntityRefId(typeId);
                if (trd != null)
                {
                    return TrdVersionService.GetTrdVersion(trd.TrdVersionId);
                }
            }
            else if (entity == "compress")
            {
                var trd = TrdService.GetTrdByEntityCompressRefId(typeId);

                if (trd != null)
                {
                    return TrdVersionService.GetTrdVersion(trd.TrdVersionId);
                }
            }

            return version;
        }
    }
}
