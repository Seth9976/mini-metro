using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x0200013C RID: 316
	[Serializable]
	public class UnsubscribeFromMatchResourceRequest : PlayFabRequestCommon
	{
		// Token: 0x0400074F RID: 1871
		public Dictionary<string, string> CustomTags;

		// Token: 0x04000750 RID: 1872
		public EntityKey EntityKey;

		// Token: 0x04000751 RID: 1873
		public string PubSubConnectionHandle;

		// Token: 0x04000752 RID: 1874
		public string ResourceId;

		// Token: 0x04000753 RID: 1875
		public uint SubscriptionVersion;

		// Token: 0x04000754 RID: 1876
		public string Type;
	}
}
