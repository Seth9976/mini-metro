using System;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x02000086 RID: 134
	[Serializable]
	public class CoreCapacityChange : PlayFabBaseModel
	{
		// Token: 0x04000481 RID: 1153
		public int NewCoreLimit;

		// Token: 0x04000482 RID: 1154
		public string Region;

		// Token: 0x04000483 RID: 1155
		public AzureVmFamily VmFamily;
	}
}
