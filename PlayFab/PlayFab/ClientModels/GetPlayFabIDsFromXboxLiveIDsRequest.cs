using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x0200032B RID: 811
	[Serializable]
	public class GetPlayFabIDsFromXboxLiveIDsRequest : PlayFabRequestCommon
	{
		// Token: 0x0400113F RID: 4415
		public string Sandbox;

		// Token: 0x04001140 RID: 4416
		public List<string> XboxLiveAccountIDs;
	}
}
