using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x02000104 RID: 260
	[Serializable]
	public class LobbySummary : PlayFabBaseModel
	{
		// Token: 0x04000675 RID: 1653
		public string ConnectionString;

		// Token: 0x04000676 RID: 1654
		public uint CurrentPlayers;

		// Token: 0x04000677 RID: 1655
		public string LobbyId;

		// Token: 0x04000678 RID: 1656
		public uint MaxPlayers;

		// Token: 0x04000679 RID: 1657
		public MembershipLock? MembershipLock;

		// Token: 0x0400067A RID: 1658
		public EntityKey Owner;

		// Token: 0x0400067B RID: 1659
		public Dictionary<string, string> SearchData;
	}
}
