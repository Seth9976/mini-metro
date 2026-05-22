using System;

namespace Steamworks
{
	// Token: 0x02000101 RID: 257
	[Flags]
	public enum EFriendFlags
	{
		// Token: 0x040004DF RID: 1247
		k_EFriendFlagNone = 0,
		// Token: 0x040004E0 RID: 1248
		k_EFriendFlagBlocked = 1,
		// Token: 0x040004E1 RID: 1249
		k_EFriendFlagFriendshipRequested = 2,
		// Token: 0x040004E2 RID: 1250
		k_EFriendFlagImmediate = 4,
		// Token: 0x040004E3 RID: 1251
		k_EFriendFlagClanMember = 8,
		// Token: 0x040004E4 RID: 1252
		k_EFriendFlagOnGameServer = 16,
		// Token: 0x040004E5 RID: 1253
		k_EFriendFlagRequestingFriendship = 128,
		// Token: 0x040004E6 RID: 1254
		k_EFriendFlagRequestingInfo = 256,
		// Token: 0x040004E7 RID: 1255
		k_EFriendFlagIgnored = 512,
		// Token: 0x040004E8 RID: 1256
		k_EFriendFlagIgnoredFriend = 1024,
		// Token: 0x040004E9 RID: 1257
		k_EFriendFlagChatMember = 4096,
		// Token: 0x040004EA RID: 1258
		k_EFriendFlagAll = 65535
	}
}
