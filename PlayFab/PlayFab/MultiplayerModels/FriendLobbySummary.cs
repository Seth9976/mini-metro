using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x020000B3 RID: 179
	[Serializable]
	public class FriendLobbySummary : PlayFabBaseModel
	{
		// Token: 0x0400057A RID: 1402
		public string ConnectionString;

		// Token: 0x0400057B RID: 1403
		public uint CurrentPlayers;

		// Token: 0x0400057C RID: 1404
		public List<EntityKey> Friends;

		// Token: 0x0400057D RID: 1405
		public string LobbyId;

		// Token: 0x0400057E RID: 1406
		public uint MaxPlayers;

		// Token: 0x0400057F RID: 1407
		public MembershipLock? MembershipLock;

		// Token: 0x04000580 RID: 1408
		public EntityKey Owner;

		// Token: 0x04000581 RID: 1409
		public Dictionary<string, string> SearchData;
	}
}
