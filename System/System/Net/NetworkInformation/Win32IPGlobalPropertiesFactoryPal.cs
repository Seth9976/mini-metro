using System;

namespace System.Net.NetworkInformation
{
	// Token: 0x02000570 RID: 1392
	internal static class Win32IPGlobalPropertiesFactoryPal
	{
		// Token: 0x0600258C RID: 9612 RVA: 0x00096F5A File Offset: 0x0009515A
		public static IPGlobalProperties Create()
		{
			return new Win32IPGlobalProperties();
		}
	}
}
