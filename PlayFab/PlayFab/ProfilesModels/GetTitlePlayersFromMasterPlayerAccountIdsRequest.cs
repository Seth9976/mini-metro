using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ProfilesModels
{
	// Token: 0x0200005E RID: 94
	[Serializable]
	public class GetTitlePlayersFromMasterPlayerAccountIdsRequest : PlayFabRequestCommon
	{
		// Token: 0x040003AE RID: 942
		public Dictionary<string, string> CustomTags;

		// Token: 0x040003AF RID: 943
		public List<string> MasterPlayerAccountIds;

		// Token: 0x040003B0 RID: 944
		public string TitleId;
	}
}
