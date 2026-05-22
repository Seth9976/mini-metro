using System;
using PlayFab.SharedModels;

namespace PlayFab.EconomyModels
{
	// Token: 0x02000221 RID: 545
	[Serializable]
	public class ReviewTakedown : PlayFabBaseModel
	{
		// Token: 0x04000B44 RID: 2884
		public CatalogAlternateId AlternateId;

		// Token: 0x04000B45 RID: 2885
		public string ItemId;

		// Token: 0x04000B46 RID: 2886
		public string ReviewId;
	}
}
