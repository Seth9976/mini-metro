using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x020000E7 RID: 231
	[Serializable]
	public class ListAssetSummariesResponse : PlayFabResultCommon
	{
		// Token: 0x04000625 RID: 1573
		public List<AssetSummary> AssetSummaries;

		// Token: 0x04000626 RID: 1574
		public int PageSize;

		// Token: 0x04000627 RID: 1575
		public string SkipToken;
	}
}
