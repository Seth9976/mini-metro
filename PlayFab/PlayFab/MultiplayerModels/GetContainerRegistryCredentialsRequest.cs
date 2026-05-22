using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x020000BD RID: 189
	[Serializable]
	public class GetContainerRegistryCredentialsRequest : PlayFabRequestCommon
	{
		// Token: 0x040005A6 RID: 1446
		public Dictionary<string, string> CustomTags;
	}
}
