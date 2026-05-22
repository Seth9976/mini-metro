using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000417 RID: 1047
	[Serializable]
	public class UserTitleInfo : PlayFabBaseModel
	{
		// Token: 0x04001463 RID: 5219
		public string AvatarUrl;

		// Token: 0x04001464 RID: 5220
		public DateTime Created;

		// Token: 0x04001465 RID: 5221
		public string DisplayName;

		// Token: 0x04001466 RID: 5222
		public DateTime? FirstLogin;

		// Token: 0x04001467 RID: 5223
		public bool? isBanned;

		// Token: 0x04001468 RID: 5224
		public DateTime? LastLogin;

		// Token: 0x04001469 RID: 5225
		public UserOrigination? Origination;

		// Token: 0x0400146A RID: 5226
		public EntityKey TitlePlayerAccount;
	}
}
