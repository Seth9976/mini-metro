using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x0200031D RID: 797
	[Serializable]
	public class GetPlayFabIDsFromGooglePlayGamesPlayerIDsRequest : PlayFabRequestCommon
	{
		// Token: 0x04001130 RID: 4400
		public List<string> GooglePlayGamesPlayerIDs;
	}
}
