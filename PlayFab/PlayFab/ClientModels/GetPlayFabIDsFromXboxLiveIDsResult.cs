using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x0200032C RID: 812
	[Serializable]
	public class GetPlayFabIDsFromXboxLiveIDsResult : PlayFabResultCommon
	{
		// Token: 0x04001141 RID: 4417
		public List<XboxLiveAccountPlayFabIdPair> Data;
	}
}
