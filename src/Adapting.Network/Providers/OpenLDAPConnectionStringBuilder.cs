using System;


namespace Adapting.Network.Providers
{
    public class OpenLDAPConnectionStringBuilder
    {
        public OpenLDAPConnectionStringBuilder(string connectionString)
        {
            if (!string.IsNullOrEmpty(connectionString))
            {
                var props = connectionString.Split(';');

                foreach (var item in props)
                {
                    if (item.Split('=')?.Length == 2)
                    {
                        var propertyInfo = this.GetType().GetProperty(item.Split('=')[0].Trim());

                        if (propertyInfo != null)
                        {                           
                            propertyInfo.SetValue(this, item.Split('=')[1].Trim(),null);
                        }
                    }
                    else
                    {
                        DOMAIN = item;
                    }
                }
            }
          
            
        }

        public bool IsValid()
        {
            if (string.IsNullOrEmpty(this.URL) || string.IsNullOrEmpty(this.DOMAIN) || string.IsNullOrEmpty(this.fullyQualifiedDnsHostName))
            {
                return false;
            }
            if (string.IsNullOrEmpty(this.connectionless))
            {
                return false;
            }
            return true;
        }

        public string URL { get; set; }
        public string DOMAIN { get; set; }

        public string fullyQualifiedDnsHostName { get; set; }
        public string connectionless { get; set; }
    }
}
