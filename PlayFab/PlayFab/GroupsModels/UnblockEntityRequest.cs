using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.GroupsModels
{
	// Token: 0x02000180 RID: 384
	[Serializable]
	public class UnblockEntityRequest : PlayFabRequestCommon
	{
		// Token: 0x04000825 RID: 2085
		public Dictionary<string, string> CustomTags;

		// Token: 0x04000826 RID: 2086
		public EntityKey Entity;

		// Token: 0x04000827 RID: 2087
		public EntityKey Group;
	}
}
