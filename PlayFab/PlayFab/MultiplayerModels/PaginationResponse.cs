using System;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x02000116 RID: 278
	[Serializable]
	public class PaginationResponse : PlayFabBaseModel
	{
		// Token: 0x040006C2 RID: 1730
		public string ContinuationToken;

		// Token: 0x040006C3 RID: 1731
		public uint? TotalMatchedLobbyCount;
	}
}
