using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000393 RID: 915
	[Serializable]
	public class PlayerProfileModel : PlayFabBaseModel
	{
		// Token: 0x040012CD RID: 4813
		public List<AdCampaignAttributionModel> AdCampaignAttributions;

		// Token: 0x040012CE RID: 4814
		public string AvatarUrl;

		// Token: 0x040012CF RID: 4815
		public DateTime? BannedUntil;

		// Token: 0x040012D0 RID: 4816
		public List<ContactEmailInfoModel> ContactEmailAddresses;

		// Token: 0x040012D1 RID: 4817
		public DateTime? Created;

		// Token: 0x040012D2 RID: 4818
		public string DisplayName;

		// Token: 0x040012D3 RID: 4819
		public List<string> ExperimentVariants;

		// Token: 0x040012D4 RID: 4820
		public DateTime? LastLogin;

		// Token: 0x040012D5 RID: 4821
		public List<LinkedPlatformAccountModel> LinkedAccounts;

		// Token: 0x040012D6 RID: 4822
		public List<LocationModel> Locations;

		// Token: 0x040012D7 RID: 4823
		public List<MembershipModel> Memberships;

		// Token: 0x040012D8 RID: 4824
		public LoginIdentityProvider? Origination;

		// Token: 0x040012D9 RID: 4825
		public string PlayerId;

		// Token: 0x040012DA RID: 4826
		public string PublisherId;

		// Token: 0x040012DB RID: 4827
		public List<PushNotificationRegistrationModel> PushNotificationRegistrations;

		// Token: 0x040012DC RID: 4828
		public List<StatisticModel> Statistics;

		// Token: 0x040012DD RID: 4829
		public List<TagModel> Tags;

		// Token: 0x040012DE RID: 4830
		public string TitleId;

		// Token: 0x040012DF RID: 4831
		public uint? TotalValueToDateInUSD;

		// Token: 0x040012E0 RID: 4832
		public List<ValueToDateModel> ValuesToDate;
	}
}
