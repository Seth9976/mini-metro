using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x020000F6 RID: 246
	[Serializable]
	public class ListMultiplayerServersRequest : PlayFabRequestCommon
	{
		// Token: 0x04000649 RID: 1609
		public string BuildId;

		// Token: 0x0400064A RID: 1610
		public Dictionary<string, string> CustomTags;

		// Token: 0x0400064B RID: 1611
		public int? PageSize;

		// Token: 0x0400064C RID: 1612
		public string Region;

		// Token: 0x0400064D RID: 1613
		public string SkipToken;
	}
}
