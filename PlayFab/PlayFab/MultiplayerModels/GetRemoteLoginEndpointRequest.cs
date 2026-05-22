using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x020000CE RID: 206
	[Serializable]
	public class GetRemoteLoginEndpointRequest : PlayFabRequestCommon
	{
		// Token: 0x040005DF RID: 1503
		public string BuildId;

		// Token: 0x040005E0 RID: 1504
		public Dictionary<string, string> CustomTags;

		// Token: 0x040005E1 RID: 1505
		public string Region;

		// Token: 0x040005E2 RID: 1506
		public string VmId;
	}
}
