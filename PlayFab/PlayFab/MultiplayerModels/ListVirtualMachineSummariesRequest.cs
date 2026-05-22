using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x02000100 RID: 256
	[Serializable]
	public class ListVirtualMachineSummariesRequest : PlayFabRequestCommon
	{
		// Token: 0x04000660 RID: 1632
		public string BuildId;

		// Token: 0x04000661 RID: 1633
		public Dictionary<string, string> CustomTags;

		// Token: 0x04000662 RID: 1634
		public int? PageSize;

		// Token: 0x04000663 RID: 1635
		public string Region;

		// Token: 0x04000664 RID: 1636
		public string SkipToken;
	}
}
