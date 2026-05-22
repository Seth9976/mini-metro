using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x02000101 RID: 257
	[Serializable]
	public class ListVirtualMachineSummariesResponse : PlayFabResultCommon
	{
		// Token: 0x04000665 RID: 1637
		public int PageSize;

		// Token: 0x04000666 RID: 1638
		public string SkipToken;

		// Token: 0x04000667 RID: 1639
		public List<VirtualMachineSummary> VirtualMachines;
	}
}
