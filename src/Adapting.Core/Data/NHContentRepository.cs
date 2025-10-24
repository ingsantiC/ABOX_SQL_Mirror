using FluentNHibernate.Utils;
using NHibernate.Linq;

namespace Adapting.Core.Data
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Linq.Expressions;
    using System.Security.Principal;
    using Common.Data;
    using Common.Data.NH;
    using Common.Events;
    using Common.Exceptions;
    using Contents;
    using Membership;
    using Metadata;
    using NHibernate;
    using NHibernate.Burrow;
    using NHibernate.Criterion;
    using NHibernate.Transform;

    public class NHContentRepository<T> : NHibernateBaseRepository<T>, IContentRepository<T> where T : StaticContent
    {
        private readonly IRepository<Role> roleRepository;

        private readonly IRepository<AclCacheEntry> aclCacheEntryRepository;

        protected ProjectionList projectionProperties;

        //Hibernate tiene una limitante de 2100 parámetros pero oracle la poseé en 1000, se baja aún mas (950) para que funcione para sql y oracle.
        private const int MaxNumberOfContents = 950;

        public T SaveOrUpdateContent(T content, bool rebuildHierachie)
        {
            var e = new SaveContentEventArgs();

            if (content != null)
            {
                e.IsNew = content.Id == Guid.Empty;

                e.RebuildHierachie = rebuildHierachie;
            }

            this.Session.SaveOrUpdate(content);

            OnAfterSavingContent(content, e);

            if (e.Cancel)
            {
                throw new OperationNotPossibleException(e.Message);
            }

            return content;
        }

        public void SetAclEntry(bool view, bool edit, bool delete, Role role, StaticContent content)
        {
            if (role != null && (role.Code == Role.Partner || role.Code == Role.SuperUser))
            {
                // No hace falta cachear permisos para Super y Partner (se saltan la validación de permisos)
                return;
            }
            
            var aclEntry = this.Session.QueryOver<AclCacheEntry>().Where(x=> x.Role == role && x.Content == content && x.IsRemoved == false);

            var entry = aclEntry.SingleOrDefault();

            if (entry == null)
            {
                var newEntry = new AclCacheEntry {ViewPermission = view, EditPermission = edit, DeletePermission  = delete, Role = role, Content = content };

                this.Session.SaveOrUpdate(newEntry);
               
                content._AclEntries.Add(newEntry);
            }
            else
            {
                entry.ViewPermission = view;
                entry.EditPermission = edit;
                entry.DeletePermission = delete;

                this.aclCacheEntryRepository.SaveOrUpdate(entry);
            }
        }


        public void DeletePermissioCache(StaticContent content, Role role)
        {
            //Obtengo todos los hijos de la jerarquia
            var jerarquiaDelContenido = this.Session.QueryOver<AclCacheHierarchy>().Where(x => x.Parent == content).List().Select(x => x.Child);
            var childIds = content.Children.Select(x => x.Id).AsQueryable();
            var hijosExistentes = jerarquiaDelContenido.Where(x => childIds.Contains(x.Id)).AsQueryable();

            var numeroDeHijosdelContenido = hijosExistentes.Count();

            if (numeroDeHijosdelContenido == 0)
            {
                //var hqlEntries = string.Format("delete from AclCacheEntry where roleId='{1}' AND contentId = '{0}'", content.Id, role.Id);
                var hqlEntries = string.Format("update AclCacheEntry set IsRemoved = 1 where roleId='{1}' AND contentId = '{0}'", content.Id, role.Id);

                var session = (new BurrowFramework().GetSession(typeof(AclCacheEntry)));

                session.CreateQuery(hqlEntries).ExecuteUpdate();
            }
            else
            {
                //2000 porque es una limitación de hibernate, en realidad es 2100, pero para no ir tan justos
                decimal div1 = ((decimal)numeroDeHijosdelContenido) / MaxNumberOfContents;

                var iter = Math.Ceiling(div1);

                for (int numPage = 0; numPage < iter; numPage++)
                {
                    var longRange = numPage == iter - 1 ? numPage > 0 ? numeroDeHijosdelContenido - (numPage * MaxNumberOfContents) : numeroDeHijosdelContenido : MaxNumberOfContents;

                    var paginacionDeLaJerarquiaDelContenido = hijosExistentes.ToList().GetRange(numPage * MaxNumberOfContents, longRange);

                    var paginacionDeLaJerarquiaDelContenidoHeredanPermisos = paginacionDeLaJerarquiaDelContenido.Where(x => !x.NoInheritPermissions);

                    var paginacionDeLaJerarquiaDelContenidoNOHeredanPermisos = paginacionDeLaJerarquiaDelContenido.Where(x => x.NoInheritPermissions);

                    var jerarquiaDeLaJerarquiaDelContenidoNOHeredanPermisos = this.Session.QueryOver<AclCacheHierarchy>().WhereRestrictionOn(x => x.Parent).IsIn(paginacionDeLaJerarquiaDelContenidoNOHeredanPermisos.ToArray()).List().Select(x => x.Child).ToArray();

                    //Esta no la paginamos, porque en el IsIN ya se le pasa unos contenidos que como mucho son 2000, y por eso no hace falta, como resultado no va a dar nada mayor a 2000
                    var contenidosHijosQueTienenPermisosLocales = this.Session.QueryOver<ContentPermission>().Where(x => x.Role == role).WhereRestrictionOn(x => x.StaticContent).IsIn(paginacionDeLaJerarquiaDelContenidoHeredanPermisos.ToArray()).List().Select(x => x.StaticContent);

                    var jerarquiaDeLosContenidosQueTienenPermisosLocales = this.Session.QueryOver<AclCacheHierarchy>().WhereRestrictionOn(x => x.Parent).IsIn(contenidosHijosQueTienenPermisosLocales.ToArray()).List().Select(x => x.Child).ToArray();

                    var jerarquiaDeLosContenidosQueTienenPermisosLocalesSinNodosQueNoHeredanPermisos = jerarquiaDeLosContenidosQueTienenPermisosLocales.Where(x => !x.NoInheritPermissions);

                    var numeroDeLaJerarquiaDeLosContenidosQueTienePermisosLocales = jerarquiaDeLosContenidosQueTienenPermisosLocalesSinNodosQueNoHeredanPermisos.Count();

                    //Paginamos la jerarquia de los hijos que tienen permisos locales, por la limitación de hibernate.
                    decimal div3 = ((decimal)numeroDeLaJerarquiaDeLosContenidosQueTienePermisosLocales / MaxNumberOfContents);

                    var iterJerarquiaDeLosContenidosHijosConPermisosLocales = Math.Ceiling(div3) == 0 ? 1 : Math.Ceiling(div3);

                    for (int numPageJerarquiaDeLosContenidosHijosConPermisosLocales = 0; numPageJerarquiaDeLosContenidosHijosConPermisosLocales < iterJerarquiaDeLosContenidosHijosConPermisosLocales; numPageJerarquiaDeLosContenidosHijosConPermisosLocales++)
                    {
                        var longRangeJerarquiaDeLosContenidosHijos = numPageJerarquiaDeLosContenidosHijosConPermisosLocales == iterJerarquiaDeLosContenidosHijosConPermisosLocales - 1 ? numPageJerarquiaDeLosContenidosHijosConPermisosLocales > 0 ? numeroDeLaJerarquiaDeLosContenidosQueTienePermisosLocales - (numPageJerarquiaDeLosContenidosHijosConPermisosLocales * MaxNumberOfContents) : numeroDeLaJerarquiaDeLosContenidosQueTienePermisosLocales : MaxNumberOfContents;

                        var paginacionJerarquiaDeLosContenidosQueTienenPermisosLocales = numeroDeLaJerarquiaDeLosContenidosQueTienePermisosLocales == 0 ? jerarquiaDeLosContenidosQueTienenPermisosLocalesSinNodosQueNoHeredanPermisos.ToList() : jerarquiaDeLosContenidosQueTienenPermisosLocalesSinNodosQueNoHeredanPermisos.ToList().GetRange(numPageJerarquiaDeLosContenidosHijosConPermisosLocales * MaxNumberOfContents, longRangeJerarquiaDeLosContenidosHijos);

                        //Obtenemos los hijos del contenido que NO tengan permisos locales, y cuyos padres NO tengan permisos locales, y a esos les borramos la cache de permisos
                        var hijosDelContenidoALosQueSeLeTieneQueCambiarLaCacheDePermisos = paginacionDeLaJerarquiaDelContenidoHeredanPermisos.Except(contenidosHijosQueTienenPermisosLocales).Except(paginacionJerarquiaDeLosContenidosQueTienenPermisosLocales).Except(jerarquiaDeLaJerarquiaDelContenidoNOHeredanPermisos);

                        var numeroDeHijosDelContenidoALosQueSeLeTieneQueCambiarLaCacheDePermisos = hijosDelContenidoALosQueSeLeTieneQueCambiarLaCacheDePermisos.Count();

                        //Paginamos los hijos del contenido a los que se tiene que cambiar la cache de permisos, por la limitación de hibernate.
                        decimal div4 = ((decimal)numeroDeHijosDelContenidoALosQueSeLeTieneQueCambiarLaCacheDePermisos / MaxNumberOfContents);

                        var itereHijosDelContenidoALosQueSeLeTieneQueCambiarLaCacheDePermisos = Math.Ceiling(div4);

                        for (int numPageHijosDelContenidoALosQueSeLeTieneQueCambiarLaCacheDePermisos = 0; numPageHijosDelContenidoALosQueSeLeTieneQueCambiarLaCacheDePermisos < itereHijosDelContenidoALosQueSeLeTieneQueCambiarLaCacheDePermisos; numPageHijosDelContenidoALosQueSeLeTieneQueCambiarLaCacheDePermisos++)
                        {
                            var longRangeHijosDelContenidoALosQueSeLeTieneQueCambiarLaCacheDePermisos = numPageHijosDelContenidoALosQueSeLeTieneQueCambiarLaCacheDePermisos == itereHijosDelContenidoALosQueSeLeTieneQueCambiarLaCacheDePermisos - 1 ? numPageHijosDelContenidoALosQueSeLeTieneQueCambiarLaCacheDePermisos > 0 ? numeroDeHijosDelContenidoALosQueSeLeTieneQueCambiarLaCacheDePermisos - (numPageHijosDelContenidoALosQueSeLeTieneQueCambiarLaCacheDePermisos * MaxNumberOfContents) : numeroDeHijosDelContenidoALosQueSeLeTieneQueCambiarLaCacheDePermisos : MaxNumberOfContents;

                            var paginacionHijosDelContenidoALosQueSeLeTieneQueCambiarLaCacheDePermisos = hijosDelContenidoALosQueSeLeTieneQueCambiarLaCacheDePermisos.ToList().GetRange(numPageHijosDelContenidoALosQueSeLeTieneQueCambiarLaCacheDePermisos * MaxNumberOfContents, longRangeHijosDelContenidoALosQueSeLeTieneQueCambiarLaCacheDePermisos);

                            //Delete, borramos el AclEntry de la jerarquía y del propio contenido
                            var deleteAclCacheEntry = this.Session.QueryOver<AclCacheEntry>().Where(x => x.Role == role && x.IsRemoved == false).WhereRestrictionOn(x => x.Content.Id).IsIn(paginacionHijosDelContenidoALosQueSeLeTieneQueCambiarLaCacheDePermisos.Select(x => x.Id).ToArray()).List().Select(x => x.Content);

                            var addCurrentContent= deleteAclCacheEntry.Select(x => x.Id).ToList();

                            addCurrentContent.Add(content.Id);

                            var contentsToDeleteAclCacheEntry = String.Join("','", addCurrentContent);

                            //var hqlEntries = string.Format("delete from AclCacheEntry where roleId='{1}' AND contentId IN ('{0}')", contentsToDeleteAclCacheEntry, role.Id);
                            var hqlEntries = string.Format("update AclCacheEntry set IsRemoved = 1 where roleId='{1}' AND contentId IN ('{0}')", contentsToDeleteAclCacheEntry, role.Id);

                            var session = (new BurrowFramework().GetSession(typeof(AclCacheEntry)));

                            session.CreateQuery(hqlEntries).ExecuteUpdate();
                        } 
                    }
                }
            }
        }


        public void RebuildPermissionsCache(StaticContent content, bool view, bool edit, bool delete, Role role)
        {
            //Obtengo todos los hijos de la jerarquia
            var jerarquiaDelContenido = this.Session.QueryOver<AclCacheHierarchy>().Where(x => x.Parent.Id == content.Id).List().Select(x => x.Child);
            var childIds = content.Children.Select(x => x.Id).AsQueryable();
            var hijosExistentes = jerarquiaDelContenido.Where(x => childIds.Contains(x.Id)).AsQueryable();
            var numeroDeHijosdelContenido = hijosExistentes.Count();

            //2000 porque es una limitación de hibernate, en realidad es 2100, pero para no ir tan justos
            decimal div1 = ((decimal)numeroDeHijosdelContenido) / MaxNumberOfContents;

            var iter = Math.Ceiling(div1);

            for (int numPage = 0; numPage < iter; numPage++)
            {
                var longRange = numPage == iter - 1 ? numPage > 0 ? numeroDeHijosdelContenido - (numPage * MaxNumberOfContents) : numeroDeHijosdelContenido : MaxNumberOfContents;
                
                var paginacionDeLaJerarquiaDelContenido = hijosExistentes.ToList().GetRange(numPage * MaxNumberOfContents, longRange);

                var paginacionDeLaJerarquiaDelContenidoHeredanPermisos = paginacionDeLaJerarquiaDelContenido.Where(x => !x.NoInheritPermissions);

                var paginacionDeLaJerarquiaDelContenidoNOHeredanPermisos = paginacionDeLaJerarquiaDelContenido.Where(x => x.NoInheritPermissions);

                var jerarquiaDeLaJerarquiaDelContenidoNOHeredanPermisos = this.Session.QueryOver<AclCacheHierarchy>().WhereRestrictionOn(x => x.Parent).IsIn(paginacionDeLaJerarquiaDelContenidoNOHeredanPermisos.ToArray()).List().Select(x => x.Child).ToArray();


                //Esta no la paginamos, porque en el IsIN ya se le pasa unos contenidos que como mucho son 2000, y por eso no hace falta, como resultado no va a dar nada mayor a 2000
                var contenidosHijosQueTienenPermisosLocales = this.Session.QueryOver<ContentPermission>().Where(x => x.Role == role).WhereRestrictionOn(x => x.StaticContent).IsIn(paginacionDeLaJerarquiaDelContenidoHeredanPermisos.ToArray()).List().Select(x => x.StaticContent);

                var jerarquiaDeLosContenidosQueTienenPermisosLocales = this.Session.QueryOver<AclCacheHierarchy>().WhereRestrictionOn(x => x.Parent).IsIn(contenidosHijosQueTienenPermisosLocales.ToArray()).List().Select(x => x.Child).ToArray();

                var jerarquiaDeLosContenidosQueTienenPermisosLocalesSinNodosQueNoHeredanPermisos = jerarquiaDeLosContenidosQueTienenPermisosLocales.Where(x => !x.NoInheritPermissions);

                var numeroDeLaJerarquiaDeLosContenidosQueTienePermisosLocales = jerarquiaDeLosContenidosQueTienenPermisosLocalesSinNodosQueNoHeredanPermisos.Count();

                //Paginamos la jerarquia de los hijos que tienen permisos locales, por la limitación de hibernate.
                decimal div3 = ((decimal)numeroDeLaJerarquiaDeLosContenidosQueTienePermisosLocales / MaxNumberOfContents);

                var iterJerarquiaDeLosContenidosHijosConPermisosLocales = Math.Ceiling(div3) == 0 ? 1 : Math.Ceiling(div3);

                for (int numPageJerarquiaDeLosContenidosHijosConPermisosLocales = 0; numPageJerarquiaDeLosContenidosHijosConPermisosLocales < iterJerarquiaDeLosContenidosHijosConPermisosLocales; numPageJerarquiaDeLosContenidosHijosConPermisosLocales++)
                {
                    var longRangeJerarquiaDeLosContenidosHijos = numPageJerarquiaDeLosContenidosHijosConPermisosLocales == iterJerarquiaDeLosContenidosHijosConPermisosLocales - 1 ? numPageJerarquiaDeLosContenidosHijosConPermisosLocales > 0 ? numeroDeLaJerarquiaDeLosContenidosQueTienePermisosLocales - (numPageJerarquiaDeLosContenidosHijosConPermisosLocales * MaxNumberOfContents) : numeroDeLaJerarquiaDeLosContenidosQueTienePermisosLocales : MaxNumberOfContents;

                    var paginacionJerarquiaDeLosContenidosQueTienenPermisosLocales = numeroDeLaJerarquiaDeLosContenidosQueTienePermisosLocales == 0 ? jerarquiaDeLosContenidosQueTienenPermisosLocalesSinNodosQueNoHeredanPermisos.ToList() : jerarquiaDeLosContenidosQueTienenPermisosLocalesSinNodosQueNoHeredanPermisos.ToList().GetRange(numPageJerarquiaDeLosContenidosHijosConPermisosLocales * MaxNumberOfContents, longRangeJerarquiaDeLosContenidosHijos);

                    //Obtenemos los hijos del contenido que NO tengan permisos locales, y cuyos padres NO tengan permisos locales, y a esos les cambiamos la cache de permisos
                    var hijosDelContenidoALosQueSeLeTieneQueCambiarLaCacheDePermisos = paginacionDeLaJerarquiaDelContenidoHeredanPermisos.Except(contenidosHijosQueTienenPermisosLocales).Except(paginacionJerarquiaDeLosContenidosQueTienenPermisosLocales).Except(jerarquiaDeLaJerarquiaDelContenidoNOHeredanPermisos);

                    var numeroDeHijosDelContenidoALosQueSeLeTieneQueCambiarLaCacheDePermisos = hijosDelContenidoALosQueSeLeTieneQueCambiarLaCacheDePermisos.Count();

                    //Paginamos los hijos del contenido a los que se tiene que cambiar la cache de permisos, por la limitación de hibernate.
                    decimal div4 = ((decimal)numeroDeHijosDelContenidoALosQueSeLeTieneQueCambiarLaCacheDePermisos / MaxNumberOfContents);

                    var itereHijosDelContenidoALosQueSeLeTieneQueCambiarLaCacheDePermisos = Math.Ceiling(div4);

                    for (int numPageHijosDelContenidoALosQueSeLeTieneQueCambiarLaCacheDePermisos = 0; numPageHijosDelContenidoALosQueSeLeTieneQueCambiarLaCacheDePermisos < itereHijosDelContenidoALosQueSeLeTieneQueCambiarLaCacheDePermisos; numPageHijosDelContenidoALosQueSeLeTieneQueCambiarLaCacheDePermisos++)
                    {
                        var longRangeHijosDelContenidoALosQueSeLeTieneQueCambiarLaCacheDePermisos = numPageHijosDelContenidoALosQueSeLeTieneQueCambiarLaCacheDePermisos == itereHijosDelContenidoALosQueSeLeTieneQueCambiarLaCacheDePermisos - 1 ? numPageHijosDelContenidoALosQueSeLeTieneQueCambiarLaCacheDePermisos > 0 ? numeroDeHijosDelContenidoALosQueSeLeTieneQueCambiarLaCacheDePermisos - (numPageHijosDelContenidoALosQueSeLeTieneQueCambiarLaCacheDePermisos * MaxNumberOfContents) : numeroDeHijosDelContenidoALosQueSeLeTieneQueCambiarLaCacheDePermisos : MaxNumberOfContents;

                        var paginacionHijosDelContenidoALosQueSeLeTieneQueCambiarLaCacheDePermisos = hijosDelContenidoALosQueSeLeTieneQueCambiarLaCacheDePermisos.ToList().GetRange(numPageHijosDelContenidoALosQueSeLeTieneQueCambiarLaCacheDePermisos * MaxNumberOfContents, longRangeHijosDelContenidoALosQueSeLeTieneQueCambiarLaCacheDePermisos);

                        //Insert or Update?????? Si existe entrada en AclCacheEntry, es un update, sino, es un insert

                        //Update: Existe en AclCacheEntry
                        var updateAclCacheEntry = this.Session.QueryOver<AclCacheEntry>().Where(x => x.Role == role && x.IsRemoved == false).WhereRestrictionOn(x => x.Content.Id).IsIn(paginacionHijosDelContenidoALosQueSeLeTieneQueCambiarLaCacheDePermisos.Select(x => x.Id).ToArray()).List().Select(x => x.Content);

                        if (updateAclCacheEntry.Count() > 0)
                        {
                            var hqlEntries =
                                string.Format(
                                    "update from AclCacheEntry set ViewPermission={2}, EditPermission={3}, DeletePermission={4}  where roleId='{1}' AND contentId IN ('{0}')",
                                    String.Join("','", updateAclCacheEntry.Select(x => x.Id).ToArray()),
                                    role.Id, view, edit, delete);

                            var session = (new BurrowFramework().GetSession(typeof(AclCacheEntry)));

                            session.CreateQuery(hqlEntries).ExecuteUpdate();
                        }

                        //Insert: No existe en AclCacheEntry
                        var insertAclCacheEntry = paginacionHijosDelContenidoALosQueSeLeTieneQueCambiarLaCacheDePermisos.Except(updateAclCacheEntry);

                        foreach (var insertContent in insertAclCacheEntry)
                        {
                            var newEntry = new AclCacheEntry
                                               {
                                                   Role = role,
                                                   Content = insertContent,
                                                   ViewPermission = view,
                                                   DeletePermission = delete,
                                                   EditPermission = edit
                                               };

                            this.Session.SaveOrUpdate(newEntry);

                            insertContent._AclEntries.Add(newEntry);
                        }
                    }
                }
            }
        }


        public NHContentRepository(IRepository<Role> roleRepository, IRepository<AclCacheEntry> aclCacheEntryRepository)
        {
            this.roleRepository = roleRepository;
            this.aclCacheEntryRepository = aclCacheEntryRepository;
        }


        public IQueryOver<T, T> FindByFieldValue(Field field, string value)
        {
            var s = this.Session.QueryOver<T>();

            s.JoinQueryOver<FieldValue>(x => x.FieldValues).Where(y => y.Field == field && y.RawValue == value);

            return s;
        }

        public IQueryOver<T, T> FindAllFiltered(IList<Role> roles, string permission)
        {
            return FindAllFiltered(null, roles, permission);
        }

        public IQueryOver<T, T> FindAllFiltered(IPrincipal principal, string permission)
        {
            return FindAllFiltered(null, principal, permission);
        }

        public IQueryOver<T, T> FindAllFiltered(Expression<Func<T, bool>> expression, IPrincipal principal, string permission)
        {

            if (principal.IsInRole(Role.SuperUser) || principal.IsInRole(Role.Partner))
            {
                var s = this.Session.QueryOver<T>();
                if (expression != null)
                {
                    s.Where(expression);
                }
                return s;
            }

            var role_All = this.roleRepository.GetBySpec(new { Code = Role.All });

            if (!principal.Identity.IsAuthenticated)
            {
                return this.FindAllFiltered(expression, new List<Role> { role_All }, permission);
            }

            var userPrincipal = principal as UserPrincipal;

            // Esto no debería ocurrir en ningún caso
            if (userPrincipal == null)
            {
                throw new InvalidCastException("El Principal no es un UserPrincipal.");
            }

            var roles = userPrincipal.Roles.Select(r => this.roleRepository.GetBySpec(new { Code = r })).Where(x => x != null).ToList();            

            if (!roles.Contains(role_All))
            {
                roles.Add(role_All);   
            }            

            return this.FindAllFiltered(expression, roles, permission);
        }

        public virtual IQueryOver<T, T> FindAllFiltered(Expression<Func<T, bool>> expression, IList<Role> roles, string permission)
        {
            var s = this.Session.QueryOver<T>();
            
            
            var permissionNameType = (ContentPermissionType)Enum.Parse(typeof(ContentPermissionType), permission, true);

            switch (permissionNameType)
            {
                case ContentPermissionType.Delete:
                    s.JoinQueryOver<AclCacheEntry>(x => x._AclEntries).Where(x => x.DeletePermission && x.IsRemoved == false).JoinQueryOver(x => x.Role).WhereRestrictionOn(x => x.Id).IsIn(roles.Select(x => x.Id).ToArray());
                    break;
                case ContentPermissionType.Edit:
                    s.JoinQueryOver<AclCacheEntry>(x => x._AclEntries).Where(x => x.EditPermission && x.IsRemoved == false).JoinQueryOver(x => x.Role).WhereRestrictionOn(x => x.Id).IsIn(roles.Select(x => x.Id).ToArray());
                    break;
                default:
                    s.JoinQueryOver<AclCacheEntry>(x => x._AclEntries).Where(x => x.ViewPermission && x.IsRemoved == false).JoinQueryOver(x => x.Role).WhereRestrictionOn(x => x.Id).IsIn(roles.Select(x => x.Id).ToArray());
                    break;
            }
            
            
            if (expression != null)
            {
                s.Where(expression);
            }

            s.Select(
                Projections.Distinct(projectionProperties)
                )
                .TransformUsing(Transformers.AliasToBean<T>());

            return s;
        }


        /// <summary>
        /// Ordena por una propiedad del <see cref="StaticContent"/>, si no existe la columna en el listado de projections se ordena por código
        /// </summary>
        /// <param name="c"></param>
        /// <param name="column"></param>
        /// <param name="descending"></param>
        /// <returns></returns>
        public IQueryOver<T, T> OrderQueryBy(IQueryOver<T, T> c, string column, bool @descending)
        {
            if (projectionProperties.Aliases.Contains(column))
            {
                var aliases = projectionProperties.Aliases.ToArray();

                var index = Array.IndexOf(aliases, column);

                var projection = projectionProperties[index];

                var o = c.OrderBy(projection);

                return descending ? o.Desc : o.Asc;
            }


            return c.OrderBy(Projections.Property<T>(x => x.Code).As("Code")).Desc;
        }


        public IQueryable<T> FindAllFilteredQueryable(IPrincipal principal, string permission)
        {
            return FindAllFilteredQueryable(null, principal, permission);
        }

        public IQueryable<T> FindAllFilteredQueryable(Expression<Func<T, bool>> expression, IPrincipal principal, string permission)
        {

            if (principal.IsInRole(Role.SuperUser) || principal.IsInRole(Role.Partner))
            {
                var s = this.Session.Query<T>();
                
                return expression != null ? s.Where(expression) : s;
            }

            var role_All = this.roleRepository.GetBySpec(new { Code = Role.All });

            if (!principal.Identity.IsAuthenticated)
            {
                return this.FindAllFilteredQueryable(expression, new List<Role> { role_All }, permission);
            }

            var userPrincipal = principal as UserPrincipal;

            // Esto no debería ocurrir en ningún caso
            if (userPrincipal == null)
            {
                throw new InvalidCastException("El Principal no es un UserPrincipal.");
            }

            var roles = userPrincipal.Roles.Select(r => this.roleRepository.GetBySpec(new { Code = r })).Where(x => x != null).ToList();

            if (!roles.Contains(role_All))
            {
                roles.Add(role_All);
            }

            return this.FindAllFilteredQueryable(expression, roles, permission);
        }

        public virtual IQueryable<T> FindAllFilteredQueryable(Expression<Func<T, bool>> expression, IList<Role> roles, string permission)
        {
            var s = this.Session.Query<T>();
            
            IQueryable<AclCacheEntry> aclcache = null; 

            var permissionNameType = (ContentPermissionType)Enum.Parse(typeof(ContentPermissionType), permission, true);
                
            switch (permissionNameType)
            {
                case ContentPermissionType.Delete:
                    aclcache = this.Session.Query<AclCacheEntry>();
                    s = s.Join(aclcache, x => x.Id, y => y.Content.Id, (sc, aclc) => new { sc, aclc }).Where(x => x.aclc.IsRemoved == false && x.aclc.DeletePermission && x.aclc.Role != null && roles.Contains(x.aclc.Role)).Select(x => x.sc);
                    break;
                case ContentPermissionType.Edit:
                    aclcache = this.Session.Query<AclCacheEntry>();
                    s = s.Join(aclcache, x => x.Id, y => y.Content.Id, (sc, aclc) => new { sc, aclc }).Where(x => x.aclc.IsRemoved == false && x.aclc.EditPermission && x.aclc.Role != null && roles.Contains(x.aclc.Role)).Select(x => x.sc);
                    break;
                default:
                    aclcache = this.Session.Query<AclCacheEntry>();
                    s = s.Join(aclcache, x => x.Id, y => y.Content.Id, (sc, aclc) => new { sc, aclc }).Where(x => x.aclc.IsRemoved == false && x.aclc.ViewPermission && x.aclc.Role != null && roles.Contains(x.aclc.Role)).Select(x => x.sc);
                    break;
            }

            if (expression != null)
            {
                s = s.Where(expression);
            }
            return s;
        }

    }
}
