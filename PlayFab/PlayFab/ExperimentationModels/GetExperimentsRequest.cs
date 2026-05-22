using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ExperimentationModels
{
	// Token: 0x02000197 RID: 407
	[Serializable]
	public class GetExperimentsRequest : PlayFabRequestCommon
	{
		// Token: 0x04000875 RID: 2165
		public Dictionary<string, string> CustomTags;
	}
}
