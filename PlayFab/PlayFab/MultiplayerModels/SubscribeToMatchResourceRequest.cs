using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x02000133 RID: 307
	[Serializable]
	public class SubscribeToMatchResourceRequest : PlayFabRequestCommon
	{
		// Token: 0x0400072C RID: 1836
		public Dictionary<string, string> CustomTags;

		// Token: 0x0400072D RID: 1837
		public EntityKey EntityKey;

		// Token: 0x0400072E RID: 1838
		public string PubSubConnectionHandle;

		// Token: 0x0400072F RID: 1839
		public string ResourceId;

		// Token: 0x04000730 RID: 1840
		public uint SubscriptionVersion;

		// Token: 0x04000731 RID: 1841
		public string Type;
	}
}
