using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.EventsModels
{
	// Token: 0x020001A9 RID: 425
	[Serializable]
	public class WriteEventsRequest : PlayFabRequestCommon
	{
		// Token: 0x040008BF RID: 2239
		public Dictionary<string, string> CustomTags;

		// Token: 0x040008C0 RID: 2240
		public List<EventContents> Events;
	}
}
