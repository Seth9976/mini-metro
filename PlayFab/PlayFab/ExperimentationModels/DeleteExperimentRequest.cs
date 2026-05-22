using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ExperimentationModels
{
	// Token: 0x0200018B RID: 395
	[Serializable]
	public class DeleteExperimentRequest : PlayFabRequestCommon
	{
		// Token: 0x04000853 RID: 2131
		public Dictionary<string, string> CustomTags;

		// Token: 0x04000854 RID: 2132
		public string ExperimentId;
	}
}
