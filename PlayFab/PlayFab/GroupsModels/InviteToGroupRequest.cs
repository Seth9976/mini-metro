using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.GroupsModels
{
	// Token: 0x0200016C RID: 364
	[Serializable]
	public class InviteToGroupRequest : PlayFabRequestCommon
	{
		// Token: 0x040007F4 RID: 2036
		public bool? AutoAcceptOutstandingApplication;

		// Token: 0x040007F5 RID: 2037
		public Dictionary<string, string> CustomTags;

		// Token: 0x040007F6 RID: 2038
		public EntityKey Entity;

		// Token: 0x040007F7 RID: 2039
		public EntityKey Group;

		// Token: 0x040007F8 RID: 2040
		public string RoleId;
	}
}
