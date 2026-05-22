using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x0200011B RID: 283
	[Serializable]
	public class QuotaChange : PlayFabBaseModel
	{
		// Token: 0x040006CE RID: 1742
		public string ChangeDescription;

		// Token: 0x040006CF RID: 1743
		public List<CoreCapacityChange> Changes;

		// Token: 0x040006D0 RID: 1744
		public bool IsPendingReview;

		// Token: 0x040006D1 RID: 1745
		public string Notes;

		// Token: 0x040006D2 RID: 1746
		public string RequestId;

		// Token: 0x040006D3 RID: 1747
		public string ReviewComments;

		// Token: 0x040006D4 RID: 1748
		public bool WasApproved;
	}
}
