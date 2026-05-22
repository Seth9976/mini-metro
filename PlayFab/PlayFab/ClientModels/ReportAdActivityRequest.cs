using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020003AE RID: 942
	[Serializable]
	public class ReportAdActivityRequest : PlayFabRequestCommon
	{
		// Token: 0x04001338 RID: 4920
		public AdActivity Activity;

		// Token: 0x04001339 RID: 4921
		public Dictionary<string, string> CustomTags;

		// Token: 0x0400133A RID: 4922
		public string PlacementId;

		// Token: 0x0400133B RID: 4923
		public string RewardId;
	}
}
