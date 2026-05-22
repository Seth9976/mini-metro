using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.GroupsModels
{
	// Token: 0x0200015D RID: 349
	[Serializable]
	public class CreateGroupRoleRequest : PlayFabRequestCommon
	{
		// Token: 0x040007C7 RID: 1991
		public Dictionary<string, string> CustomTags;

		// Token: 0x040007C8 RID: 1992
		public EntityKey Group;

		// Token: 0x040007C9 RID: 1993
		public string RoleId;

		// Token: 0x040007CA RID: 1994
		public string RoleName;
	}
}
