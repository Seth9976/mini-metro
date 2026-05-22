using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.GroupsModels
{
	// Token: 0x02000178 RID: 376
	[Serializable]
	public class ListMembershipOpportunitiesRequest : PlayFabRequestCommon
	{
		// Token: 0x0400080F RID: 2063
		public Dictionary<string, string> CustomTags;

		// Token: 0x04000810 RID: 2064
		public EntityKey Entity;
	}
}
