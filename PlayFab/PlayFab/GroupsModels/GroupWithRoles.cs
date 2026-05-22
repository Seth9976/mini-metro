using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.GroupsModels
{
	// Token: 0x0200016B RID: 363
	[Serializable]
	public class GroupWithRoles : PlayFabBaseModel
	{
		// Token: 0x040007F0 RID: 2032
		public EntityKey Group;

		// Token: 0x040007F1 RID: 2033
		public string GroupName;

		// Token: 0x040007F2 RID: 2034
		public int ProfileVersion;

		// Token: 0x040007F3 RID: 2035
		public List<GroupRole> Roles;
	}
}
