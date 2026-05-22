using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ExperimentationModels
{
	// Token: 0x020001A6 RID: 422
	[Serializable]
	public class Variant : PlayFabBaseModel
	{
		// Token: 0x040008AE RID: 2222
		public string Description;

		// Token: 0x040008AF RID: 2223
		public string Id;

		// Token: 0x040008B0 RID: 2224
		public bool IsControl;

		// Token: 0x040008B1 RID: 2225
		public string Name;

		// Token: 0x040008B2 RID: 2226
		public string TitleDataOverrideLabel;

		// Token: 0x040008B3 RID: 2227
		public uint TrafficPercentage;

		// Token: 0x040008B4 RID: 2228
		public List<Variable> Variables;
	}
}
