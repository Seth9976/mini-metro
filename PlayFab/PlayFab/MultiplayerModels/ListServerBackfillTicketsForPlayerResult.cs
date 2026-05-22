using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x020000FD RID: 253
	[Serializable]
	public class ListServerBackfillTicketsForPlayerResult : PlayFabResultCommon
	{
		// Token: 0x0400065D RID: 1629
		public List<string> TicketIds;
	}
}
