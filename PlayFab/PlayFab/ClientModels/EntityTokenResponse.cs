using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020002D4 RID: 724
	[Serializable]
	public class EntityTokenResponse : PlayFabBaseModel
	{
		// Token: 0x04001043 RID: 4163
		public EntityKey Entity;

		// Token: 0x04001044 RID: 4164
		public string EntityToken;

		// Token: 0x04001045 RID: 4165
		public DateTime? TokenExpiration;
	}
}
