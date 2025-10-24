using System;
using System.Collections.Generic;
using System.Linq;
using Adapting.Archivo.Services;
using Adapting.Common.Interfaces;
using Adapting.Common.Util;
using Adapting.Core.Membership;
using Adapting.Core.Tasks;
using Microsoft.Practices.ServiceLocation;

namespace Adapting.Archivo.Models
{
    using Adapting.Document.Domain;
    
    public class PendingTaskFilter:IViewFilter<Task>
    {
        public string FilterString { get; set; }
        public IList<Document> Documents { get; set; }
        public int PageSize { get; set; }
        public Role Role { get; set; }
        public IList<Role> Roles { get; set; }
        public Organization EntidadProductora { get; set; }
        public IList<Organization> Organizations { get; set; }
        public User User { get; set; }
        public IList<User> Users { get; set; }
        public Core.Web.Models.Tasks.SelectedRoleType SelectedRoleType { get; set; }
        public bool IsArchived { get; set; }
        public bool IsExpired { get; set; }
        public bool IsCompleted { get; set; }
        public TaskCategory CurrentCategory { get; set; }
        public IList<TaskCategory> Categories { get; set; }
        public TaskState CurrentState { get; set; }
        public bool ShowAll { get; set; }
        public IDictionary<string, string> States { get; set; }

        public void Validate()
        {
            
        }

        public IEnumerable<Task> Apply(IEnumerable<Task> collection)
        {
            var userService = ServiceLocator.Current.GetInstance<IUserService>();
            var taskService = ServiceLocator.Current.GetInstance<ITaskService>();
            if (IsActive)
            {
                collection = taskService.FindAllTasks();
            }
            if (!string.IsNullOrEmpty(FilterString))
            {   
                collection =
                    collection.Where(
                        x => x.Name.SingleString.RemoveAccentsAndLowercase().Contains(FilterString.RemoveAccentsAndLowercase()));
            }

            if (Role != null)
            {
                collection = collection.Where(x => x.Roles.Contains(Role));
            }

            if (User != null)
            {
                var userRol = userService.GetRole(string.Format("u{0}", this.User.Id));
                collection = collection.Where(x => x.Roles.Contains(userRol));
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
           
           
            return collection;
        }

        public bool ShowFullFilter
        {
            get
            {
                return (this.CurrentState != TaskState.PendingNotArchived || this.IsExpired || this.Role != null || CurrentCategory != null);
            }
        }

        public bool IsActive
        {
            get {return (EntidadProductora != null); }
        }
    }

    public enum SelectedRoleType
    {
        Role,
        UserRole,
        OrganizationRole
    }   
}
    