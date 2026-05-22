using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000322 RID: 802
	[Serializable]
	public class GetPlayFabIDsFromNintendoServiceAccountIdsResult : PlayFabResultCommon
	{
		// Token: 0x04001135 RID: 4405
		public List<NintendoServiceAccountPlayFabIdPair> Data;
	}
}
