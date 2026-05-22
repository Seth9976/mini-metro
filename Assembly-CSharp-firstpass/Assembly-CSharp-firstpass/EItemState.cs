using System;

namespace Steamworks
{
	// Token: 0x0200012D RID: 301
	[Flags]
	public enum EItemState
	{
		// Token: 0x0400076E RID: 1902
		k_EItemStateNone = 0,
		// Token: 0x0400076F RID: 1903
		k_EItemStateSubscribed = 1,
		// Token: 0x04000770 RID: 1904
		k_EItemStateLegacyItem = 2,
		// Token: 0x04000771 RID: 1905
		k_EItemStateInstalled = 4,
		// Token: 0x04000772 RID: 1906
		k_EItemStateNeedsUpdate = 8,
		// Token: 0x04000773 RID: 1907
		k_EItemStateDownloading = 16,
		// Token: 0x04000774 RID: 1908
		k_EItemStateDownloadPending = 32
	}
}
