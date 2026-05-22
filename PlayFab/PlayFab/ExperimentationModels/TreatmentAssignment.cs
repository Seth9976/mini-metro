using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ExperimentationModels
{
	// Token: 0x020001A2 RID: 418
	[Serializable]
	public class TreatmentAssignment : PlayFabBaseModel
	{
		// Token: 0x0400089A RID: 2202
		public List<Variable> Variables;

		// Token: 0x0400089B RID: 2203
		public List<string> Variants;
	}
}
