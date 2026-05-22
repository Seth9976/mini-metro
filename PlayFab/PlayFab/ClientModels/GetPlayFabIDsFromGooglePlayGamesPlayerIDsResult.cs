using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x0200031E RID: 798
	[Serializable]
	public class GetPlayFabIDsFromGooglePlayGamesPlayerIDsResult : PlayFabResultCommon
	{
		// Token: 0x04001131 RID: 4401
		public List<GooglePlayGamesPlayFabIdPair> Data;
	}
}
