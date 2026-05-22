using System;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x02000085 RID: 133
	[Serializable]
	public class CoreCapacity : PlayFabBaseModel
	{
		// Token: 0x0400047D RID: 1149
		public int Available;

		// Token: 0x0400047E RID: 1150
		public string Region;

		// Token: 0x0400047F RID: 1151
		public int Total;

		// Token: 0x04000480 RID: 1152
		public AzureVmFamily? VmFamily;
	}
}
