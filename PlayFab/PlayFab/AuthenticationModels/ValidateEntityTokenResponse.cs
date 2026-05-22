using System;
using PlayFab.SharedModels;

namespace PlayFab.AuthenticationModels
{
	// Token: 0x0200043A RID: 1082
	[Serializable]
	public class ValidateEntityTokenResponse : PlayFabResultCommon
	{
		// Token: 0x040017A2 RID: 6050
		public EntityKey Entity;

		// Token: 0x040017A3 RID: 6051
		public IdentifiedDeviceType? IdentifiedDeviceType;

		// Token: 0x040017A4 RID: 6052
		public LoginIdentityProvider? IdentityProvider;

		// Token: 0x040017A5 RID: 6053
		public string IdentityProviderIssuedId;

		// Token: 0x040017A6 RID: 6054
		public EntityLineage Lineage;
	}
}
