using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020002A4 RID: 676
	[Serializable]
	public class AddUsernamePasswordRequest : PlayFabRequestCommon
	{
		// Token: 0x04000E1A RID: 3610
		public Dictionary<string, string> CustomTags;

		// Token: 0x04000E1B RID: 3611
		public string Email;

		// Token: 0x04000E1C RID: 3612
		public string Password;

		// Token: 0x04000E1D RID: 3613
		public string Username;
	}
}
