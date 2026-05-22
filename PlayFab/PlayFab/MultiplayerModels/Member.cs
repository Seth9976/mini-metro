using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x0200010C RID: 268
	[Serializable]
	public class Member : PlayFabBaseModel
	{
		// Token: 0x040006A1 RID: 1697
		public Dictionary<string, string> MemberData;

		// Token: 0x040006A2 RID: 1698
		public EntityKey MemberEntity;

		// Token: 0x040006A3 RID: 1699
		public string PubSubConnectionHandle;
	}
}
