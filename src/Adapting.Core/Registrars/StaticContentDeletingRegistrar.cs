namespace Adapting.Core.Registrars
{
    using System;
    using Common.Attributes;
    using Common.Configuration;
    using Common.Data;
    using Contents;
    using Membership;
    using Microsoft.Practices.ServiceLocation;

    [Registrar]
    public class StaticContentDeletingRegistrar : IRegistrar
    {
        /// <summary>
        /// Registra esta instancia. Los elementos importados deberían estar disponibles en este punto.
        /// </summary>
        public void Register()
        {
            BaseRepository.BeforeDeletingEntity += new EventHandler<Common.Events.DeleteEventArgs>(BaseRepository_BeforeDeletingEntity);
            BaseRepository.AfterSavingEntity += new EventHandler<Common.Events.SaveEventArgs>(BaseRepository_AfterSavingEntity);
        }

        void BaseRepository_AfterSavingEntity(object sender, Common.Events.SaveEventArgs e)
        {

            if (sender == null)
            {
                return;
            }

            var sc = sender as StaticContent;

            if (sc != null)
            {
                var authorizationService = ServiceLocator.Current.GetInstance<IAuthorizationService>();

                if (e.IsNew)
                {
                    authorizationService.RebuildPermissionCache(sc, null, !sc.HasCachedAcl);
                }
            }
        }

        void BaseRepository_BeforeDeletingEntity(object sender, Common.Events.DeleteEventArgs e)
        {
            if (sender == null)
            {
                return;
            }

            var sc = sender as StaticContent;

            if (sc != null)
            {
                var authorizationService = ServiceLocator.Current.GetInstance<IAuthorizationService>();
                var aclEntriesRepository = ServiceLocator.Current.GetInstance<IRepository<AclCacheEntry>>();

                authorizationService.DeletePermissionCache(sc);
            }

        }
    }
}
