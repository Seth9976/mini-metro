using System;
using PlayFab.SharedModels;

namespace PlayFab.GroupsModels
{
	// Token: 0x02000169 RID: 361
	[Serializable]
	public class GroupInvitation : PlayFabBaseModel
	{
		// Token: 0x040007E9 RID: 2025
		public DateTime Expires;

		// Token: 0x040007EA RID: 2026
		public EntityKey Group;

		// Token: 0x040007EB RID: 2027
		public EntityWithLineage InvitedByEntity;

		// Token: 0x040007EC RID: 2028
		public EntityWithLineage InvitedEntity;

		// Token: 0x040007ED RID: 2029
		public string RoleId;
	}
}
