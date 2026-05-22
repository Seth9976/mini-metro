using System;

namespace Steamworks
{
	// Token: 0x0200011F RID: 287
	[Flags]
	public enum ERemoteStoragePlatform
	{
		// Token: 0x040006F2 RID: 1778
		k_ERemoteStoragePlatformNone = 0,
		// Token: 0x040006F3 RID: 1779
		k_ERemoteStoragePlatformWindows = 1,
		// Token: 0x040006F4 RID: 1780
		k_ERemoteStoragePlatformOSX = 2,
		// Token: 0x040006F5 RID: 1781
		k_ERemoteStoragePlatformPS3 = 4,
		// Token: 0x040006F6 RID: 1782
		k_ERemoteStoragePlatformLinux = 8,
		// Token: 0x040006F7 RID: 1783
		k_ERemoteStoragePlatformSwitch = 16,
		// Token: 0x040006F8 RID: 1784
		k_ERemoteStoragePlatformAndroid = 32,
		// Token: 0x040006F9 RID: 1785
		k_ERemoteStoragePlatformIOS = 64,
		// Token: 0x040006FA RID: 1786
		k_ERemoteStoragePlatformAll = -1
	}
}
