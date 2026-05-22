using System;

namespace Steamworks
{
	// Token: 0x02000140 RID: 320
	public enum EAuthSessionResponse
	{
		// Token: 0x04000858 RID: 2136
		k_EAuthSessionResponseOK,
		// Token: 0x04000859 RID: 2137
		k_EAuthSessionResponseUserNotConnectedToSteam,
		// Token: 0x0400085A RID: 2138
		k_EAuthSessionResponseNoLicenseOrExpired,
		// Token: 0x0400085B RID: 2139
		k_EAuthSessionResponseVACBanned,
		// Token: 0x0400085C RID: 2140
		k_EAuthSessionResponseLoggedInElseWhere,
		// Token: 0x0400085D RID: 2141
		k_EAuthSessionResponseVACCheckTimedOut,
		// Token: 0x0400085E RID: 2142
		k_EAuthSessionResponseAuthTicketCanceled,
		// Token: 0x0400085F RID: 2143
		k_EAuthSessionResponseAuthTicketInvalidAlreadyUsed,
		// Token: 0x04000860 RID: 2144
		k_EAuthSessionResponseAuthTicketInvalid,
		// Token: 0x04000861 RID: 2145
		k_EAuthSessionResponsePublisherIssuedBan
	}
}
