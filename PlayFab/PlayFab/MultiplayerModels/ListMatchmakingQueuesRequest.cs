using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x020000F2 RID: 242
	[Serializable]
	public class ListMatchmakingQueuesRequest : PlayFabRequestCommon
	{
		// Token: 0x04000643 RID: 1603
		public Dictionary<string, string> CustomTags;
	}
}
