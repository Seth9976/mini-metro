using System;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x02000115 RID: 277
	[Serializable]
	public class PaginationRequest : PlayFabBaseModel
	{
		// Token: 0x040006C0 RID: 1728
		public string ContinuationToken;

		// Token: 0x040006C1 RID: 1729
		public uint? PageSizeRequested;
	}
}
