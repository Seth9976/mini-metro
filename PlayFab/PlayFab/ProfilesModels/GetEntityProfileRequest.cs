using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ProfilesModels
{
	// Token: 0x02000058 RID: 88
	[Serializable]
	public class GetEntityProfileRequest : PlayFabRequestCommon
	{
		// Token: 0x040003A3 RID: 931
		public Dictionary<string, string> CustomTags;

		// Token: 0x040003A4 RID: 932
		public bool? DataAsObject;

		// Token: 0x040003A5 RID: 933
		public EntityKey Entity;
	}
}
