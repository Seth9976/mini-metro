using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.GroupsModels
{
	// Token: 0x02000163 RID: 355
	[Serializable]
	public class EntityMemberRole : PlayFabBaseModel
	{
		// Token: 0x040007D5 RID: 2005
		public List<EntityWithLineage> Members;

		// Token: 0x040007D6 RID: 2006
		public string RoleId;

		// Token: 0x040007D7 RID: 2007
		public string RoleName;
	}
}
