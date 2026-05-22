using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.GroupsModels
{
	// Token: 0x02000155 RID: 341
	[Serializable]
	public class AcceptGroupInvitationRequest : PlayFabRequestCommon
	{
		// Token: 0x040007A7 RID: 1959
		public Dictionary<string, string> CustomTags;

		// Token: 0x040007A8 RID: 1960
		public EntityKey Entity;

		// Token: 0x040007A9 RID: 1961
		public EntityKey Group;
	}
}
