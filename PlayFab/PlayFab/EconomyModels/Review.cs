using System;
using PlayFab.SharedModels;

namespace PlayFab.EconomyModels
{
	// Token: 0x0200021E RID: 542
	[Serializable]
	public class Review : PlayFabBaseModel
	{
		// Token: 0x04000B32 RID: 2866
		public int HelpfulNegative;

		// Token: 0x04000B33 RID: 2867
		public int HelpfulPositive;

		// Token: 0x04000B34 RID: 2868
		public bool IsInstalled;

		// Token: 0x04000B35 RID: 2869
		public string ItemId;

		// Token: 0x04000B36 RID: 2870
		public string ItemVersion;

		// Token: 0x04000B37 RID: 2871
		public string Locale;

		// Token: 0x04000B38 RID: 2872
		public int Rating;

		// Token: 0x04000B39 RID: 2873
		public EntityKey ReviewerEntity;

		// Token: 0x04000B3A RID: 2874
		public string ReviewerId;

		// Token: 0x04000B3B RID: 2875
		public string ReviewId;

		// Token: 0x04000B3C RID: 2876
		public string ReviewText;

		// Token: 0x04000B3D RID: 2877
		public DateTime Submitted;

		// Token: 0x04000B3E RID: 2878
		public string Title;
	}
}
