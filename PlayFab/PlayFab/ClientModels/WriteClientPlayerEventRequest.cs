using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000426 RID: 1062
	[Serializable]
	public class WriteClientPlayerEventRequest : PlayFabRequestCommon
	{
		// Token: 0x04001496 RID: 5270
		public Dictionary<string, object> Body;

		// Token: 0x04001497 RID: 5271
		public Dictionary<string, string> CustomTags;

		// Token: 0x04001498 RID: 5272
		public string EventName;

		// Token: 0x04001499 RID: 5273
		public DateTime? Timestamp;
	}
}
