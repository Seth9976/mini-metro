using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x020000D2 RID: 210
	[Serializable]
	public class GetTitleEnabledForMultiplayerServersStatusRequest : PlayFabRequestCommon
	{
		// Token: 0x040005F2 RID: 1522
		public Dictionary<string, string> CustomTags;
	}
}
