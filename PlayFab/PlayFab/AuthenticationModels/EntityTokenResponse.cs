using System;
using PlayFab.SharedModels;

namespace PlayFab.AuthenticationModels
{
	// Token: 0x02000434 RID: 1076
	[Serializable]
	public class EntityTokenResponse : PlayFabBaseModel
	{
		// Token: 0x0400177D RID: 6013
		public EntityKey Entity;

		// Token: 0x0400177E RID: 6014
		public string EntityToken;

		// Token: 0x0400177F RID: 6015
		public DateTime? TokenExpiration;
	}
}
