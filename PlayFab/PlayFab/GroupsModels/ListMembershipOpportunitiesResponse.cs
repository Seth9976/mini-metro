using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.GroupsModels
{
	// Token: 0x02000179 RID: 377
	[Serializable]
	public class ListMembershipOpportunitiesResponse : PlayFabResultCommon
	{
		// Token: 0x04000811 RID: 2065
		public List<GroupApplication> Applications;

		// Token: 0x04000812 RID: 2066
		public List<GroupInvitation> Invitations;
	}
}
