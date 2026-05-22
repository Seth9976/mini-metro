using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x020000EB RID: 235
	[Serializable]
	public class ListBuildSummariesResponse : PlayFabResultCommon
	{
		// Token: 0x04000631 RID: 1585
		public List<BuildSummary> BuildSummaries;

		// Token: 0x04000632 RID: 1586
		public int PageSize;

		// Token: 0x04000633 RID: 1587
		public string SkipToken;
	}
}
