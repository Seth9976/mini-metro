using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ProfilesModels
{
	// Token: 0x0200005C RID: 92
	[Serializable]
	public class GetGlobalPolicyRequest : PlayFabRequestCommon
	{
		// Token: 0x040003AB RID: 939
		public Dictionary<string, string> CustomTags;

		// Token: 0x040003AC RID: 940
		public EntityKey Entity;
	}
}
