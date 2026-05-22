using System;

namespace System.Net.NetworkInformation
{
	// Token: 0x02000572 RID: 1394
	internal class Win32IPv4InterfaceStatistics : IPv4InterfaceStatistics
	{
		// Token: 0x0600258F RID: 9615 RVA: 0x00096F90 File Offset: 0x00095190
		public Win32IPv4InterfaceStatistics(Win32_MIB_IFROW info)
		{
			this.info = info;
		}

		// Token: 0x04001816 RID: 6166
		private Win32_MIB_IFROW info;
	}
}
