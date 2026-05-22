using System;
using PlayFab.SharedModels;

namespace PlayFab.GroupsModels
{
	// Token: 0x0200015E RID: 350
	[Serializable]
	public class CreateGroupRoleResponse : PlayFabResultCommon
	{
		// Token: 0x040007CB RID: 1995
		public int ProfileVersion;

		// Token: 0x040007CC RID: 1996
		public string RoleId;

		// Token: 0x040007CD RID: 1997
		public string RoleName;
	}
}
