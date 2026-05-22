using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ExperimentationModels
{
	// Token: 0x020001A0 RID: 416
	[Serializable]
	public class StartExperimentRequest : PlayFabRequestCommon
	{
		// Token: 0x04000896 RID: 2198
		public Dictionary<string, string> CustomTags;

		// Token: 0x04000897 RID: 2199
		public string ExperimentId;
	}
}
