using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x020000EC RID: 236
	[Serializable]
	public class ListCertificateSummariesRequest : PlayFabRequestCommon
	{
		// Token: 0x04000634 RID: 1588
		public Dictionary<string, string> CustomTags;

		// Token: 0x04000635 RID: 1589
		public int? PageSize;

		// Token: 0x04000636 RID: 1590
		public string SkipToken;
	}
}
