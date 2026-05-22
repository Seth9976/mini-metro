using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.GroupsModels
{
	// Token: 0x02000175 RID: 373
	[Serializable]
	public class ListGroupInvitationsResponse : PlayFabResultCommon
	{
		// Token: 0x0400080B RID: 2059
		public List<GroupInvitation> Invitations;
	}
}
