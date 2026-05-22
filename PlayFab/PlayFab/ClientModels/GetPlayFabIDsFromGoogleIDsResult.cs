using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x0200031C RID: 796
	[Serializable]
	public class GetPlayFabIDsFromGoogleIDsResult : PlayFabResultCommon
	{
		// Token: 0x0400112F RID: 4399
		public List<GooglePlayFabIdPair> Data;
	}
}
