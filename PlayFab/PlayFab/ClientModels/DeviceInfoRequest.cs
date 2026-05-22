using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020002CF RID: 719
	[Serializable]
	public class DeviceInfoRequest : PlayFabRequestCommon
	{
		// Token: 0x0400103C RID: 4156
		public Dictionary<string, object> Info;
	}
}
