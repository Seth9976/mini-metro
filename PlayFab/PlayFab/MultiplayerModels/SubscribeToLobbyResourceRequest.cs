using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x02000131 RID: 305
	[Serializable]
	public class SubscribeToLobbyResourceRequest : PlayFabRequestCommon
	{
		// Token: 0x04000725 RID: 1829
		public Dictionary<string, string> CustomTags;

		// Token: 0x04000726 RID: 1830
		public EntityKey EntityKey;

		// Token: 0x04000727 RID: 1831
		public string PubSubConnectionHandle;

		// Token: 0x04000728 RID: 1832
		public string ResourceId;

		// Token: 0x04000729 RID: 1833
		public uint SubscriptionVersion;

		// Token: 0x0400072A RID: 1834
		public SubscriptionType Type;
	}
}
