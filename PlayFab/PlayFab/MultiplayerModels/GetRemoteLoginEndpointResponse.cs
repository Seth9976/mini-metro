using System;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x020000CF RID: 207
	[Serializable]
	public class GetRemoteLoginEndpointResponse : PlayFabResultCommon
	{
		// Token: 0x040005E3 RID: 1507
		public string IPV4Address;

		// Token: 0x040005E4 RID: 1508
		public int Port;
	}
}
