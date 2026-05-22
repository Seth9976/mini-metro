using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ProfilesModels
{
	// Token: 0x0200005F RID: 95
	[Serializable]
	public class GetTitlePlayersFromMasterPlayerAccountIdsResponse : PlayFabResultCommon
	{
		// Token: 0x040003B1 RID: 945
		public string TitleId;

		// Token: 0x040003B2 RID: 946
		public Dictionary<string, EntityKey> TitlePlayerAccounts;
	}
}
