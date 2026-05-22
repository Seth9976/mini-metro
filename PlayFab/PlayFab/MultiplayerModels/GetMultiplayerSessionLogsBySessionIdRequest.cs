using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x020000CB RID: 203
	[Serializable]
	public class GetMultiplayerSessionLogsBySessionIdRequest : PlayFabRequestCommon
	{
		// Token: 0x040005D9 RID: 1497
		public Dictionary<string, string> CustomTags;

		// Token: 0x040005DA RID: 1498
		public string SessionId;
	}
}
