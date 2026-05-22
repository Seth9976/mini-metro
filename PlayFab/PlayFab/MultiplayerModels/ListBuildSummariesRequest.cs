using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x020000EA RID: 234
	[Serializable]
	public class ListBuildSummariesRequest : PlayFabRequestCommon
	{
		// Token: 0x0400062E RID: 1582
		public Dictionary<string, string> CustomTags;

		// Token: 0x0400062F RID: 1583
		public int? PageSize;

		// Token: 0x04000630 RID: 1584
		public string SkipToken;
	}
}
