using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x0200032A RID: 810
	[Serializable]
	public class GetPlayFabIDsFromTwitchIDsResult : PlayFabResultCommon
	{
		// Token: 0x0400113E RID: 4414
		public List<TwitchPlayFabIdPair> Data;
	}
}
