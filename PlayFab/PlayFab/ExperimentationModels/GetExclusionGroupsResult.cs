using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ExperimentationModels
{
	// Token: 0x02000194 RID: 404
	[Serializable]
	public class GetExclusionGroupsResult : PlayFabResultCommon
	{
		// Token: 0x04000871 RID: 2161
		public List<ExperimentExclusionGroup> ExclusionGroups;
	}
}
