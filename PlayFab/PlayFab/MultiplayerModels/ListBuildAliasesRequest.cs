using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x020000E8 RID: 232
	[Serializable]
	public class ListBuildAliasesRequest : PlayFabRequestCommon
	{
		// Token: 0x04000628 RID: 1576
		public Dictionary<string, string> CustomTags;

		// Token: 0x04000629 RID: 1577
		public int? PageSize;

		// Token: 0x0400062A RID: 1578
		public string SkipToken;
	}
}
