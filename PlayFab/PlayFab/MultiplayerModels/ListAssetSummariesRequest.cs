using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x020000E6 RID: 230
	[Serializable]
	public class ListAssetSummariesRequest : PlayFabRequestCommon
	{
		// Token: 0x04000622 RID: 1570
		public Dictionary<string, string> CustomTags;

		// Token: 0x04000623 RID: 1571
		public int? PageSize;

		// Token: 0x04000624 RID: 1572
		public string SkipToken;
	}
}
