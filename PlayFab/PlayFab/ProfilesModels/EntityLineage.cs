using System;
using PlayFab.SharedModels;

namespace PlayFab.ProfilesModels
{
	// Token: 0x02000052 RID: 82
	[Serializable]
	public class EntityLineage : PlayFabBaseModel
	{
		// Token: 0x0400037D RID: 893
		public string CharacterId;

		// Token: 0x0400037E RID: 894
		public string GroupId;

		// Token: 0x0400037F RID: 895
		public string MasterPlayerAccountId;

		// Token: 0x04000380 RID: 896
		public string NamespaceId;

		// Token: 0x04000381 RID: 897
		public string TitleId;

		// Token: 0x04000382 RID: 898
		public string TitlePlayerAccountId;
	}
}
