using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x02000141 RID: 321
	[Serializable]
	public class UpdateBuildRegionRequest : PlayFabRequestCommon
	{
		// Token: 0x0400075F RID: 1887
		public string BuildId;

		// Token: 0x04000760 RID: 1888
		public BuildRegionParams BuildRegion;

		// Token: 0x04000761 RID: 1889
		public Dictionary<string, string> CustomTags;
	}
}
