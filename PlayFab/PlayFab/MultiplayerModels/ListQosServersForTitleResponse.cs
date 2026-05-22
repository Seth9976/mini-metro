using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x020000FB RID: 251
	[Serializable]
	public class ListQosServersForTitleResponse : PlayFabResultCommon
	{
		// Token: 0x04000657 RID: 1623
		public int PageSize;

		// Token: 0x04000658 RID: 1624
		public List<QosServer> QosServers;

		// Token: 0x04000659 RID: 1625
		public string SkipToken;
	}
}
