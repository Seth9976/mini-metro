using System;

namespace System.Net.NetworkInformation
{
	// Token: 0x0200056B RID: 1387
	internal static class SystemNetworkInterface
	{
		// Token: 0x0600257F RID: 9599 RVA: 0x00096DE0 File Offset: 0x00094FE0
		public static NetworkInterface[] GetNetworkInterfaces()
		{
			NetworkInterface[] array;
			try
			{
				array = SystemNetworkInterface.nif.GetAllNetworkInterfaces();
			}
			catch
			{
				array = new NetworkInterface[0];
			}
			return array;
		}

		// Token: 0x04001811 RID: 6161
		private static readonly NetworkInterfaceFactory nif = NetworkInterfaceFactory.Create();
	}
}
