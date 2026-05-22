using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.EventsModels
{
	// Token: 0x020001AA RID: 426
	[Serializable]
	public class WriteEventsResponse : PlayFabResultCommon
	{
		// Token: 0x040008C1 RID: 2241
		public List<string> AssignedEventIds;
	}
}
