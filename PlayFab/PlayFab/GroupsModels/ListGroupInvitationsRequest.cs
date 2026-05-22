using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.GroupsModels
{
	// Token: 0x02000174 RID: 372
	[Serializable]
	public class ListGroupInvitationsRequest : PlayFabRequestCommon
	{
		// Token: 0x04000809 RID: 2057
		public Dictionary<string, string> CustomTags;

		// Token: 0x0400080A RID: 2058
		public EntityKey Group;
	}
}
