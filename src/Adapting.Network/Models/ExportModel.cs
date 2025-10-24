namespace Adapting.Network.Models
{
    using System;
    using System.Collections.Generic;
    using System.Web.Mvc;
    using Common.Providers;
    using Common;
    using Common.Data;
    using Common.Interfaces;
    using Core.Contents;
    using Core.Metadata;
    using Core.Web.Models;
    using Core.Membership;
    using Microsoft.Practices.ServiceLocation;
    using NHibernate.Validator.Engine;
    using Web.Models;
    using System.Linq;
    using Common.Util;
    using Core.Web.Extensions;
    using Adapting.Core.Portal;
    using System.Reflection;
    using System.IO;
    using Core.Web.Settings;

    public class ExportModel : BaseViewModel, IViewModel
    {
        public bool IsReference { get; set; }
        public DateTime? InitDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string NameOrCode { get; set; }
        public string CodeEntitytype { get; set; }
        public string ParentCode { get; set; }
        public IDictionary<string, string> Entities { get; set; }
        public string SelectedIdsStrings { get; set; }
        public bool Selected { get; set; }
        public int ItemsCount { get; set; }
        public IList<string> StaticContentsEntities { get; set; }

        public EntityTypeBase EntityType { get; set; }

        public Type Entity { get; set; }
        public string Id { get; set; }

        public Core.Membership.OrganizationType OrganizationType { get; set; }
        public string TrdVersionId { get; set; }

        //Entradas de menu
        public string SiteWeb { get; set; }
        public string SiteWebModule { get; set; }
        public string Evaluator { get; set; }



        public ListInfo ListInfo
        {
            get;
            set;
        }

        public string FormAction
        {
            get { throw new NotImplementedException(); }
            set { throw new NotImplementedException(); }
        }

        public string[] Cultures
        {
            get { throw new NotImplementedException(); }
            set { throw new NotImplementedException(); }
        }

        /// <summary>
        /// Validates the held entity.
        /// </summary>
        /// <returns>The results of the validation.</returns>
        public InvalidValue[] Validate()
        {
            throw new NotImplementedException();
        }

        public void Validate(Controller controller)
        {
            if (Entity == null)
            {
                controller.ModelState.AddModelError("entity", controller.Resource("Core, SelectEntityToExport"));
            }
        }

        public virtual void Filter() { }

        public virtual  List<SelectListItem> LoadOrganizationType()
        {
            var _userService = ServiceLocator.Current.GetInstance<IUserService>();
            List<SelectListItem> OrganizationTypes = new List<SelectListItem>();

            foreach (var type in _userService.FindAllOrganizationTypes())
            {
                OrganizationTypes.Add(new SelectListItem { Value = type.Code, Text = type.Name.SingleString });
            }

            return OrganizationTypes;
        }
        public virtual List<SelectListItem> LoadCodeGenerator()
        {
            switch (GlobalSettings.Current.OrganizationsCodeGenerator.ToLower())
            {
                case "genericxmlcodegenerator":

                    string dllRelative = Path.Combine("bin", "Adapting.GenericXmlCodeGenerator.dll");
                    string ifaceFullName = "Adapting.GenericXMLCodeGenerator.Services.ICodeGeneratorService";

                    dynamic _CodeGeneratorService = LoadServiceByInterfaceName(dllRelative, ifaceFullName);
                    List<SelectListItem> CodeGenerators = new List<SelectListItem>();

                    var type = _CodeGeneratorService.FindAllCodeGenerators();
                    foreach (var item in type)
                    {
                        CodeGenerators.Add(new SelectListItem { 
                            Value = item.Id.ToString(),
                            Text = item.Name + ", " + item.Entity + " (" + (item.IsActive ? "Activo" : "Inactivo") + ")"
                        });
                    }
                    return CodeGenerators;
                 break;
                case "genericsqlcodegenerator":
                    string dllRelativeSql = Path.Combine("bin", "Adapting.GenericSqlCodeGenerator.dll");
                    string ifaceFullNameSql = "Adapting.GenericSqlCodeGenerator.Services.ICodeGeneratorService";

                    dynamic _CodeGeneratorServiceSql = LoadServiceByInterfaceName(dllRelativeSql, ifaceFullNameSql);
                    List<SelectListItem> CodeGeneratorsSql = new List<SelectListItem>();

                    var typeSql = _CodeGeneratorServiceSql.FindAllCodeGenerators();
                    foreach (var item in typeSql)
                    {
                        CodeGeneratorsSql.Add(new SelectListItem { 
                            Value = item.Id.ToString(),
                            Text = item.Name + ", " + item.Entity + " (" + (item.IsActive ? "Activo" : "Inactivo") + ")"
                        });
                    }
                    return CodeGeneratorsSql;
                    break;

                default:
                    return new List<SelectListItem>();


            }


            
           
        }
        public static object LoadServiceByInterfaceName(string dllRelativePath, string interfaceFullName)
        {
            string dllPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, dllRelativePath);
            if (!System.IO.File.Exists(dllPath))
                throw new FileNotFoundException("DLL no encontrada", dllPath);

            var asm = Assembly.LoadFrom(dllPath);

            var implType = asm.GetTypes()
                .FirstOrDefault(t => !t.IsInterface && !t.IsAbstract
                                     && t.GetInterfaces().Any(i => i.FullName == interfaceFullName));

            if (implType == null)
                throw new InvalidOperationException($"No se encontró implementación de {interfaceFullName} en {dllPath}");

            return Activator.CreateInstance(implType);
        }

        public virtual List<SelectListItem> LoadSiteWeb()
        {
            var _siteService = ServiceLocator.Current.GetInstance<ISiteService>();
            List<SelectListItem> SiteWebs = new List<SelectListItem>();

            foreach (var site in _siteService.FindAllSiteViews())
            {
                SiteWebs.Add(new SelectListItem { Value = site.Id.ToString(), Text = site.Name });
            }

            return SiteWebs;
        }

    }

    public class ExportModel<T> : ExportModel where T : PersistentObject, IEntityBase
    {
        public T Item { get; set; }
        public IEnumerable<T> Items { get; set; }
        public IList<int> SelectedIds
        {
            get
            {
                var result = new List<int>();

                if (string.IsNullOrEmpty(this.SelectedIdsStrings))
                {
                    return result;
                }

                foreach (var s in SelectedIdsStrings.Split(','))
                {
                    int val;
                    if (int.TryParse(s, out val))
                    {
                        result.Add(val);
                    }
                }

                return result;
            }

        }

        public IRepository<T> Repository
        {
            get
            {
                return ServiceLocator.Current.GetInstance<IRepository<T>>();
            }
        }

        public override void Filter()
        {

            if (this.InitDate != null && this.EndDate != null)
            {
                this.Items = this.Repository.FindAll();

                if (typeof(IEntityBase).IsAssignableFrom(typeof(T)))
                {

                    this.Items =
                        this.Items.Where(
                            x =>
                            x.DateCreated >= this.InitDate.Value && x.DateCreated <= this.EndDate.Value);
                }
            }
            else
            {
                this.Items = new List<T>();
            }

            if (SelectedIds.Count > 0)
            {
                

                this.Items = from item in this.Items
                             let allow = this.SelectedIds.Contains(item.Id)
                             where allow
                             select item;
            }

            this.Items = this.Items.OrderBy(this.ListInfo.SortColumn, this.ListInfo.SortAscending);
        }
    }

    public class ExportModel<T, TId> : ExportModel where T : PersistentObjectWithTypedId<TId>, IEntityBase
    {
        public T Item { get; set; }
        public IQueryable<T> Items { get; set; }

        public IList<TId> SelectedIds
        {
            get
            {
                var result = new List<TId>();

                if (string.IsNullOrEmpty(this.SelectedIdsStrings))
                {
                    return result;
                }

                foreach (var s in this.SelectedIdsStrings.Split(','))
                {
                    Type tidType = typeof(TId);

                    var parseMethod = tidType.GetMethod("Parse");

                    if (parseMethod != null)
                    {
                        var result1 = parseMethod.Invoke(tidType, new[] { s });

                        result.Add((TId)result1);
                    }
                }

                return result;
            }

        }

        public IRepository<T> Repository
        {
            get
            {

                return ServiceLocator.Current.GetInstance<IRepository<T>>();
            }
        }

        public override void Filter()
        {
            var serializerProvider = ServiceLocator.Current.GetInstance<SerializerProvider>();
            var serializer = serializerProvider.GetSerializer<T>();
            var allItems = this.Repository.FindAll();
            
            try
            {
                var filters = new Dictionary<string, string>();
                if (this.InitDate != null) filters.Add("InitDate", this.InitDate.Value.ToUniversalTime().ToString());
                if (this.EndDate != null) filters.Add("EndDate", this.EndDate.Value.ToUniversalTime().ToString());
                filters.Add("ParentCode", this.ParentCode);
                filters.Add("NameOrCode", this.NameOrCode);
                filters.Add("CodeEntitytype", this.CodeEntitytype);

                allItems = (IQueryable<T>)serializer.GetItems(filters);
            }
            catch (Exception)
            {
                //ESTA PORCIÓN DE CODIGO PRODUCE UN ALTO CONSUMO DE MEMORIA
                allItems = FiltersOld(allItems).AsQueryable();

            }

            // Quitamos las entidades ocultas
            if (typeof(IHidden).IsAssignableFrom(typeof(T)))
            {
                allItems = allItems.Where(x => !((IHidden) x).Hidden);
            }

            // Filtramos por fecha de inicio
            if (this.InitDate != null)
            {
                if (typeof (IEntityBase).IsAssignableFrom(typeof (T)))
                {
                    allItems = allItems.Where(x => x.DateCreated.Date >= this.InitDate.Value.ToUniversalTime());
                }
            }

            // Filtramos por fecha de fin
            if (this.EndDate != null)
            {
                if (typeof(IEntityBase).IsAssignableFrom(typeof(T)))
                {
                    allItems = allItems.Where(x => x.DateCreated.Date <= this.EndDate.Value.ToUniversalTime());
                }
            }

            // Filtra los elementos según la versión de TRD especificada
            if (!string.IsNullOrEmpty(this.TrdVersionId))
            {
                Guid trdVersionIdGuid = Guid.Parse(this.TrdVersionId);
                var items = allItems.AsEnumerable();

                if (typeof(Organization).IsAssignableFrom(typeof(T)))
                {
                    items = items.Where(item =>
                        (item as Organization)?.Content?.TrdVersionId == trdVersionIdGuid);
                }
                else if (typeof(EntityTypeBase).IsAssignableFrom(typeof(T)))
                {
                    items = items.Where(item =>
                        (item as EntityTypeBase)?.TrdVersionId == trdVersionIdGuid);
                }
                else if (typeof(StaticContent).IsAssignableFrom(typeof(T)))
                {
                    items = items.Where(item =>
                        (item as StaticContent)?.TrdVersionId == trdVersionIdGuid);
                }

                allItems = items.AsQueryable();
            }

            this.Items = allItems;

           

            //se filtra para que solo cargue los file content de las imagenes de los tipos documentales en caso que la entidad sean files
            if (typeof(Core.Contents.File).IsAssignableFrom(typeof(T)))
            {
                this.Items = (from item in this.Items.AsEnumerable()
                            let file = item as Core.Contents.File
                              where file.RepositoryName == "ImageTypes"
                            select item).AsQueryable();
            }          
            
            // Si hay entidades seleccionadas, obtenemos lo esas
            if (SelectedIds.Count > 0)
            {
                this.Items = from item in this.Items
                             let allow = this.SelectedIds.Contains(item.Id)
                             where allow
                             select item;
            }

           this.Items = this.Items.OrderBy(this.ListInfo.SortColumn, this.ListInfo.SortAscending);

           // Este filtro solo lo usa carpetas
         
           this.ItemsCount = this.Items.Count();

        }

        private IEnumerable<T> FiltersOld(IQueryable<T> db)
        {
            var items = db.AsEnumerable();
            if (typeof(StaticContent).IsAssignableFrom(typeof(T)))
            {
                if (!string.IsNullOrEmpty(this.ParentCode))
                {

                    items = from item in items
                                 let sc = item as StaticContent
                                 let scs = sc.Parent as StaticContent
                                 where scs.Code.Contains(this.ParentCode)
                                 select item;

                    var serializerProvider = ServiceLocator.Current.GetInstance<SerializerProvider>();
                    var serializer = serializerProvider.GetSerializer<T>();
                    var allReference = serializer.FindReferences(this.ParentCode);

                    IEnumerable<object> references;

                    if (allReference != null)
                    {

                        references = from item in allReference
                                     where item != null
                                     select item;
                        var list = items.ToList();
                        foreach (T item in references)
                        {

                            list.Add(item);
                        }
                        this.Items = list.AsQueryable();
                    }


                }
                if (!string.IsNullOrEmpty(this.NameOrCode))
                {
                    items = from item in items
                                 let sc = item as StaticContent
                                 where sc.Name.Contains(this.NameOrCode) || sc.Code.Contains(this.NameOrCode)
                                 select item;
                }

                if (!string.IsNullOrEmpty(this.CodeEntitytype))
                {
                    items = from item in items
                            let sc = item.GetType().GetProperty("EntityType").GetValue(item, null) as EntityTypeBase
                                 where sc.Code.Contains(CodeEntitytype)
                                 select item;
                }
            }

            //se filtra para que solo traiga las correspodientes al tipo en caso de que sean organizaciones
            if (this.OrganizationType != null && typeof(Organization).IsAssignableFrom(typeof(T)))
            {
                items = (from item in items
                              let organization = item as Organization
                              where organization.OrganizationType == this.OrganizationType
                              select item);
            }

           return items;
        }
    }

    public class ExportModelAclCacheEntry<T, TId> : ExportModel where T : PersistentObjectWithTypedId<TId>, IEntityBase
    {
        public T Item { get; set; }
        public IEnumerable<AclCacheEntry> Items { get; set; }

        public IList<TId> SelectedIds
        {
            get
            {
                var result = new List<TId>();

                if (string.IsNullOrEmpty(this.SelectedIdsStrings))
                {
                    return result;
                }

                foreach (var s in this.SelectedIdsStrings.Split(','))
                {
                    Type tidType = typeof(TId);

                    var parseMethod = tidType.GetMethod("Parse");

                    if (parseMethod != null)
                    {
                        var result1 = parseMethod.Invoke(tidType, new[] { s });

                        result.Add((TId)result1);
                    }
                }

                return result;
            }

        }

        public IRepository<T> Repository
        {
            get
            {

                return ServiceLocator.Current.GetInstance<IRepository<T>>();
            }
        }

        public override void Filter()
        {
            var serializerProvider = ServiceLocator.Current.GetInstance<SerializerProvider>();

            var serializer = serializerProvider.GetSerializer<T>();

            var allItems = serializer.FindItems();

            if (allItems == null)
            {
                allItems = this.Repository.FindAll();
            }

            IEnumerable<T> contents = ((IEnumerable<T>)allItems);

            // Quitamos las entidades ocultas
            if (typeof(IHidden).IsAssignableFrom(typeof(T)))
            {
                contents = contents.Where(x => !((IHidden)x).Hidden);
            }

            // Filtramos por fecha de inicio
            if (this.InitDate != null)
            {
                if (typeof(IEntityBase).IsAssignableFrom(typeof(T)))
                {
                    contents = contents.Where(x => x.DateCreated.Date >= this.InitDate.Value);
                }
            }

            if (typeof(StaticContent).IsAssignableFrom(typeof(T)))
            {
                if (!string.IsNullOrEmpty(this.NameOrCode))
                {
                    contents = from item in contents
                                 let sc = item as StaticContent
                                 where sc.Name.Contains(this.NameOrCode) || sc.Code.Contains(this.NameOrCode)
                                 select item;
                }

                if (!string.IsNullOrEmpty(this.CodeEntitytype))
                {
                    contents = from item in contents
                                 let sc = item.GetType().GetProperty("EntityType").GetValue(item, null) as EntityTypeBase
                                 where sc.Code.Contains(CodeEntitytype)
                                 select item;
                }
            }


            // Filtramos por fecha de fin
            if (this.EndDate != null)
            {
                if (typeof(IEntityBase).IsAssignableFrom(typeof(T)))
                {
                    contents = contents.Where(x => x.DateCreated.Date <= this.EndDate.Value);
                }
            }

            // Si hay entidades seleccionadas, obtenemos lo esas
            if (SelectedIds.Count > 0)
            {
                //contents = from item in contents
                //           let allow = this.SelectedIds.Contains(item.Id)
                //           where allow
                //           select item;
                contents = contents.Where(item => SelectedIds.Contains(item.Id));

            }
            else
            {
                // Filtra los elementos según la versión de TRD especificada
                if (!string.IsNullOrEmpty(this.TrdVersionId))
                {
                    Guid trdVersionIdGuid = Guid.Parse(this.TrdVersionId);
                    var items = contents.AsEnumerable();

                    if (typeof(Organization).IsAssignableFrom(typeof(T)))
                    {
                        items = items.Where(item =>
                            (item as Organization)?.Content?.TrdVersionId == trdVersionIdGuid);
                    }
                    else if (typeof(EntityTypeBase).IsAssignableFrom(typeof(T)))
                    {
                        items = items.Where(item =>
                            (item as EntityTypeBase)?.TrdVersionId == trdVersionIdGuid);
                    }
                    else if (typeof(StaticContent).IsAssignableFrom(typeof(T)))
                    {
                        items = items.Where(item =>
                            (item as StaticContent)?.TrdVersionId == trdVersionIdGuid);
                    }

                    contents = items.AsQueryable();
                }
            }

            contents = contents.OrderBy(this.ListInfo.SortColumn, this.ListInfo.SortAscending);


            contents = (serializer.Filter(contents) as IEnumerable<T>);
            var permission = new List<AclCacheEntry>();

            //Recorremos las entidades para extraer sus permisos
            foreach (var content in contents)
            {
                var authorizationService = ServiceLocator.Current.GetInstance<IAuthorizationService>();
                var staticContents = new List<StaticContent> { content as StaticContent };
                var roles = authorizationService.FindAllRolesWithPermissions(staticContents);
                var aclEntries = staticContents[0].AclEntries.ToList();
                foreach (var role in roles)
                {
                    var aclRoleEntries = aclEntries.Where(x => x.Role == role); ;
                    permission.AddRange(aclRoleEntries);
                }
            }
            this.Items = permission;
        }

        public void PermissionFilter()
        {
            var serializerProvider = ServiceLocator.Current.GetInstance<SerializerProvider>();

            var serializer = serializerProvider.GetSerializer<T>();

            var allContentsItems = serializer.FindItems();

            if (allContentsItems == null)
            {
                allContentsItems = this.Repository.FindAll();
            }

            IEnumerable<T> contentPermissionsItems = ((IEnumerable<T>)allContentsItems).ToList();

            // Quitamos las entidades ocultas
            if (typeof(IHidden).IsAssignableFrom(typeof(T)))
            {
                contentPermissionsItems = contentPermissionsItems.Where(x => !((IHidden)x).Hidden);
            }

            // Filtramos por fecha de inicio
            if (this.InitDate != null)
            {
                if (typeof(IEntityBase).IsAssignableFrom(typeof(T)))
                {
                    contentPermissionsItems = contentPermissionsItems.Where(x => x.DateCreated.Date >= this.InitDate.Value);
                }
            }

            if (typeof(StaticContent).IsAssignableFrom(typeof(T)))
            {
                if (!string.IsNullOrEmpty(this.NameOrCode))
                {
                    contentPermissionsItems = from item in contentPermissionsItems
                                              let sc = item as StaticContent
                                              where sc.Name.Contains(this.NameOrCode) || sc.Code.Contains(this.NameOrCode)
                                              select item;
                }

                if (!string.IsNullOrEmpty(this.CodeEntitytype))
                {
                    contentPermissionsItems = from item in contentPermissionsItems
                                              let sc = item.GetType().GetProperty("EntityType").GetValue(item, null) as EntityTypeBase
                                              where sc.Code.Contains(CodeEntitytype)
                                              select item;
                }
            }


            // Filtramos por fecha de fin
            if (this.EndDate != null)
            {
                if (typeof(IEntityBase).IsAssignableFrom(typeof(T)))
                {
                    contentPermissionsItems = contentPermissionsItems.Where(x => x.DateCreated.Date <= this.EndDate.Value);
                }
            }


            // Si hay entidades seleccionadas, obtenemos lo esas
            if (SelectedIds.Count > 0)
            {
                contentPermissionsItems = from item in contentPermissionsItems
                                          let allow = this.SelectedIds.Contains(item.Id)
                                          where allow
                                          select item;
            }

            contentPermissionsItems = contentPermissionsItems.OrderBy(this.ListInfo.SortColumn, this.ListInfo.SortAscending);

            contentPermissionsItems = (serializer.Filter(contentPermissionsItems) as IEnumerable<T>);
        }

    }

    public class ExportModelNotEntityBase<T, TId> : ExportModel where T : PersistentObjectWithTypedId<TId>
    {
        public T Item { get; set; }
        public IEnumerable<T> Items { get; set; }

        public IList<TId> SelectedIds
        {
            get
            {
                var result = new List<TId>();

                if (string.IsNullOrEmpty(this.SelectedIdsStrings))
                {
                    return result;
                }

                foreach (var s in this.SelectedIdsStrings.Split(','))
                {
                    Type tidType = typeof(TId);

                    try
                    {
                        result.Add((TId)Convert.ChangeType(s, tidType));
                    }
                    catch (Exception)
                    {
                        var parseMethod = tidType.GetMethod("Parse");

                        if (parseMethod != null)
                        {
                            var result1 = parseMethod.Invoke(tidType, new[] { s });

                            result.Add((TId)result1);
                        }
                    }


                }

                return result;
            }

        }

        public IRepository<T> Repository
        {
            get
            {

                return ServiceLocator.Current.GetInstance<IRepository<T>>();
            }
        }

        public override void Filter()
        {
            var serializerProvider = ServiceLocator.Current.GetInstance<SerializerProvider>();

            var serializer = serializerProvider.GetSerializer<T>();

            var allItems = serializer.FindItems();

            if (allItems == null)
            {
                allItems = this.Repository.FindAll();
            }

            this.Items = ((IEnumerable<T>)allItems).ToList();

            // Quitamos las entidades ocultas
            if (typeof(IHidden).IsAssignableFrom(typeof(T)))
            {
                this.Items = this.Items.Where(x => !((IHidden)x).Hidden);
            }


            // Si hay entidades seleccionadas, obtenemos lo esas
            if (SelectedIds.Count > 0)
            {
                this.Items = from item in this.Items
                             let allow = this.SelectedIds.Contains(item.Id)
                             where allow
                             select item;
                Items = Items.ToList();
            }

            //se filtra para que solo cargue los file content de las imagenes de los tipos documentales en caso que la entidad sean files
            if (typeof(Core.Contents.File).IsAssignableFrom(typeof(T)))
            {
                this.Items = from item in this.Items
                             let file = item as Core.Contents.File
                             where file.RepositoryName == "ImageTypes"
                             select item;
            }


            if (SelectedIds.Count == 0 && typeof(MenuEntry).IsAssignableFrom(typeof(T)))
            {
                var siteService = ServiceLocator.Current.GetInstance<ISiteService>();
                int.TryParse(this.SiteWeb, out int idSiteWeb);
                var site = siteService.GetSiteView(idSiteWeb);
                if (!string.IsNullOrEmpty(this.SiteWeb))
                {
                    if (site != null)
                    {
                        var childrens = GetRecursiveChildren(site.Menus);
                        this.Items = from item in this.Items
                                     let menu = item as MenuEntry
                                     where childrens.Contains(menu)
                                     select item;
                    }

                }

                if (!string.IsNullOrEmpty(this.SiteWebModule))
                {
                    if (site != null)
                    {
                        int.TryParse(this.SiteWebModule, out int idSiteWebModule);
                        var menuSelect = site.Menus.Where(y => y.Id == idSiteWebModule).ToList();
                        var childrens = GetRecursiveChildren(menuSelect);
                        this.Items = from item in this.Items
                                     let menu = item as MenuEntry
                                     where childrens.Contains(menu)
                                     select item;

                    }

                }
                //this.Items = from item in this.Items
                //             let menu = item as MenuEntry
                //             where menu. == "ImageTypes"
                //             select item;
            }

            this.Items = this.Items.OrderBy(this.ListInfo.SortColumn, this.ListInfo.SortAscending);


            this.Items = (serializer.Filter(this.Items) as IEnumerable<T>);
        }

        public IEnumerable<MenuEntry> GetRecursiveChildren(IList<Menu> menus)
        {
            var allDescendants = new List<MenuEntry>();

            foreach (var menu in menus)
            {
                if (menu.RootEntry != null)
                {
                    allDescendants.Add(menu.RootEntry);
                    GetChildrenRecursive(menu.RootEntry, allDescendants);
                }
            }

            return allDescendants;
        }

        private void GetChildrenRecursive(MenuEntry parent, List<MenuEntry> accumulator)
        {
            var siteService = ServiceLocator.Current.GetInstance<ISiteService>();

            var childrens = siteService.FindAllMenuEntries().Where(x => x.Parent == parent);

            foreach (var child in childrens)
            {
                accumulator.Add(child);
                GetChildrenRecursive(child, accumulator);
            }
        }


    }

    

}
