using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.GroupsModels
{
	// Token: 0x02000183 RID: 387
	[Serializable]
	public class UpdateGroupRoleRequest : PlayFabRequestCommon
	{
		// Token: 0x04000831 RID: 2097
		public Dictionary<string, string> CustomTags;

		// Token: 0x04000832 RID: 2098
		public int? ExpectedProfileVersion;

		// Token: 0x04000833 RID: 2099
		public EntityKey Group;

		// Token: 0x04000834 RID: 2100
		public string RoleId;

		// Token: 0x04000835 RID: 2101
		public string RoleName;
	}
}
