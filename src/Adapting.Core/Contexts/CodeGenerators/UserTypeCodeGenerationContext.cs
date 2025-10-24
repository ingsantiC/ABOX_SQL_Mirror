namespace Adapting.Network.Services.CodeGenerators.Context
{
    using Common.Interfaces;
    using Core.Membership;

    public class UserTypeCodeGenerationContext : ICodeGenerationContext
    {
        public IUserService UserService { get; set; }

        public UserTypeCodeGenerationContext(IUserService userService)
        {
            this.UserService = userService;
        }
    }
}
