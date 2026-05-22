using System;
using PlayFab.SharedModels;

namespace PlayFab.GroupsModels
{
	// Token: 0x0200016D RID: 365
	[Serializable]
	public class InviteToGroupResponse : PlayFabResultCommon
	{
		// Token: 0x040007F9 RID: 2041
		public DateTime Expires;

		// Token: 0x040007FA RID: 2042
		public EntityKey Group;

		// Token: 0x040007FB RID: 2043
		public EntityWithLineage InvitedByEntity;

		// Token: 0x040007FC RID: 2044
		public EntityWithLineage InvitedEntity;

		// Token: 0x040007FD RID: 2045
		public string RoleId;
	}
}
