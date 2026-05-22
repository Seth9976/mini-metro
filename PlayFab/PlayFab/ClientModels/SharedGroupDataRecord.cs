using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020003BD RID: 957
	[Serializable]
	public class SharedGroupDataRecord : PlayFabBaseModel
	{
		// Token: 0x04001359 RID: 4953
		public DateTime LastUpdated;

		// Token: 0x0400135A RID: 4954
		public string LastUpdatedBy;

		// Token: 0x0400135B RID: 4955
		public UserDataPermission? Permission;

		// Token: 0x0400135C RID: 4956
		public string Value;
	}
}
