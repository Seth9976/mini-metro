using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x02000102 RID: 258
	[Serializable]
	public class Lobby : PlayFabBaseModel
	{
		// Token: 0x04000668 RID: 1640
		public AccessPolicy AccessPolicy;

		// Token: 0x04000669 RID: 1641
		public uint ChangeNumber;

		// Token: 0x0400066A RID: 1642
		public string ConnectionString;

		// Token: 0x0400066B RID: 1643
		public Dictionary<string, string> LobbyData;

		// Token: 0x0400066C RID: 1644
		public string LobbyId;

		// Token: 0x0400066D RID: 1645
		public uint MaxPlayers;

		// Token: 0x0400066E RID: 1646
		public List<Member> Members;

		// Token: 0x0400066F RID: 1647
		public MembershipLock MembershipLock;

		// Token: 0x04000670 RID: 1648
		public EntityKey Owner;

		// Token: 0x04000671 RID: 1649
		public OwnerMigrationPolicy? OwnerMigrationPolicy;

		// Token: 0x04000672 RID: 1650
		public string PubSubConnectionHandle;

		// Token: 0x04000673 RID: 1651
		public Dictionary<string, string> SearchData;

		// Token: 0x04000674 RID: 1652
		public bool UseConnections;
	}
}
