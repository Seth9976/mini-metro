using System;

namespace Steamworks
{
	// Token: 0x02000148 RID: 328
	public enum EChatRoomEnterResponse
	{
		// Token: 0x040008BC RID: 2236
		k_EChatRoomEnterResponseSuccess = 1,
		// Token: 0x040008BD RID: 2237
		k_EChatRoomEnterResponseDoesntExist,
		// Token: 0x040008BE RID: 2238
		k_EChatRoomEnterResponseNotAllowed,
		// Token: 0x040008BF RID: 2239
		k_EChatRoomEnterResponseFull,
		// Token: 0x040008C0 RID: 2240
		k_EChatRoomEnterResponseError,
		// Token: 0x040008C1 RID: 2241
		k_EChatRoomEnterResponseBanned,
		// Token: 0x040008C2 RID: 2242
		k_EChatRoomEnterResponseLimited,
		// Token: 0x040008C3 RID: 2243
		k_EChatRoomEnterResponseClanDisabled,
		// Token: 0x040008C4 RID: 2244
		k_EChatRoomEnterResponseCommunityBan,
		// Token: 0x040008C5 RID: 2245
		k_EChatRoomEnterResponseMemberBlockedYou,
		// Token: 0x040008C6 RID: 2246
		k_EChatRoomEnterResponseYouBlockedMember,
		// Token: 0x040008C7 RID: 2247
		k_EChatRoomEnterResponseRatelimitExceeded = 15
	}
}
