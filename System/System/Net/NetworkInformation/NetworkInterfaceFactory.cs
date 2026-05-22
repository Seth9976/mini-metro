using System;

namespace System.Net.NetworkInformation
{
	// Token: 0x0200056C RID: 1388
	internal abstract class NetworkInterfaceFactory
	{
		// Token: 0x06002581 RID: 9601
		public abstract NetworkInterface[] GetAllNetworkInterfaces();

		// Token: 0x06002582 RID: 9602 RVA: 0x00096E24 File Offset: 0x00095024
		public static NetworkInterfaceFactory Create()
		{
			return NetworkInterfaceFactoryPal.Create();
		}
	}
}
