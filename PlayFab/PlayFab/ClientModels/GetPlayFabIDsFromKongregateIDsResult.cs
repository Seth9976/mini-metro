using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000320 RID: 800
	[Serializable]
	public class GetPlayFabIDsFromKongregateIDsResult : PlayFabResultCommon
	{
		// Token: 0x04001133 RID: 4403
		public List<KongregatePlayFabIdPair> Data;
	}
}
