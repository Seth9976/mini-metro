using System;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x02000145 RID: 325
	[Serializable]
	public class VirtualMachineSummary : PlayFabBaseModel
	{
		// Token: 0x04000774 RID: 1908
		public string HealthStatus;

		// Token: 0x04000775 RID: 1909
		public string State;

		// Token: 0x04000776 RID: 1910
		public string VmId;
	}
}
