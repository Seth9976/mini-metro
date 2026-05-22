using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x0200013B RID: 315
	[Serializable]
	public class UnsubscribeFromLobbyResourceRequest : PlayFabRequestCommon
	{
		// Token: 0x04000749 RID: 1865
		public Dictionary<string, string> CustomTags;

		// Token: 0x0400074A RID: 1866
		public EntityKey EntityKey;

		// Token: 0x0400074B RID: 1867
		public string PubSubConnectionHandle;

		// Token: 0x0400074C RID: 1868
		public string ResourceId;

		// Token: 0x0400074D RID: 1869
		public uint SubscriptionVersion;

		// Token: 0x0400074E RID: 1870
		public SubscriptionType Type;
	}
}
