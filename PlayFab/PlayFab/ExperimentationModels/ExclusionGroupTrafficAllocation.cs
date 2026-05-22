using System;
using PlayFab.SharedModels;

namespace PlayFab.ExperimentationModels
{
	// Token: 0x0200018E RID: 398
	[Serializable]
	public class ExclusionGroupTrafficAllocation : PlayFabBaseModel
	{
		// Token: 0x04000857 RID: 2135
		public string ExperimentId;

		// Token: 0x04000858 RID: 2136
		public uint TrafficAllocation;
	}
}
