using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000326 RID: 806
	[Serializable]
	public class GetPlayFabIDsFromPSNAccountIDsResult : PlayFabResultCommon
	{
		// Token: 0x0400113A RID: 4410
		public List<PSNAccountPlayFabIdPair> Data;
	}
}
