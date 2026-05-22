using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x020000AB RID: 171
	[Serializable]
	public class EnableMultiplayerServersForTitleRequest : PlayFabRequestCommon
	{
		// Token: 0x04000554 RID: 1364
		public Dictionary<string, string> CustomTags;
	}
}
