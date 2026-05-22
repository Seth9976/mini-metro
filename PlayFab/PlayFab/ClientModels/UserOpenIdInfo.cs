using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000411 RID: 1041
	[Serializable]
	public class UserOpenIdInfo : PlayFabBaseModel
	{
		// Token: 0x0400143C RID: 5180
		public string ConnectionId;

		// Token: 0x0400143D RID: 5181
		public string Issuer;

		// Token: 0x0400143E RID: 5182
		public string Subject;
	}
}
