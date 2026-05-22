using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ProfilesModels
{
	// Token: 0x0200005A RID: 90
	[Serializable]
	public class GetEntityProfilesRequest : PlayFabRequestCommon
	{
		// Token: 0x040003A7 RID: 935
		public Dictionary<string, string> CustomTags;

		// Token: 0x040003A8 RID: 936
		public bool? DataAsObject;

		// Token: 0x040003A9 RID: 937
		public List<EntityKey> Entities;
	}
}
