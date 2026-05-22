using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ExperimentationModels
{
	// Token: 0x02000198 RID: 408
	[Serializable]
	public class GetExperimentsResult : PlayFabResultCommon
	{
		// Token: 0x04000876 RID: 2166
		public List<Experiment> Experiments;
	}
}
