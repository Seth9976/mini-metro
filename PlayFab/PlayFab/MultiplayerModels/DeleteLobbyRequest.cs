using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x020000A5 RID: 165
	[Serializable]
	public class DeleteLobbyRequest : PlayFabRequestCommon
	{
		// Token: 0x0400053E RID: 1342
		public Dictionary<string, string> CustomTags;

		// Token: 0x0400053F RID: 1343
		public string LobbyId;
	}
}
