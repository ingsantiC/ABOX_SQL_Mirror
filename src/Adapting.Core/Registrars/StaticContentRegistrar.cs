namespace Adapting.Core.Registrars
{
    using Common.Attributes;
    using Common.Configuration;
    using Common.Data;
    using Common.Events;
    using Contents;
    using Membership;
    using Microsoft.Practices.ServiceLocation;

    [Registrar]
    public class StaticContentRegistrar : IRegistrar
    {
        /// <summary>
        /// Registra esta instancia. Los elementos importados deberían estar disponibles en este punto.
        /// </summary>
        public void Register()
        {
            BaseRepository.BeforeDeletingEntity += BaseRepository_BeforeDeletingEntity;
            BaseRepository.AfterSavingContent += BaseRepository_AfterSavingContent;
        }

        void BaseRepository_AfterSavingContent(object sender, SaveContentEventArgs e)
        {
            if (sender == null)
            {
                return;
            }

            var sc = sender as StaticContent;

            if (sc != null)
            {
                var authorizationService = ServiceLocator.Current.GetInstance<IAuthorizationService>();

                if (e.IsNew || e.RebuildHierachie)
                {
                    //Los files con padre no van a tener Cache, puesto que siempre será igual que la del padre
                    if (sc.GetType() != typeof(File) || (sc.GetType() == typeof(File) && sc.Parent == null))
                    {
                        authorizationService.RebuildHierarchie(sc);
                        authorizationService.DeletePermissionCache(sc);
                        authorizationService.RebuildPermissionCache(sc, true);
                    }
                }
            }
        }

        void BaseRepository_BeforeDeletingEntity(object sender, DeleteEventArgs e)
        {
            if (sender == null)
            {
                return;
            }

            var sc = sender as StaticContent;

            if (sc != null)
            {
                var authorizationService = ServiceLocator.Current.GetInstance<IAuthorizationService>();

                sc.AclEntries.Clear();

                authorizationService.DeletePermissionCache(sc);
                authorizationService.DeleteHierarchie(sc, true);
            }

            var organization = sender as Organization;

            if (organization != null)
            {
                var authorizationService = ServiceLocator.Current.GetInstance<IAuthorizationService>();

                organization.Content.AclEntries.Clear();

                authorizationService.DeletePermissionCache(organization.Content);
                authorizationService.DeleteHierarchie(organization.Content, true);
            }

            var user = sender as User;

            if (user != null)
            {
                var authorizationService = ServiceLocator.Current.GetInstance<IAuthorizationService>();

                user.Content.AclEntries.Clear();

                authorizationService.DeletePermissionCache(user.Content);
                authorizationService.DeleteHierarchie(user.Content, true);
            }

        }
    }
}
