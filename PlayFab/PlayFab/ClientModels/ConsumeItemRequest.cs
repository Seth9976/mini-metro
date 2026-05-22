using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020002BC RID: 700
	[Serializable]
	public class ConsumeItemRequest : PlayFabRequestCommon
	{
		// Token: 0x04000E73 RID: 3699
		public string CharacterId;

		// Token: 0x04000E74 RID: 3700
		public int ConsumeCount;

		// Token: 0x04000E75 RID: 3701
		public Dictionary<string, string> CustomTags;

		// Token: 0x04000E76 RID: 3702
		public string ItemInstanceId;
	}
}
