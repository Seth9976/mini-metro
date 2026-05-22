using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x020000BF RID: 191
	[Serializable]
	public class GetLobbyRequest : PlayFabRequestCommon
	{
		// Token: 0x040005AA RID: 1450
		public Dictionary<string, string> CustomTags;

		// Token: 0x040005AB RID: 1451
		public string LobbyId;
	}
}
