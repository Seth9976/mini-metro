using System;
using PlayFab.SharedModels;

namespace PlayFab.AuthenticationModels
{
	// Token: 0x02000433 RID: 1075
	[Serializable]
	public class EntityLineage : PlayFabBaseModel
	{
		// Token: 0x04001777 RID: 6007
		public string CharacterId;

		// Token: 0x04001778 RID: 6008
		public string GroupId;

		// Token: 0x04001779 RID: 6009
		public string MasterPlayerAccountId;

		// Token: 0x0400177A RID: 6010
		public string NamespaceId;

		// Token: 0x0400177B RID: 6011
		public string TitleId;

		// Token: 0x0400177C RID: 6012
		public string TitlePlayerAccountId;
	}
}
