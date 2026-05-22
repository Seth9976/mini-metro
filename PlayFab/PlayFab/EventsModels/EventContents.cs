using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.EventsModels
{
	// Token: 0x020001A8 RID: 424
	[Serializable]
	public class EventContents : PlayFabBaseModel
	{
		// Token: 0x040008B7 RID: 2231
		public Dictionary<string, string> CustomTags;

		// Token: 0x040008B8 RID: 2232
		public EntityKey Entity;

		// Token: 0x040008B9 RID: 2233
		public string EventNamespace;

		// Token: 0x040008BA RID: 2234
		public string Name;

		// Token: 0x040008BB RID: 2235
		public string OriginalId;

		// Token: 0x040008BC RID: 2236
		public DateTime? OriginalTimestamp;

		// Token: 0x040008BD RID: 2237
		public object Payload;

		// Token: 0x040008BE RID: 2238
		public string PayloadJSON;
	}
}
