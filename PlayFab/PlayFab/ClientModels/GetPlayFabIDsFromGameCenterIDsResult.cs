using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000318 RID: 792
	[Serializable]
	public class GetPlayFabIDsFromGameCenterIDsResult : PlayFabResultCommon
	{
		// Token: 0x0400112B RID: 4395
		public List<GameCenterPlayFabIdPair> Data;
	}
}
