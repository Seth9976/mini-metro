using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000303 RID: 771
	[Serializable]
	public class GetPlayerCombinedInfoRequest : PlayFabRequestCommon
	{
		// Token: 0x040010F1 RID: 4337
		public Dictionary<string, string> CustomTags;

		// Token: 0x040010F2 RID: 4338
		public GetPlayerCombinedInfoRequestParams InfoRequestParameters;

		// Token: 0x040010F3 RID: 4339
		public string PlayFabId;
	}
}
