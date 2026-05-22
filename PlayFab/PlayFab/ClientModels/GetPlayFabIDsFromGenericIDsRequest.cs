using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000319 RID: 793
	[Serializable]
	public class GetPlayFabIDsFromGenericIDsRequest : PlayFabRequestCommon
	{
		// Token: 0x0400112C RID: 4396
		public List<GenericServiceId> GenericIDs;
	}
}
