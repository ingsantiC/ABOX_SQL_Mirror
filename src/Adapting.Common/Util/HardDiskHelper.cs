namespace Adapting.Common.Util
{
    using System;
    using System.Globalization;
    using System.Management;

    /// <summary>
    /// Engloba funciones para acceder a las propiedades del disco
    /// </summary>
    public static class HardDiskHelper
    {
        /// <summary>
        /// method to retrieve the HDD's freespace
        /// </summary>
        /// <param name="drive">Drive letter to get free space from (optional)</param>
        /// <returns>The free space of the selected HDD</returns>
        public static long GetDiskFreeSpace(string drive)
        {            
            if (string.IsNullOrEmpty(drive))
            {
                drive = "C";
            }
            
            //create our ManagementObject, passing it the drive letter to the DevideID using WQL
            var disk = new ManagementObject("Win32_LogicalDisk.DeviceID=\"" + drive + ":\"");
            
            //bind our management object
            disk.Get();
            
            return Convert.ToInt64(disk["FreeSpace"], CultureInfo.InvariantCulture);
        }

        /// <summary>
        /// method to retrieve the HDD's size
        /// </summary>
        /// <param name="drive">Drive letter to get size from (optional)</param>
        /// <returns>The size of the selected HDD</returns>
        public static long GetDiskSize(string drive)
        {
            if (string.IsNullOrEmpty(drive))
            {
                drive = "C";
            }

            //create our ManagementObject, passing it the drive letter to the DevideID using WQL
            var disk = new ManagementObject("Win32_LogicalDisk.DeviceID=\"" + drive + ":\"");

            //bind our management object
            disk.Get();

            return Convert.ToInt64(disk["Size"], CultureInfo.InvariantCulture);
        }
       
    }
}
