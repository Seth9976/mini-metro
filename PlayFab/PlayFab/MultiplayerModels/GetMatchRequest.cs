using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x020000C5 RID: 197
	[Serializable]
	public class GetMatchRequest : PlayFabRequestCommon
	{
		// Token: 0x040005BF RID: 1471
		public Dictionary<string, string> CustomTags;

		// Token: 0x040005C0 RID: 1472
		public bool EscapeObject;

		// Token: 0x040005C1 RID: 1473
		public string MatchId;

		// Token: 0x040005C2 RID: 1474
		public string QueueName;

		// Token: 0x040005C3 RID: 1475
		public bool ReturnMemberAttributes;
	}
}
