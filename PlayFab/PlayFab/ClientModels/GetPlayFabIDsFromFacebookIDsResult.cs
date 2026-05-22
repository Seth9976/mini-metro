using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000314 RID: 788
	[Serializable]
	public class GetPlayFabIDsFromFacebookIDsResult : PlayFabResultCommon
	{
		// Token: 0x04001127 RID: 4391
		public List<FacebookPlayFabIdPair> Data;
	}
}
