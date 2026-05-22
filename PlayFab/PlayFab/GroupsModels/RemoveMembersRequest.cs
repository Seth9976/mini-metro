using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.GroupsModels
{
	// Token: 0x0200017F RID: 383
	[Serializable]
	public class RemoveMembersRequest : PlayFabRequestCommon
	{
		// Token: 0x04000821 RID: 2081
		public Dictionary<string, string> CustomTags;

		// Token: 0x04000822 RID: 2082
		public EntityKey Group;

		// Token: 0x04000823 RID: 2083
		public List<EntityKey> Members;

		// Token: 0x04000824 RID: 2084
		public string RoleId;
	}
}
