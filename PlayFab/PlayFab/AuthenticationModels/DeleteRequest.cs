using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.AuthenticationModels
{
	// Token: 0x02000430 RID: 1072
	[Serializable]
	public class DeleteRequest : PlayFabRequestCommon
	{
		// Token: 0x04001773 RID: 6003
		public Dictionary<string, string> CustomTags;

		// Token: 0x04001774 RID: 6004
		public EntityKey Entity;
	}
}
