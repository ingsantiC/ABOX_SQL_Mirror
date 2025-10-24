namespace Adapting.Network.Settings
{
    using Microsoft.Practices.ServiceLocation;

    public class NetworkSettings : INetworkSettings
    {
        public static INetworkSettings Current
        {
            get
            {
                return ServiceLocator.Current.GetInstance<INetworkSettings>();
            }
        }

        public void UpdateSettings()
        {
            // TODO :: Debería funcionar como el resto
        }
    }
}
