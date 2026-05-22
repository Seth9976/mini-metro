using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.GroupsModels
{
	// Token: 0x02000177 RID: 375
	[Serializable]
	public class ListGroupMembersResponse : PlayFabResultCommon
	{
		// Token: 0x0400080E RID: 2062
		public List<EntityMemberRole> Members;
	}
}
