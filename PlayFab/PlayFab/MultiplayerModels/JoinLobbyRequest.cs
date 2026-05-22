using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x020000DB RID: 219
	[Serializable]
	public class JoinLobbyRequest : PlayFabRequestCommon
	{
		// Token: 0x04000607 RID: 1543
		public string ConnectionString;

		// Token: 0x04000608 RID: 1544
		public Dictionary<string, string> CustomTags;

		// Token: 0x04000609 RID: 1545
		public Dictionary<string, string> MemberData;

		// Token: 0x0400060A RID: 1546
		public EntityKey MemberEntity;
	}
}
