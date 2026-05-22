using System;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x02000098 RID: 152
	[Serializable]
	public class CreateTitleMultiplayerServersQuotaChangeResponse : PlayFabResultCommon
	{
		// Token: 0x04000521 RID: 1313
		public string RequestId;

		// Token: 0x04000522 RID: 1314
		public bool WasApproved;
	}
}
