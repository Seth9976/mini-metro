using System;

namespace Steamworks
{
	// Token: 0x02000102 RID: 258
	public enum EUserRestriction
	{
		// Token: 0x040004EC RID: 1260
		k_nUserRestrictionNone,
		// Token: 0x040004ED RID: 1261
		k_nUserRestrictionUnknown,
		// Token: 0x040004EE RID: 1262
		k_nUserRestrictionAnyChat,
		// Token: 0x040004EF RID: 1263
		k_nUserRestrictionVoiceChat = 4,
		// Token: 0x040004F0 RID: 1264
		k_nUserRestrictionGroupChat = 8,
		// Token: 0x040004F1 RID: 1265
		k_nUserRestrictionRating = 16,
		// Token: 0x040004F2 RID: 1266
		k_nUserRestrictionGameInvites = 32,
		// Token: 0x040004F3 RID: 1267
		k_nUserRestrictionTrading = 64
	}
}
