using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000385 RID: 901
	[Serializable]
	public class MatchmakeResult : PlayFabResultCommon
	{
		// Token: 0x04001290 RID: 4752
		public string Expires;

		// Token: 0x04001291 RID: 4753
		public string LobbyID;

		// Token: 0x04001292 RID: 4754
		public int? PollWaitTimeMS;

		// Token: 0x04001293 RID: 4755
		public string ServerIPV4Address;

		// Token: 0x04001294 RID: 4756
		public string ServerIPV6Address;

		// Token: 0x04001295 RID: 4757
		public int? ServerPort;

		// Token: 0x04001296 RID: 4758
		public string ServerPublicDNSName;

		// Token: 0x04001297 RID: 4759
		public MatchmakeStatus? Status;

		// Token: 0x04001298 RID: 4760
		public string Ticket;
	}
}
