using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000321 RID: 801
	[Serializable]
	public class GetPlayFabIDsFromNintendoServiceAccountIdsRequest : PlayFabRequestCommon
	{
		// Token: 0x04001134 RID: 4404
		public List<string> NintendoAccountIds;
	}
}
