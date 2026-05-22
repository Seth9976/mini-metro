using System;

namespace System.Net.NetworkInformation
{
	// Token: 0x0200056A RID: 1386
	internal static class IPGlobalPropertiesFactoryPal
	{
		// Token: 0x0600257E RID: 9598 RVA: 0x00096DB8 File Offset: 0x00094FB8
		public static IPGlobalProperties Create()
		{
			IPGlobalProperties ipglobalProperties = UnixIPGlobalPropertiesFactoryPal.Create();
			if (ipglobalProperties == null)
			{
				ipglobalProperties = Win32IPGlobalPropertiesFactoryPal.Create();
			}
			if (ipglobalProperties == null)
			{
				throw new NotImplementedException();
			}
			return ipglobalProperties;
		}
	}
}
