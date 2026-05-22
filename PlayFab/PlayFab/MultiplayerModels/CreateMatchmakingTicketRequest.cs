using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x02000090 RID: 144
	[Serializable]
	public class CreateMatchmakingTicketRequest : PlayFabRequestCommon
	{
		// Token: 0x04000502 RID: 1282
		public MatchmakingPlayer Creator;

		// Token: 0x04000503 RID: 1283
		public Dictionary<string, string> CustomTags;

		// Token: 0x04000504 RID: 1284
		public int GiveUpAfterSeconds;

		// Token: 0x04000505 RID: 1285
		public List<EntityKey> MembersToMatchWith;

		// Token: 0x04000506 RID: 1286
		public string QueueName;
	}
}
