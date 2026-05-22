using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000323 RID: 803
	[Serializable]
	public class GetPlayFabIDsFromNintendoSwitchDeviceIdsRequest : PlayFabRequestCommon
	{
		// Token: 0x04001136 RID: 4406
		public List<string> NintendoSwitchDeviceIds;
	}
}
