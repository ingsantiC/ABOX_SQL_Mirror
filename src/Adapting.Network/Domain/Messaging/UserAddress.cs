namespace Adapting.Network.Domain.Messaging
{
    using Common.Messaging;
    using Core.Membership;

    public class UserAddress : ISingleAddress
    {
        public string Name { get; private set; }
        public string Address { get; private set; }

        public UserAddress(User user)
        {
            this.Name = GetUserMailName(user);
            this.Address = user.Email;
        }

        public UserAddress(string mail)
        {
            this.Name = string.Empty;
            this.Address = mail;
        }

        public override bool Equals(object obj)
        {
            return this.Address == ((UserAddress) obj).Address;            
        }

        private string GetUserMailName(User user)
        {
            return string.IsNullOrEmpty(user.LastName)
                       ? user.FirstName
                       : string.Format("{0} {1}", user.FirstName, user.LastName);
        }
    }
}
