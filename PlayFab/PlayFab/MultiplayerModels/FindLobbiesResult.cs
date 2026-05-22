using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x020000B2 RID: 178
	[Serializable]
	public class FindLobbiesResult : PlayFabResultCommon
	{
		// Token: 0x04000578 RID: 1400
		public List<LobbySummary> Lobbies;

		// Token: 0x04000579 RID: 1401
		public PaginationResponse Pagination;
	}
}
