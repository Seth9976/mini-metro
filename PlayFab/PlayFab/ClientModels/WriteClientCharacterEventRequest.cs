using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000425 RID: 1061
	[Serializable]
	public class WriteClientCharacterEventRequest : PlayFabRequestCommon
	{
		// Token: 0x04001491 RID: 5265
		public Dictionary<string, object> Body;

		// Token: 0x04001492 RID: 5266
		public string CharacterId;

		// Token: 0x04001493 RID: 5267
		public Dictionary<string, string> CustomTags;

		// Token: 0x04001494 RID: 5268
		public string EventName;

		// Token: 0x04001495 RID: 5269
		public DateTime? Timestamp;
	}
}
