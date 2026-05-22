using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x0200011F RID: 287
	[Serializable]
	public class RemoveMemberFromLobbyRequest : PlayFabRequestCommon
	{
		// Token: 0x040006DE RID: 1758
		public Dictionary<string, string> CustomTags;

		// Token: 0x040006DF RID: 1759
		public string LobbyId;

		// Token: 0x040006E0 RID: 1760
		public EntityKey MemberEntity;

		// Token: 0x040006E1 RID: 1761
		public bool PreventRejoin;
	}
}
