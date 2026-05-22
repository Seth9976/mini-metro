using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x020000D9 RID: 217
	[Serializable]
	public class InviteToLobbyRequest : PlayFabRequestCommon
	{
		// Token: 0x040005FB RID: 1531
		public Dictionary<string, string> CustomTags;

		// Token: 0x040005FC RID: 1532
		public EntityKey InviteeEntity;

		// Token: 0x040005FD RID: 1533
		public string LobbyId;

		// Token: 0x040005FE RID: 1534
		public EntityKey MemberEntity;
	}
}
