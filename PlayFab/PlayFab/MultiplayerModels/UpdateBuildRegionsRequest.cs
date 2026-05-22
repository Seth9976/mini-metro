using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x02000142 RID: 322
	[Serializable]
	public class UpdateBuildRegionsRequest : PlayFabRequestCommon
	{
		// Token: 0x04000762 RID: 1890
		public string BuildId;

		// Token: 0x04000763 RID: 1891
		public List<BuildRegionParams> BuildRegions;

		// Token: 0x04000764 RID: 1892
		public Dictionary<string, string> CustomTags;
	}
}
