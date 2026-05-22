using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x020000E9 RID: 233
	[Serializable]
	public class ListBuildAliasesResponse : PlayFabResultCommon
	{
		// Token: 0x0400062B RID: 1579
		public List<BuildAliasDetailsResponse> BuildAliases;

		// Token: 0x0400062C RID: 1580
		public int PageSize;

		// Token: 0x0400062D RID: 1581
		public string SkipToken;
	}
}
