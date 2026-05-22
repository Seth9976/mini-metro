using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.GroupsModels
{
	// Token: 0x02000166 RID: 358
	[Serializable]
	public class GetGroupResponse : PlayFabResultCommon
	{
		// Token: 0x040007DD RID: 2013
		public string AdminRoleId;

		// Token: 0x040007DE RID: 2014
		public DateTime Created;

		// Token: 0x040007DF RID: 2015
		public EntityKey Group;

		// Token: 0x040007E0 RID: 2016
		public string GroupName;

		// Token: 0x040007E1 RID: 2017
		public string MemberRoleId;

		// Token: 0x040007E2 RID: 2018
		public int ProfileVersion;

		// Token: 0x040007E3 RID: 2019
		public Dictionary<string, string> Roles;
	}
}
