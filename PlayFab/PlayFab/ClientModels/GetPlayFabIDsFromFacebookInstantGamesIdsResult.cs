using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000316 RID: 790
	[Serializable]
	public class GetPlayFabIDsFromFacebookInstantGamesIdsResult : PlayFabResultCommon
	{
		// Token: 0x04001129 RID: 4393
		public List<FacebookInstantGamesPlayFabIdPair> Data;
	}
}
