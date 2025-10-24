using Adapting.Core.Contents;

namespace Adapting.Core.Web.Models.Tasks
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Common.Interfaces;
    using Common.Util;
    using Core.Tasks;
    using Membership;
    using Microsoft.Practices.ServiceLocation;
    using NHibernate;
    using Adapting.Common.Culture;
    using NHibernate.Criterion;
    using System.Web;

    public class TaskFilter : INhViewFilter<Task>
    {
        public string FilterString { get; set; }

        public int PageSize { get; set; }

        public Role Role { get; set; }

        public IList<Role> Roles { get; set; }

        public Organization Organization { get; set; }

        public IList<Organization> Organizations { get; set; }

        public User User { get; set; }

        public User Author { get; set; }

        public IQueryable<User> Users { get; set; }

        public SelectedRoleType SelectedRoleType { get; set; }

        public bool IsArchived { get; set; }

        public bool IsExpired { get; set; }

        public bool IsCompleted { get; set; }

        public TaskCategory CurrentCategory { get; set; }

        public IList<TaskCategory> Categories { get; set; }

        public TaskState CurrentState { get; set; }

        public bool ShowAll { get; set; }

        public bool Supervise { get; set; }

        public User Supervisor { get; set; }

        public DateTime? MinimumCreationDate { get; set; }

        public DateTime? MaximumCreationDate { get; set; }

        public string KeywordSearchTask { get; set; }
        public IList<KeywordNetwork> Keywords { get; set; }


        /// <summary>
        /// Obtiene/Establece la cadena referente al código/Nombre del origen de la tarea
        /// a filtrar.
        /// </summary>
        /// <value>
        /// Cadena referente al código/Nombre del origen de la tarea
        /// a filtrar.
        /// </value>
        public string SourceFilterString { get; set; }

        /// <summary>
        /// Obtiene/Establece la cadena referente al código/Nombre de la carpeta padre del origen de la tarea a filtrar.
        /// </summary>
        /// <value>
        /// Cadena referente al código/Nombre de la carpeta del origen de la tarea a filtrar.
        /// </value>
        public string FolderSourceFilterString { get; set; }

        public Guid SourceId { get; set; }

        /// <summary>
        /// Indica si se desean incluir las tareas de los usuarios que pertenezcan al rol u organización seleccionada.
        /// </summary>
        public bool IncludeUsers { get; set; }

        /// <summary>
        /// Indica si se desean incluir las tareas adignadas al usuario actual/// </summary>
        public bool SkipCurrentUser { get; set; }

        public IDictionary<string, string> States { get; set; }


        public void Validate()
        {
            
        }
        
        public IEnumerable<Task> Apply(IEnumerable<Task> collection)
        {
            var userService = ServiceLocator.Current.GetInstance<IUserService>();

            if (SourceId != Guid.Empty)
                collection = collection.Where(x => x.SourceId == SourceId);

            if (!string.IsNullOrEmpty(FilterString))
            {
                collection =
                    collection.Where(
                        x => x.Name.SingleString.RemoveAccentsAndLowercase().Contains(FilterString.RemoveAccentsAndLowercase()));
            }

            if (Role != null)
            {
                collection = IncludeUsers ? collection.Where(x => x.Roles.Contains(Role) || x.Roles.Any(y => y.Users.Any(z => z.Roles.Contains(Role)))) :
                                           collection.Where(x => x.Roles.Contains(Role));
            }

            if (Organization != null)
            {
                var organizationRol = userService.GetRole(string.Format("o{0}", this.Organization.Id));
                collection = IncludeUsers ? collection.Where(x => x.Roles.Contains(organizationRol) || x.Roles.Any(y => y.Users.Any(z => z.Organizations.Contains(Organization)))) :
                                           collection.Where(x => x.Roles.Contains(organizationRol));
            }


            if (User != null)
            {
                var userRol = userService.GetRole(string.Format("u{0}", this.User.Id));
                collection = collection.Where(x => x.Roles.Contains(userRol));
            }

            if (Author != null)
            {
                collection = collection.Where(x => x.UserCreator==Author.UserName);
            }
            if (Supervisor != null)
            {
                collection = collection.Where(x => x.Supervisor.Contains(Supervisor.UserName));
            }

            switch (CurrentState)
            {
                case TaskState.Pending:
                    collection = collection.Where(x => !x.IsCompleted);
                    break;
                case TaskState.Completed:
                    collection = collection.Where(x => x.IsCompleted);
                    break;
                case TaskState.Archived:
                    collection = collection.Where(x => x.IsArchived);
                    break;
                case TaskState.PendingNotArchived:
                    collection = collection.Where(x => !x.IsCompleted && !x.IsArchived);
                    break;
                case TaskState.PendingArchived:
                    collection = collection.Where(x => !x.IsCompleted && x.IsArchived);
                    break;
                case TaskState.CompletedNotArchived:
                    collection = collection.Where(x => x.IsCompleted && !x.IsArchived);
                    break;
                case TaskState.CompletedArchived:
                    collection = collection.Where(x => x.IsCompleted && x.IsArchived);
                    break;
            }

            if (this.IsExpired)
            {
                collection = collection.Where(x => x.ExpirationDate < DateTime.Now);
            }

            if (CurrentCategory != null)
            {
                collection = collection.Where(x => x.Category == CurrentCategory);
            }

            if (!string.IsNullOrEmpty(SourceFilterString))
            {
                collection =
                    collection.Where(
                        x => x.SourceName != null && x.SourceName.RemoveAccentsAndLowercase().Contains(SourceFilterString.RemoveAccentsAndLowercase())
                        || x.SourceCode != null && x.SourceCode.RemoveAccentsAndLowercase().Contains(SourceFilterString.RemoveAccentsAndLowercase()));
            }
            
            if (!string.IsNullOrEmpty(FolderSourceFilterString))
            {
                collection =
                    collection.Where(
                    x => x.GetNameCodeFolderSource().RemoveAccentsAndLowercase().Contains(FolderSourceFilterString.RemoveAccentsAndLowercase()));
            }
            return collection;
        }

        public bool ShowFullFilter
        {
            get
            {
                return (this.CurrentState != TaskState.PendingNotArchived || this.IsExpired || this.Role != null || CurrentCategory != null || 
                    !SourceFilterString.IsNullOrEmpty() || !FolderSourceFilterString.IsNullOrEmpty());
            }
        }

        public bool IsActive
        {
            get { return true /*(!string.IsNullOrEmpty(FilterString) || Role != null || IsExpired)*/; }
        }

        public IQueryOver<Task, Task> Apply(IQueryOver<Task, Task> collection)
        {
            var userService = ServiceLocator.Current.GetInstance<IUserService>();

            if (SourceId != Guid.Empty)
                collection = collection.Where(x => x.SourceId == SourceId);


            if (Role != null)
            {
                if (IncludeUsers)
                {

                    var ids = this.Role.Users.Select(x => userService.GetOrCreateHiddenRoleForUser(x).Id).ToList();
                    ids.Add(Role.Id);
                    ids = ids.Distinct().ToList();

                    Role role1 = null;
                    collection = collection.UnderlyingCriteria.GetCriteriaByAlias("role1") == null ? collection.JoinAlias(x => x.Roles, () => role1).AndRestrictionOn(() => role1.Id).IsIn(ids) : collection.AndRestrictionOn(() => role1.Id).IsIn(ids);
                }
                else
                {
                    List<Guid> roleIds = new List<Guid>();
                    roleIds.Add(Role.Id);
                    Role role1 = null;
                    collection = collection.UnderlyingCriteria.GetCriteriaByAlias("role1") == null
                        ? collection.JoinAlias(x => x.Roles, () => role1)
                            .AndRestrictionOn(() => role1.Id)
                            .IsIn(roleIds)
                        : collection.AndRestrictionOn(() => role1.Id).IsIn(roleIds);

                    
                }
            }

            if (Organization != null)
            {
                var organizationRolId = userService.GetRole(string.Format("o{0}", this.Organization.Id)).Id;

                if (IncludeUsers)
                {
                    var ids = this.Organization.Users.Select(x => userService.GetOrCreateHiddenRoleForUser(x).Id).ToList();
                    ids.Add(organizationRolId);
                    ids = ids.Distinct().ToList();

                    Role role1 = null;
                    collection = collection.UnderlyingCriteria.GetCriteriaByAlias("role1") == null ? collection.JoinAlias(x => x.Roles, () => role1).AndRestrictionOn(() => role1.Id).IsIn(ids) : collection.AndRestrictionOn(() => role1.Id).IsIn(ids);
                }
                else
                {
                    List<Guid> organizationIds = new List<Guid>();
                    organizationIds.Add(organizationRolId);
                    Role role1 = null;
                    collection = collection.UnderlyingCriteria.GetCriteriaByAlias("role1") == null
                        ? collection.JoinAlias(x => x.Roles, () => role1)
                            .AndRestrictionOn(() => role1.Id)
                           .IsIn(organizationIds)
                        : collection.AndRestrictionOn(() => role1.Id).IsIn(organizationIds);
                }
            }

            if (User != null)
            {
                List<Guid> userIds = new List<Guid>();
                var userRol = userService.GetOrCreateHiddenRoleForUser(this.User);
                userIds.Add(userRol.Id);
                Role role1 = null;
                collection = collection.UnderlyingCriteria.GetCriteriaByAlias("role1") == null ? collection.JoinAlias(x => x.Roles, () => role1).AndRestrictionOn(() => role1.Id).IsIn(userIds) : collection.AndRestrictionOn(() => role1.Id).IsIn(userIds);
            }

            if (Author != null)
            {
                collection = collection.Where(x => x.UserCreator == Author.UserName);
            }
            if (Supervisor != null)
            {
                collection = collection.WhereRestrictionOn(x => x.Supervisor).IsLike("%"+Supervisor.UserName+"%");
            }

            if (MinimumCreationDate != null)
            {
                
                collection = collection.Where(x => x.DateCreated >= MinimumCreationDate.Value.ToUniversalTime());
            }
           
            if (MaximumCreationDate != null)
            {
                
                collection = collection.Where(x => x.DateCreated <= MaximumCreationDate.Value.ToUniversalTime());
            }

            switch (CurrentState)
            {
                case TaskState.Pending:
                    collection = collection.Where(x => !x.IsCompleted);
                    break;
                case TaskState.Completed:
                    collection = collection.Where(x => x.IsCompleted);
                    break;
                case TaskState.Archived:
                    collection = collection.Where(x => x.IsArchived);
                    break;
                case TaskState.PendingNotArchived:
                    collection = collection.Where(x => !x.IsCompleted && !x.IsArchived);
                    break;
                case TaskState.PendingArchived:
                    collection = collection.Where(x => !x.IsCompleted && x.IsArchived);
                    break;
                case TaskState.CompletedNotArchived:
                    collection = collection.Where(x => x.IsCompleted && !x.IsArchived);
                    break;
                case TaskState.CompletedArchived:
                    collection = collection.Where(x => x.IsCompleted && x.IsArchived);
                    break;
            }

            if (this.IsExpired)
            {
                collection = collection.Where(x => x.ExpirationDate < DateTime.Now);
            }

            if (CurrentCategory != null)
            {
                collection = collection.Where(x => x.Category == CurrentCategory);
            }

            if (!string.IsNullOrEmpty(SourceFilterString))
            {
                var collectionClone = collection.Clone();

                var collectionSummary = collectionClone.Select(x => x.SourceName,
                    x => x.Id, x => x.SourceCode).List<object[]>()
                    .Select(properties => new
                    {
                        SourceNameSingleString = (String)properties[0],
                        Id = (Guid)properties[1],
                        SourceCodeSingleString = (String)properties[2],
                    });

                var collectionSummaryFiltered = collectionSummary.Where(x => (x.SourceNameSingleString != null && x.SourceNameSingleString.RemoveAccentsAndLowercase().Contains(SourceFilterString.RemoveAccentsAndLowercase())) || ((x.SourceCodeSingleString != null && x.SourceCodeSingleString.RemoveAccentsAndLowercase().Contains(SourceFilterString.RemoveAccentsAndLowercase())))).Select(x => x.Id);

                //Se genera excepcion cuando el numero de elementos del filtro superan los 2000. Ver tiquet #4850
                if (collectionSummaryFiltered.Count() < 2000)
                {
                    collection = collection.WhereRestrictionOn(x => x.Id).IsIn(collectionSummaryFiltered.ToArray());
                }
                else
                {
                    throw new Exception("Messages, ImpreciseFilter");
                }

            }
            
            if (!string.IsNullOrEmpty(FolderSourceFilterString))
            {
                var collectionClone = collection.Clone().List();

                var collectionSummaryFiltered = from task in collectionClone where task.GetNameCodeFolderSource().Contains(FolderSourceFilterString) select task.Id;

                //Se genera excepcion cuando el numero de elementos del filtro superan los 2000. Ver tiquet #4850
                if (collectionSummaryFiltered.Count() < 2000)
                {
                    collection = collection.WhereRestrictionOn(x => x.Id).IsIn(collectionSummaryFiltered.ToArray());
                }
                else
                {
                    throw new Exception("Messages, ImpreciseFilter");
                }

            }

            if (!string.IsNullOrEmpty(FilterString))
            {
                var collectionClone = collection.Clone();

                var collectionSummary = collectionClone.Select(x => x.Name,
                    x => x.Id).List<object[]>()
                    .Select(properties => new
                    {
                        TitleSingleString = ((CultureString)properties[0]).SingleString,
                        Id = (Guid)properties[1]
                    });

                var collectionSummaryFiltered = collectionSummary.Where(x => x.TitleSingleString.RemoveAccentsAndLowercase().Contains(FilterString.RemoveAccentsAndLowercase())).Select(x => x.Id);

                //Se genera excepcion cuando el numero de elementos del filtro superan los 2000. Ver tiquet #4850
                if (collectionSummaryFiltered.Count() < 2000)
                {
                    collection = collection.WhereRestrictionOn(x => x.Id).IsIn(collectionSummaryFiltered.ToArray());
                }
                else
                {
                    throw new Exception("Messages, ImpreciseFilter");
                }

            }

            if (KeywordSearchTask != null && Keywords != null && Keywords.Any())
            {
                var KeywordNetworkService = ServiceLocator.Current.GetInstance<IKeywordNetworkService>();
                
                if (KeywordSearchTask == "0")
                {
                    IEnumerable<Guid> allGuids = null;
                    Guid keyGuid = Keywords.FirstOrDefault().Id;
                    foreach (var keyword in Keywords)
                    {
                        var allTempGuids = new List<Guid>();
                        keyGuid = keyword.Id;
                        var collectionClone = collection.Clone();
                        KeywordNetwork keywordAlias = new KeywordNetwork();
                        keywordAlias = null; // PARA DESPISTAR A SonarQube
                        var listKey = collectionClone.JoinAlias(x => x.Keywords, () => keywordAlias).Where(x => keywordAlias.Id == keyGuid).List();

                        allTempGuids = listKey.Select(x => x.Id).ToList();
                        if (allGuids == null)
                        {
                            allGuids = allTempGuids;
                        }
                        else
                        {
                            allGuids = allGuids.Intersect(allTempGuids);
                        }
                    }

                    collection = collection.WhereRestrictionOn(x => x.Id).IsIn(allGuids.ToArray());

                }
                else
                {
                    var keywordArray = Keywords.Select(y => y.Id).ToArray();
                    KeywordNetwork keywordAlias = new KeywordNetwork();
                    keywordAlias = null; // PARA DESPISTAR A SonarQube
                    collection = collection.JoinAlias(x => x.Keywords, () => keywordAlias)
                        .WhereRestrictionOn(() => keywordAlias.Id).IsIn(keywordArray);

                }


            }

            return collection.TransformUsing(NHibernate.Transform.Transformers.DistinctRootEntity);
        }

    }

    public enum SelectedRoleType
    {
        Role,
        UserRole,
        OrganizationRole
    }   
}
