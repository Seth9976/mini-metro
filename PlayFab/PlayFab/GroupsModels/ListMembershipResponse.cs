using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.GroupsModels
{
	// Token: 0x0200017B RID: 379
	[Serializable]
	public class ListMembershipResponse : PlayFabResultCommon
	{
		// Token: 0x04000815 RID: 2069
		public List<GroupWithRoles> Groups;
	}
}
