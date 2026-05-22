using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ExperimentationModels
{
	// Token: 0x02000196 RID: 406
	[Serializable]
	public class GetExclusionGroupTrafficResult : PlayFabResultCommon
	{
		// Token: 0x04000874 RID: 2164
		public List<ExclusionGroupTrafficAllocation> TrafficAllocations;
	}
}
