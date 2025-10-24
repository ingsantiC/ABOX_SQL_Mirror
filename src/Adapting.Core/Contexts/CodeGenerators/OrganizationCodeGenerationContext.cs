namespace Adapting.Core.Contexts.CodeGenerators
{
    using Common.Interfaces;
    using Membership;

    public class OrganizationCodeGenerationContext : ICodeGenerationContext
    {
         public IUserService UserService { get; set; }

         public Organization Parent { get; set; }

         public OrganizationType OrganizationType { get; set; }

         public OrganizationCodeGenerationContext(IUserService userService)
        {
            this.UserService = userService;
        }

         public OrganizationCodeGenerationContext(IUserService userService, Organization parent)
         {
             this.UserService = userService;
             Parent = parent;
         }

         public OrganizationCodeGenerationContext(IUserService userService, OrganizationType organizationType)
         {
             this.UserService = userService;
             this.OrganizationType = organizationType;
         }

         public OrganizationCodeGenerationContext(IUserService userService, Organization parent, OrganizationType organizationType)
         {
             this.UserService = userService;
             Parent = parent;
             this.OrganizationType = organizationType;
         }
    }
}
