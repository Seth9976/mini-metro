using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ExperimentationModels
{
	// Token: 0x0200019B RID: 411
	[Serializable]
	public class GetTreatmentAssignmentRequest : PlayFabRequestCommon
	{
		// Token: 0x0400087A RID: 2170
		public Dictionary<string, string> CustomTags;

		// Token: 0x0400087B RID: 2171
		public EntityKey Entity;
	}
}
