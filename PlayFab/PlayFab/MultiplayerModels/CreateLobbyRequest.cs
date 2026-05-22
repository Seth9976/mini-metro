using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x0200008E RID: 142
	[Serializable]
	public class CreateLobbyRequest : PlayFabRequestCommon
	{
		// Token: 0x040004F7 RID: 1271
		public AccessPolicy? AccessPolicy;

		// Token: 0x040004F8 RID: 1272
		public Dictionary<string, string> CustomTags;

		// Token: 0x040004F9 RID: 1273
		public Dictionary<string, string> LobbyData;

		// Token: 0x040004FA RID: 1274
		public uint MaxPlayers;

		// Token: 0x040004FB RID: 1275
		public List<Member> Members;

		// Token: 0x040004FC RID: 1276
		public EntityKey Owner;

		// Token: 0x040004FD RID: 1277
		public OwnerMigrationPolicy? OwnerMigrationPolicy;

		// Token: 0x040004FE RID: 1278
		public Dictionary<string, string> SearchData;

		// Token: 0x040004FF RID: 1279
		public bool UseConnections;
	}
}
