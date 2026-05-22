using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.CloudScriptModels
{
	// Token: 0x0200026E RID: 622
	[Serializable]
	public class PlayerProfileModel : PlayFabBaseModel
	{
		// Token: 0x04000D44 RID: 3396
		public List<AdCampaignAttributionModel> AdCampaignAttributions;

		// Token: 0x04000D45 RID: 3397
		public string AvatarUrl;

		// Token: 0x04000D46 RID: 3398
		public DateTime? BannedUntil;

		// Token: 0x04000D47 RID: 3399
		public List<ContactEmailInfoModel> ContactEmailAddresses;

		// Token: 0x04000D48 RID: 3400
		public DateTime? Created;

		// Token: 0x04000D49 RID: 3401
		public string DisplayName;

		// Token: 0x04000D4A RID: 3402
		public List<string> ExperimentVariants;

		// Token: 0x04000D4B RID: 3403
		public DateTime? LastLogin;

		// Token: 0x04000D4C RID: 3404
		public List<LinkedPlatformAccountModel> LinkedAccounts;

		// Token: 0x04000D4D RID: 3405
		public List<LocationModel> Locations;

		// Token: 0x04000D4E RID: 3406
		public List<MembershipModel> Memberships;

		// Token: 0x04000D4F RID: 3407
		public LoginIdentityProvider? Origination;

		// Token: 0x04000D50 RID: 3408
		public string PlayerId;

		// Token: 0x04000D51 RID: 3409
		public string PublisherId;

		// Token: 0x04000D52 RID: 3410
		public List<PushNotificationRegistrationModel> PushNotificationRegistrations;

		// Token: 0x04000D53 RID: 3411
		public List<StatisticModel> Statistics;

		// Token: 0x04000D54 RID: 3412
		public List<TagModel> Tags;

		// Token: 0x04000D55 RID: 3413
		public string TitleId;

		// Token: 0x04000D56 RID: 3414
		public uint? TotalValueToDateInUSD;

		// Token: 0x04000D57 RID: 3415
		public List<ValueToDateModel> ValuesToDate;
	}
}
