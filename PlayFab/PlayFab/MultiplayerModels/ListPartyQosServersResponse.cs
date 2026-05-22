using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x020000F9 RID: 249
	[Serializable]
	public class ListPartyQosServersResponse : PlayFabResultCommon
	{
		// Token: 0x04000652 RID: 1618
		public int PageSize;

		// Token: 0x04000653 RID: 1619
		public List<QosServer> QosServers;

		// Token: 0x04000654 RID: 1620
		public string SkipToken;
	}
}
