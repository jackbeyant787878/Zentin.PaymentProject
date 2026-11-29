using System.Net.NetworkInformation;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Http;

namespace Zentin.Payment.Common.Utils
{
    public class IpUtil
    {
        /// <summary>
        /// Whether the string is an IP
        /// </summary>
        /// <param name="ip"></param>
        /// <returns></returns>
        public static bool IsIP(string ip)
        {
            return Regex.IsMatch(ip, @"^((2[0-4]\d|25[0-5]|[01]?\d\d?)\.){3}(2[0-4]\d|25[0-5]|[01]?\d\d?)$");
        }

        /// <summary>
        /// Get the IP address
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static string GetIP(HttpRequest request)
        {
            if (request == null)
            {
                return "";
            }

            string ip = request.Headers["X-Real-IP"].FirstOrDefault();
            if (!ip.IsNotEmptyOrNull())
            {
                ip = request.Headers["X-Forwarded-For"].FirstOrDefault();
            }
            if (!ip.IsNotEmptyOrNull())
            {
                ip = request.HttpContext?.Connection?.RemoteIpAddress?.ToString();
            }
            if (!ip.IsNotEmptyOrNull() || !IsIP(ip.Split(":")[0]))
            {
                ip = "127.0.0.1";
            }

            return ip;
        }

        /// <summary>
        /// Get the MAC address
        /// </summary>
        /// <returns></returns>
        public static string GetMACIp()
        {
            // Local computer network connection information
            //IPGlobalProperties computerProperties = IPGlobalProperties.GetIPGlobalProperties();
            // Get the local computer name
            //var HostName = computerProperties.HostName;
            // Get the domain name
            //var DomainName = computerProperties.DomainName;

            // Get all network connections of this machine
            NetworkInterface[] niConstants = NetworkInterface.GetAllNetworkInterfaces();

            if (niConstants == null || niConstants.Length < 1)
            {
                return "";
            }

            var MACIp = "";
            foreach (NetworkInterface adapter in niConstants)
            {
                var adapterName = adapter.Name;

                var adapterDescription = adapter.Description;
                var NetworkInterfaceType = adapter.NetworkInterfaceType;
                if (adapterName == "本地连接" || adapterName == "WLAN")
                {
                    PhysicalAddress address = adapter.GetPhysicalAddress();
                    byte[] bytes = address.GetAddressBytes();

                    for (int i = 0; i < bytes.Length; i++)
                    {
                        MACIp += bytes[i].ToString("x2");

                        if (i != bytes.Length - 1)
                        {
                            MACIp += "-";
                        }
                    }
                }
            }

            return MACIp;
        }
    }
}
