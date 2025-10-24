namespace Adapting.Network.Models.Membership
{
    using Core.Web.Models;
    using NHibernate.Validator.Engine;

    public class LoginViewModel : ViewModel
    {
        public string UserName { get; set; }
        public string Password { get; set; }
        public bool RememberMe { get; set; }
        public string Reason { get; set; }
        public bool IsValid { get; set; }
        public bool TotpIsValid { get; set; }
        public string token { get; set; }



        public LoginViewModel()
        {
            IsValid = false;
        }

        public override int Id
        {
            get { return 0; }
        }

        public override InvalidValue[] Validate()
        {
            return new InvalidValue[] {};
        }

        public override void Validate(System.Web.Mvc.Controller controller)
        {
            if (string.IsNullOrEmpty(this.UserName))
            {
                controller.ModelState.AddModelError("userName", "Debe introducir un nombre de usuario");
            }

            if (string.IsNullOrEmpty(this.Password))
            {
                controller.ModelState.AddModelError("password", "Debe introducir una contraseña");
            }
        }
    }
}