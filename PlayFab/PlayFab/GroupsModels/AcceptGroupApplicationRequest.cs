using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.GroupsModels
{
	// Token: 0x02000154 RID: 340
	[Serializable]
	public class AcceptGroupApplicationRequest : PlayFabRequestCommon
	{
		// Token: 0x040007A4 RID: 1956
		public Dictionary<string, string> CustomTags;

		// Token: 0x040007A5 RID: 1957
		public EntityKey Entity;

		// Token: 0x040007A6 RID: 1958
		public EntityKey Group;
	}
}
