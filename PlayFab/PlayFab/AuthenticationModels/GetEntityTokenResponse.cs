using System;
using PlayFab.SharedModels;

namespace PlayFab.AuthenticationModels
{
	// Token: 0x02000436 RID: 1078
	[Serializable]
	public class GetEntityTokenResponse : PlayFabResultCommon
	{
		// Token: 0x04001782 RID: 6018
		public EntityKey Entity;

		// Token: 0x04001783 RID: 6019
		public string EntityToken;

		// Token: 0x04001784 RID: 6020
		public DateTime? TokenExpiration;
	}
}
