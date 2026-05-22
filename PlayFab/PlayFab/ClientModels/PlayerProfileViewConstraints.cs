using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000394 RID: 916
	[Serializable]
	public class PlayerProfileViewConstraints : PlayFabBaseModel
	{
		// Token: 0x040012E1 RID: 4833
		public bool ShowAvatarUrl;

		// Token: 0x040012E2 RID: 4834
		public bool ShowBannedUntil;

		// Token: 0x040012E3 RID: 4835
		public bool ShowCampaignAttributions;

		// Token: 0x040012E4 RID: 4836
		public bool ShowContactEmailAddresses;

		// Token: 0x040012E5 RID: 4837
		public bool ShowCreated;

		// Token: 0x040012E6 RID: 4838
		public bool ShowDisplayName;

		// Token: 0x040012E7 RID: 4839
		public bool ShowExperimentVariants;

		// Token: 0x040012E8 RID: 4840
		public bool ShowLastLogin;

		// Token: 0x040012E9 RID: 4841
		public bool ShowLinkedAccounts;

		// Token: 0x040012EA RID: 4842
		public bool ShowLocations;

		// Token: 0x040012EB RID: 4843
		public bool ShowMemberships;

		// Token: 0x040012EC RID: 4844
		public bool ShowOrigination;

		// Token: 0x040012ED RID: 4845
		public bool ShowPushNotificationRegistrations;

		// Token: 0x040012EE RID: 4846
		public bool ShowStatistics;

		// Token: 0x040012EF RID: 4847
		public bool ShowTags;

		// Token: 0x040012F0 RID: 4848
		public bool ShowTotalValueToDateInUsd;

		// Token: 0x040012F1 RID: 4849
		public bool ShowValuesToDate;
	}
}
