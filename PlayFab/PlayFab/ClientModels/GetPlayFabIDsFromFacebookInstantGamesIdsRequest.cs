using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000315 RID: 789
	[Serializable]
	public class GetPlayFabIDsFromFacebookInstantGamesIdsRequest : PlayFabRequestCommon
	{
		// Token: 0x04001128 RID: 4392
		public List<string> FacebookInstantGamesIds;
	}
}
