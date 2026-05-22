using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.GroupsModels
{
	// Token: 0x0200017E RID: 382
	[Serializable]
	public class RemoveGroupInvitationRequest : PlayFabRequestCommon
	{
		// Token: 0x0400081E RID: 2078
		public Dictionary<string, string> CustomTags;

		// Token: 0x0400081F RID: 2079
		public EntityKey Entity;

		// Token: 0x04000820 RID: 2080
		public EntityKey Group;
	}
}
