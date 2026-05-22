using System;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x02000080 RID: 128
	[Serializable]
	public class Certificate : PlayFabBaseModel
	{
		// Token: 0x04000470 RID: 1136
		public string Base64EncodedValue;

		// Token: 0x04000471 RID: 1137
		public string Name;

		// Token: 0x04000472 RID: 1138
		public string Password;
	}
}
