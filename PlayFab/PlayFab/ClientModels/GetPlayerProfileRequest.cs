using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000307 RID: 775
	[Serializable]
	public class GetPlayerProfileRequest : PlayFabRequestCommon
	{
		// Token: 0x04001112 RID: 4370
		public Dictionary<string, string> CustomTags;

		// Token: 0x04001113 RID: 4371
		public string PlayFabId;

		// Token: 0x04001114 RID: 4372
		public PlayerProfileViewConstraints ProfileConstraints;
	}
}
