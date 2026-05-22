using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x020000D4 RID: 212
	[Serializable]
	public class GetTitleMultiplayerServersQuotaChangeRequest : PlayFabRequestCommon
	{
		// Token: 0x040005F4 RID: 1524
		public Dictionary<string, string> CustomTags;

		// Token: 0x040005F5 RID: 1525
		public string RequestId;
	}
}
