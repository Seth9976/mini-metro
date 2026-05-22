using System;

namespace Steamworks
{
	// Token: 0x02000153 RID: 339
	public enum EGameSearchErrorCode_t
	{
		// Token: 0x0400094E RID: 2382
		k_EGameSearchErrorCode_OK = 1,
		// Token: 0x0400094F RID: 2383
		k_EGameSearchErrorCode_Failed_Search_Already_In_Progress,
		// Token: 0x04000950 RID: 2384
		k_EGameSearchErrorCode_Failed_No_Search_In_Progress,
		// Token: 0x04000951 RID: 2385
		k_EGameSearchErrorCode_Failed_Not_Lobby_Leader,
		// Token: 0x04000952 RID: 2386
		k_EGameSearchErrorCode_Failed_No_Host_Available,
		// Token: 0x04000953 RID: 2387
		k_EGameSearchErrorCode_Failed_Search_Params_Invalid,
		// Token: 0x04000954 RID: 2388
		k_EGameSearchErrorCode_Failed_Offline,
		// Token: 0x04000955 RID: 2389
		k_EGameSearchErrorCode_Failed_NotAuthorized,
		// Token: 0x04000956 RID: 2390
		k_EGameSearchErrorCode_Failed_Unknown_Error
	}
}
