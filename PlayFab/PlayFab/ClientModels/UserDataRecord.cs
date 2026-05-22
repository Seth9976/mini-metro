using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000407 RID: 1031
	[Serializable]
	public class UserDataRecord : PlayFabBaseModel
	{
		// Token: 0x04001428 RID: 5160
		public DateTime LastUpdated;

		// Token: 0x04001429 RID: 5161
		public UserDataPermission? Permission;

		// Token: 0x0400142A RID: 5162
		public string Value;
	}
}
