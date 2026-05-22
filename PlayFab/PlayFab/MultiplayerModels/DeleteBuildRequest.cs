using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x020000A2 RID: 162
	[Serializable]
	public class DeleteBuildRequest : PlayFabRequestCommon
	{
		// Token: 0x04000538 RID: 1336
		public string BuildId;

		// Token: 0x04000539 RID: 1337
		public Dictionary<string, string> CustomTags;
	}
}
