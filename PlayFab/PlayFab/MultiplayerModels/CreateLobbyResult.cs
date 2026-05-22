using System;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x0200008F RID: 143
	[Serializable]
	public class CreateLobbyResult : PlayFabResultCommon
	{
		// Token: 0x04000500 RID: 1280
		public string ConnectionString;

		// Token: 0x04000501 RID: 1281
		public string LobbyId;
	}
}
