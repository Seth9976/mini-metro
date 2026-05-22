using System;
using PlayFab.SharedModels;

namespace PlayFab.EconomyModels
{
	// Token: 0x02000200 RID: 512
	[Serializable]
	public class ModerationState : PlayFabBaseModel
	{
		// Token: 0x04000AC6 RID: 2758
		public DateTime? LastModifiedDate;

		// Token: 0x04000AC7 RID: 2759
		public string Reason;

		// Token: 0x04000AC8 RID: 2760
		public ModerationStatus? Status;
	}
}
