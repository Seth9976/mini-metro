using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x020000DA RID: 218
	[Serializable]
	public class JoinArrangedLobbyRequest : PlayFabRequestCommon
	{
		// Token: 0x040005FF RID: 1535
		public AccessPolicy? AccessPolicy;

		// Token: 0x04000600 RID: 1536
		public string ArrangementString;

		// Token: 0x04000601 RID: 1537
		public Dictionary<string, string> CustomTags;

		// Token: 0x04000602 RID: 1538
		public uint MaxPlayers;

		// Token: 0x04000603 RID: 1539
		public Dictionary<string, string> MemberData;

		// Token: 0x04000604 RID: 1540
		public EntityKey MemberEntity;

		// Token: 0x04000605 RID: 1541
		public OwnerMigrationPolicy? OwnerMigrationPolicy;

		// Token: 0x04000606 RID: 1542
		public bool UseConnections;
	}
}
