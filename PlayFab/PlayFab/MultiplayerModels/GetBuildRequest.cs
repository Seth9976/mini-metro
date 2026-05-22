using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x020000BB RID: 187
	[Serializable]
	public class GetBuildRequest : PlayFabRequestCommon
	{
		// Token: 0x04000590 RID: 1424
		public string BuildId;

		// Token: 0x04000591 RID: 1425
		public Dictionary<string, string> CustomTags;
	}
}
