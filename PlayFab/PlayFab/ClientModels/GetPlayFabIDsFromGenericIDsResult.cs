using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x0200031A RID: 794
	[Serializable]
	public class GetPlayFabIDsFromGenericIDsResult : PlayFabResultCommon
	{
		// Token: 0x0400112D RID: 4397
		public List<GenericPlayFabIdPair> Data;
	}
}
