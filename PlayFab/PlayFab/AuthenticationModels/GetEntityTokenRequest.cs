using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.AuthenticationModels
{
	// Token: 0x02000435 RID: 1077
	[Serializable]
	public class GetEntityTokenRequest : PlayFabRequestCommon
	{
		// Token: 0x04001780 RID: 6016
		public Dictionary<string, string> CustomTags;

		// Token: 0x04001781 RID: 6017
		public EntityKey Entity;
	}
}
