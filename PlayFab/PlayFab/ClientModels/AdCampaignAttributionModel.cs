using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x0200029B RID: 667
	[Serializable]
	public class AdCampaignAttributionModel : PlayFabBaseModel
	{
		// Token: 0x04000E0D RID: 3597
		public DateTime AttributedAt;

		// Token: 0x04000E0E RID: 3598
		public string CampaignId;

		// Token: 0x04000E0F RID: 3599
		public string Platform;
	}
}
