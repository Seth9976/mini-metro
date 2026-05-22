using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.GroupsModels
{
	// Token: 0x0200015A RID: 346
	[Serializable]
	public class ChangeMemberRoleRequest : PlayFabRequestCommon
	{
		// Token: 0x040007B8 RID: 1976
		public Dictionary<string, string> CustomTags;

		// Token: 0x040007B9 RID: 1977
		public string DestinationRoleId;

		// Token: 0x040007BA RID: 1978
		public EntityKey Group;

		// Token: 0x040007BB RID: 1979
		public List<EntityKey> Members;

		// Token: 0x040007BC RID: 1980
		public string OriginRoleId;
	}
}
