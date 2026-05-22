using System;
using PlayFab.SharedModels;

namespace PlayFab.EconomyModels
{
	// Token: 0x0200020B RID: 523
	[Serializable]
	public class Rating : PlayFabBaseModel
	{
		// Token: 0x04000AEC RID: 2796
		public float? Average;

		// Token: 0x04000AED RID: 2797
		public int? Count1Star;

		// Token: 0x04000AEE RID: 2798
		public int? Count2Star;

		// Token: 0x04000AEF RID: 2799
		public int? Count3Star;

		// Token: 0x04000AF0 RID: 2800
		public int? Count4Star;

		// Token: 0x04000AF1 RID: 2801
		public int? Count5Star;

		// Token: 0x04000AF2 RID: 2802
		public int? TotalCount;
	}
}
