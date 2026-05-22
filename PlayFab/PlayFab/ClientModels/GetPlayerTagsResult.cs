using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000310 RID: 784
	[Serializable]
	public class GetPlayerTagsResult : PlayFabResultCommon
	{
		// Token: 0x04001121 RID: 4385
		public string PlayFabId;

		// Token: 0x04001122 RID: 4386
		public List<string> Tags;
	}
}
