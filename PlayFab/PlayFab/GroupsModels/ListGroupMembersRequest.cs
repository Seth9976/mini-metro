using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.GroupsModels
{
	// Token: 0x02000176 RID: 374
	[Serializable]
	public class ListGroupMembersRequest : PlayFabRequestCommon
	{
		// Token: 0x0400080C RID: 2060
		public Dictionary<string, string> CustomTags;

		// Token: 0x0400080D RID: 2061
		public EntityKey Group;
	}
}
