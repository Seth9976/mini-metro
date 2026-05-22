using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020003D1 RID: 977
	[Serializable]
	public class TreatmentAssignment : PlayFabBaseModel
	{
		// Token: 0x040013CA RID: 5066
		public List<Variable> Variables;

		// Token: 0x040013CB RID: 5067
		public List<string> Variants;
	}
}
