using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020002A0 RID: 672
	[Serializable]
	public class AddOrUpdateContactEmailRequest : PlayFabRequestCommon
	{
		// Token: 0x04000E16 RID: 3606
		public Dictionary<string, string> CustomTags;

		// Token: 0x04000E17 RID: 3607
		public string EmailAddress;
	}
}
