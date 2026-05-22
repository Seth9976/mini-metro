using System;

namespace System.Net.NetworkInformation
{
	// Token: 0x0200056D RID: 1389
	internal static class NetworkInterfaceFactoryPal
	{
		// Token: 0x06002584 RID: 9604 RVA: 0x00096E2C File Offset: 0x0009502C
		public static NetworkInterfaceFactory Create()
		{
			NetworkInterfaceFactory networkInterfaceFactory = UnixNetworkInterfaceFactoryPal.Create();
			if (networkInterfaceFactory == null)
			{
				networkInterfaceFactory = Win32NetworkInterfaceFactoryPal.Create();
			}
			if (networkInterfaceFactory == null)
			{
				throw new NotImplementedException();
			}
			return networkInterfaceFactory;
		}
	}
}
