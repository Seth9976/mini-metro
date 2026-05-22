using System;

namespace Steamworks
{
	// Token: 0x02000105 RID: 261
	[Flags]
	public enum EPersonaChange
	{
		// Token: 0x040004FC RID: 1276
		k_EPersonaChangeName = 1,
		// Token: 0x040004FD RID: 1277
		k_EPersonaChangeStatus = 2,
		// Token: 0x040004FE RID: 1278
		k_EPersonaChangeComeOnline = 4,
		// Token: 0x040004FF RID: 1279
		k_EPersonaChangeGoneOffline = 8,
		// Token: 0x04000500 RID: 1280
		k_EPersonaChangeGamePlayed = 16,
		// Token: 0x04000501 RID: 1281
		k_EPersonaChangeGameServer = 32,
		// Token: 0x04000502 RID: 1282
		k_EPersonaChangeAvatar = 64,
		// Token: 0x04000503 RID: 1283
		k_EPersonaChangeJoinedSource = 128,
		// Token: 0x04000504 RID: 1284
		k_EPersonaChangeLeftSource = 256,
		// Token: 0x04000505 RID: 1285
		k_EPersonaChangeRelationshipChanged = 512,
		// Token: 0x04000506 RID: 1286
		k_EPersonaChangeNameFirstSet = 1024,
		// Token: 0x04000507 RID: 1287
		k_EPersonaChangeBroadcast = 2048,
		// Token: 0x04000508 RID: 1288
		k_EPersonaChangeNickname = 4096,
		// Token: 0x04000509 RID: 1289
		k_EPersonaChangeSteamLevel = 8192,
		// Token: 0x0400050A RID: 1290
		k_EPersonaChangeRichPresence = 16384
	}
}
