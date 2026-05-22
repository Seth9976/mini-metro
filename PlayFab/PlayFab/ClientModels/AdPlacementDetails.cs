using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020002A7 RID: 679
	[Serializable]
	public class AdPlacementDetails : PlayFabBaseModel
	{
		// Token: 0x04000E22 RID: 3618
		public string PlacementId;

		// Token: 0x04000E23 RID: 3619
		public string PlacementName;

		// Token: 0x04000E24 RID: 3620
		public int? PlacementViewsRemaining;

		// Token: 0x04000E25 RID: 3621
		public double? PlacementViewsResetMinutes;

		// Token: 0x04000E26 RID: 3622
		public string RewardAssetUrl;

		// Token: 0x04000E27 RID: 3623
		public string RewardDescription;

		// Token: 0x04000E28 RID: 3624
		public string RewardId;

		// Token: 0x04000E29 RID: 3625
		public string RewardName;
	}
}
