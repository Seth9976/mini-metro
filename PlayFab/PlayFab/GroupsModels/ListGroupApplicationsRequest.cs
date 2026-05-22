using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.GroupsModels
{
	// Token: 0x02000170 RID: 368
	[Serializable]
	public class ListGroupApplicationsRequest : PlayFabRequestCommon
	{
		// Token: 0x04000803 RID: 2051
		public Dictionary<string, string> CustomTags;

		// Token: 0x04000804 RID: 2052
		public EntityKey Group;
	}
}
