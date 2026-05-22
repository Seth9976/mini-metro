using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ExperimentationModels
{
	// Token: 0x020001A1 RID: 417
	[Serializable]
	public class StopExperimentRequest : PlayFabRequestCommon
	{
		// Token: 0x04000898 RID: 2200
		public Dictionary<string, string> CustomTags;

		// Token: 0x04000899 RID: 2201
		public string ExperimentId;
	}
}
