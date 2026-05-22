using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x02000143 RID: 323
	[Serializable]
	public class UpdateLobbyRequest : PlayFabRequestCommon
	{
		// Token: 0x04000765 RID: 1893
		public AccessPolicy? AccessPolicy;

		// Token: 0x04000766 RID: 1894
		public Dictionary<string, string> CustomTags;

		// Token: 0x04000767 RID: 1895
		public Dictionary<string, string> LobbyData;

		// Token: 0x04000768 RID: 1896
		public List<string> LobbyDataToDelete;

		// Token: 0x04000769 RID: 1897
		public string LobbyId;

		// Token: 0x0400076A RID: 1898
		public uint? MaxPlayers;

		// Token: 0x0400076B RID: 1899
		public Dictionary<string, string> MemberData;

		// Token: 0x0400076C RID: 1900
		public List<string> MemberDataToDelete;

		// Token: 0x0400076D RID: 1901
		public EntityKey MemberEntity;

		// Token: 0x0400076E RID: 1902
		public MembershipLock? MembershipLock;

		// Token: 0x0400076F RID: 1903
		public EntityKey Owner;

		// Token: 0x04000770 RID: 1904
		public Dictionary<string, string> SearchData;

		// Token: 0x04000771 RID: 1905
		public List<string> SearchDataToDelete;
	}
}
