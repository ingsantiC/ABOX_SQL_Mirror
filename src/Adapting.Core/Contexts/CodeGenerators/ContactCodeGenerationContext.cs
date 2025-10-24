namespace Adapting.Network.Services.CodeGenerators.Context
{
    using Adapting.Common.Interfaces;
    using Adapting.Core.Membership;

    public class ContactCodeGenerationContext: ICodeGenerationContext
    {
        public IUserService UserService { get; set; }

        public ContactCodeGenerationContext(IUserService userService)
        {
            this.UserService = userService;
        }
    }
}
