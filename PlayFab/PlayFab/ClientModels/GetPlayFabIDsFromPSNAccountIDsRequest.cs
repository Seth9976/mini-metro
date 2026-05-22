using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000325 RID: 805
	[Serializable]
	public class GetPlayFabIDsFromPSNAccountIDsRequest : PlayFabRequestCommon
	{
		// Token: 0x04001138 RID: 4408
		public int? IssuerId;

		// Token: 0x04001139 RID: 4409
		public List<string> PSNAccountIDs;
	}
}
