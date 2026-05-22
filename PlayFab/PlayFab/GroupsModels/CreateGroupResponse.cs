using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.GroupsModels
{
	// Token: 0x0200015C RID: 348
	[Serializable]
	public class CreateGroupResponse : PlayFabResultCommon
	{
		// Token: 0x040007C0 RID: 1984
		public string AdminRoleId;

		// Token: 0x040007C1 RID: 1985
		public DateTime Created;

		// Token: 0x040007C2 RID: 1986
		public EntityKey Group;

		// Token: 0x040007C3 RID: 1987
		public string GroupName;

		// Token: 0x040007C4 RID: 1988
		public string MemberRoleId;

		// Token: 0x040007C5 RID: 1989
		public int ProfileVersion;

		// Token: 0x040007C6 RID: 1990
		public Dictionary<string, string> Roles;
	}
}
