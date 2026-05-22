using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.GroupsModels
{
	// Token: 0x02000157 RID: 343
	[Serializable]
	public class ApplyToGroupRequest : PlayFabRequestCommon
	{
		// Token: 0x040007AE RID: 1966
		public bool? AutoAcceptOutstandingInvite;

		// Token: 0x040007AF RID: 1967
		public Dictionary<string, string> CustomTags;

		// Token: 0x040007B0 RID: 1968
		public EntityKey Entity;

		// Token: 0x040007B1 RID: 1969
		public EntityKey Group;
	}
}
