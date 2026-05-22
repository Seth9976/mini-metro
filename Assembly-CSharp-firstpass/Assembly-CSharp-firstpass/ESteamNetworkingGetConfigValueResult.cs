using System;

namespace Steamworks
{
	// Token: 0x02000160 RID: 352
	public enum ESteamNetworkingGetConfigValueResult
	{
		// Token: 0x04000A1E RID: 2590
		k_ESteamNetworkingGetConfigValue_BadValue = -1,
		// Token: 0x04000A1F RID: 2591
		k_ESteamNetworkingGetConfigValue_BadScopeObj = -2,
		// Token: 0x04000A20 RID: 2592
		k_ESteamNetworkingGetConfigValue_BufferTooSmall = -3,
		// Token: 0x04000A21 RID: 2593
		k_ESteamNetworkingGetConfigValue_OK = 1,
		// Token: 0x04000A22 RID: 2594
		k_ESteamNetworkingGetConfigValue_OKInherited,
		// Token: 0x04000A23 RID: 2595
		k_ESteamNetworkingGetConfigValueResult__Force32Bit = 2147483647
	}
}
