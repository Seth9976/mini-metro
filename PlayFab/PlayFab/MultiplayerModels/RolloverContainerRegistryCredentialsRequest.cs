using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x02000122 RID: 290
	[Serializable]
	public class RolloverContainerRegistryCredentialsRequest : PlayFabRequestCommon
	{
		// Token: 0x040006F4 RID: 1780
		public Dictionary<string, string> CustomTags;
	}
}
