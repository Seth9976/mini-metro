using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x020000A1 RID: 161
	[Serializable]
	public class DeleteBuildRegionRequest : PlayFabRequestCommon
	{
		// Token: 0x04000535 RID: 1333
		public string BuildId;

		// Token: 0x04000536 RID: 1334
		public Dictionary<string, string> CustomTags;

		// Token: 0x04000537 RID: 1335
		public string Region;
	}
}
