using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x02000140 RID: 320
	[Serializable]
	public class UpdateBuildNameRequest : PlayFabRequestCommon
	{
		// Token: 0x0400075C RID: 1884
		public string BuildId;

		// Token: 0x0400075D RID: 1885
		public string BuildName;

		// Token: 0x0400075E RID: 1886
		public Dictionary<string, string> CustomTags;
	}
}
