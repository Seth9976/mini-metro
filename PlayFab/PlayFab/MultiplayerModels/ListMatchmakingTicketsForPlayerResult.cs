using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x020000F5 RID: 245
	[Serializable]
	public class ListMatchmakingTicketsForPlayerResult : PlayFabResultCommon
	{
		// Token: 0x04000648 RID: 1608
		public List<string> TicketIds;
	}
}
