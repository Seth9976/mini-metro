using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x020000F7 RID: 247
	[Serializable]
	public class ListMultiplayerServersResponse : PlayFabResultCommon
	{
		// Token: 0x0400064E RID: 1614
		public List<MultiplayerServerSummary> MultiplayerServerSummaries;

		// Token: 0x0400064F RID: 1615
		public int PageSize;

		// Token: 0x04000650 RID: 1616
		public string SkipToken;
	}
}
