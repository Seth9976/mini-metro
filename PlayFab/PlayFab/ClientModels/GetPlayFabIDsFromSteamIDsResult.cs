using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000328 RID: 808
	[Serializable]
	public class GetPlayFabIDsFromSteamIDsResult : PlayFabResultCommon
	{
		// Token: 0x0400113C RID: 4412
		public List<SteamPlayFabIdPair> Data;
	}
}
