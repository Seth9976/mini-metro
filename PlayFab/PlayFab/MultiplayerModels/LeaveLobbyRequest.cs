using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x020000DF RID: 223
	[Serializable]
	public class LeaveLobbyRequest : PlayFabRequestCommon
	{
		// Token: 0x04000610 RID: 1552
		public Dictionary<string, string> CustomTags;

		// Token: 0x04000611 RID: 1553
		public string LobbyId;

		// Token: 0x04000612 RID: 1554
		public EntityKey MemberEntity;
	}
}
