using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.AuthenticationModels
{
	// Token: 0x0200042E RID: 1070
	[Serializable]
	public class AuthenticateCustomIdRequest : PlayFabRequestCommon
	{
		// Token: 0x0400176F RID: 5999
		public string CustomId;

		// Token: 0x04001770 RID: 6000
		public Dictionary<string, string> CustomTags;
	}
}
