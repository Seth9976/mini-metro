using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000384 RID: 900
	[Serializable]
	public class MatchmakeRequest : PlayFabRequestCommon
	{
		// Token: 0x04001287 RID: 4743
		public string BuildVersion;

		// Token: 0x04001288 RID: 4744
		public string CharacterId;

		// Token: 0x04001289 RID: 4745
		public Dictionary<string, string> CustomTags;

		// Token: 0x0400128A RID: 4746
		public string GameMode;

		// Token: 0x0400128B RID: 4747
		public string LobbyId;

		// Token: 0x0400128C RID: 4748
		public Region? Region;

		// Token: 0x0400128D RID: 4749
		public bool? StartNewIfNoneFound;

		// Token: 0x0400128E RID: 4750
		public string StatisticName;

		// Token: 0x0400128F RID: 4751
		public CollectionFilter TagFilter;
	}
}
