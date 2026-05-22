using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.GroupsModels
{
	// Token: 0x02000159 RID: 345
	[Serializable]
	public class BlockEntityRequest : PlayFabRequestCommon
	{
		// Token: 0x040007B5 RID: 1973
		public Dictionary<string, string> CustomTags;

		// Token: 0x040007B6 RID: 1974
		public EntityKey Entity;

		// Token: 0x040007B7 RID: 1975
		public EntityKey Group;
	}
}
