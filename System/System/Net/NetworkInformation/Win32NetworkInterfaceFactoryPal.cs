using System;

namespace System.Net.NetworkInformation
{
	// Token: 0x02000575 RID: 1397
	internal static class Win32NetworkInterfaceFactoryPal
	{
		// Token: 0x06002598 RID: 9624 RVA: 0x00097150 File Offset: 0x00095350
		public static NetworkInterfaceFactory Create()
		{
			Version version = new Version(5, 1);
			if (Environment.OSVersion.Version >= version)
			{
				return new Win32NetworkInterfaceAPI();
			}
			return null;
		}
	}
}
