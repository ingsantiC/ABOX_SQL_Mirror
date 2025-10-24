namespace Adapting.Common.Util
{
    using System;
    using System.Diagnostics.CodeAnalysis;
    using System.Globalization;
    using System.Linq;
    using System.Net;
    using System.Net.NetworkInformation;
    using System.Net.Sockets;
    using System.Runtime.InteropServices;

    /// <summary>
    /// Clase de apoyo para funciones de red de bajo nivel.
    /// </summary>
    public static class NetworkHelper
    {
        /// <summary>
        /// Obtiene un <see cref="IPAddress"/> con la dirección IP del host especificado.
        /// Se puede indicar un nombre de host o una IP.
        /// </summary>
        /// <param name="hostNameOrAddress">Nombre del host o IP.</param>
        /// <returns>Dirección IP del host especificado.</returns>
        public static IPAddress GetIP(string hostNameOrAddress)
        {
            if (hostNameOrAddress == "::1")
            {
                return IPAddress.Parse("127.0.0.1");
            }

            var ips = Dns.GetHostAddresses(hostNameOrAddress);
            
            var ipv4ips = from ip in ips where ip.AddressFamily == AddressFamily.InterNetwork select ip;

            if (ipv4ips.Any())
            {
                return ipv4ips.First();
            }

            return null;
        }

        /// <summary>
        /// Realiza un Ping a la dirección IP especificada, para saber si la máquina responde.
        /// </summary>
        /// <param name="ipAddress">Dirección IP a hacer Ping.</param>
        /// <returns>Cadena de estado con el tiempo de respuesta o error.</returns>
        public static string Ping(IPAddress ipAddress)
        {
            if (ipAddress == null)
            {
                throw new ArgumentNullException(nameof(ipAddress));
            }

            var ping = new Ping();

            var response = ping.Send(ipAddress);

            switch (response.Status)
            {
                case IPStatus.Success:
                    return string.Format(CultureInfo.InvariantCulture, "Pong! {0} ms", response.RoundtripTime);
                default:
                    return "Ping error: " + Enum.GetName(typeof(IPStatus), response.Status);
            }
        }

        /// <summary>
        /// Obtiene la dirección MAC a partir de una dirección IP dada.
        /// Usa las tablas ARP del sistema, por lo que tiene ciertas limitaciones: si una IP no está en
        /// la misma subred, la dirección MAC devuelta será la del router que encamina hacia la IP del
        /// destinatario.
        /// </summary>
        /// <param name="ipAddress">Dirección IP a obtener la MAC.</param>
        /// <returns>Dirección MAC en formato 00:00:00:00:00:00.</returns>
        [SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "MAC")]
        public static string GetMAC(IPAddress ipAddress)
        {
            if (ipAddress == null)
            {
                throw new ArgumentNullException(nameof(ipAddress));
            }

            if (ipAddress.AddressFamily != AddressFamily.InterNetwork)
            {
                throw new ArgumentOutOfRangeException(nameof(ipAddress), ipAddress.AddressFamily,
                                                      "Solamente se permiten direcciones IPv4 para obtener la MAC.");
            }

            var mac = new byte[6];
            var len = (uint)mac.Length;

            var result = NativeMethods.SendARP((int) ipAddress.Address, 0, mac, ref len);

            if (result != 0)
            {
                return "MAC not found!";
            }

            var str = new string[(int)len];

            for (var i = 0; i < len; i++)
            {
                str[i] = mac[i].ToString("x2", CultureInfo.InvariantCulture);
            }

            var macString = string.Join(":", str);

            return string.IsNullOrEmpty(macString) ? "0:0:0:0:0:0" : macString;
        } 
    }

    internal static class NativeMethods
    {
        [DllImport("iphlpapi.dll", ExactSpelling = true)]
        public static extern int SendARP(int destIP, int srcIP, byte[] pMacAddr, ref uint phyAddrLen);
    }

}
