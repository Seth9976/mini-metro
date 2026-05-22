using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.GroupsModels
{
	// Token: 0x02000160 RID: 352
	[Serializable]
	public class DeleteRoleRequest : PlayFabRequestCommon
	{
		// Token: 0x040007D0 RID: 2000
		public Dictionary<string, string> CustomTags;

		// Token: 0x040007D1 RID: 2001
		public EntityKey Group;

		// Token: 0x040007D2 RID: 2002
		public string RoleId;
	}
}
