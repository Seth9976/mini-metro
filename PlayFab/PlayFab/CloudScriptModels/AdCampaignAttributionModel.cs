using System;
using PlayFab.SharedModels;

namespace PlayFab.CloudScriptModels
{
	// Token: 0x02000253 RID: 595
	[Serializable]
	public class AdCampaignAttributionModel : PlayFabBaseModel
	{
		// Token: 0x04000BD9 RID: 3033
		public DateTime AttributedAt;

		// Token: 0x04000BDA RID: 3034
		public string CampaignId;

		// Token: 0x04000BDB RID: 3035
		public string Platform;
	}
}
