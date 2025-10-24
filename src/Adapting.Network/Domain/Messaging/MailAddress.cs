namespace Adapting.Network.Domain.Messaging
{
    using Common.Messaging;

    public class MailAddress : ISingleAddress
    {
        public string Name { get; private set; }
        public string Address { get; private set; }


        public MailAddress(string name, string address)
        {
            this.Name = name;
            this.Address = address;
        }

        public override bool Equals(object obj)
        {
            var compareTo = obj as MailAddress;

            if (compareTo != null)
            {
                if (this.Address == compareTo.Address)
                {
                    return true;
                }
            }

            return false;
        }
    }
}