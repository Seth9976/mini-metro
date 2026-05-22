using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000428 RID: 1064
	[Serializable]
	public class WriteTitleEventRequest : PlayFabRequestCommon
	{
		// Token: 0x0400149B RID: 5275
		public Dictionary<string, object> Body;

		// Token: 0x0400149C RID: 5276
		public Dictionary<string, string> CustomTags;

		// Token: 0x0400149D RID: 5277
		public string EventName;

		// Token: 0x0400149E RID: 5278
		public DateTime? Timestamp;
	}
}
