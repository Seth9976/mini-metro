using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x0200030D RID: 781
	[Serializable]
	public class GetPlayerStatisticVersionsRequest : PlayFabRequestCommon
	{
		// Token: 0x0400111B RID: 4379
		public Dictionary<string, string> CustomTags;

		// Token: 0x0400111C RID: 4380
		public string StatisticName;
	}
}
