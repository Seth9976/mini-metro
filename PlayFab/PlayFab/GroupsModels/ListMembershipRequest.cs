using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.GroupsModels
{
	// Token: 0x0200017A RID: 378
	[Serializable]
	public class ListMembershipRequest : PlayFabRequestCommon
	{
		// Token: 0x04000813 RID: 2067
		public Dictionary<string, string> CustomTags;

		// Token: 0x04000814 RID: 2068
		public EntityKey Entity;
	}
}
