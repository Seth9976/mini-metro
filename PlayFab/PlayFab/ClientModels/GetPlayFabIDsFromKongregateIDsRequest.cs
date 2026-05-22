using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x0200031F RID: 799
	[Serializable]
	public class GetPlayFabIDsFromKongregateIDsRequest : PlayFabRequestCommon
	{
		// Token: 0x04001132 RID: 4402
		public List<string> KongregateIDs;
	}
}
