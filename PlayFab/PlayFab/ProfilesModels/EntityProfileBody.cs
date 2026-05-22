using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ProfilesModels
{
	// Token: 0x02000054 RID: 84
	[Serializable]
	public class EntityProfileBody : PlayFabBaseModel
	{
		// Token: 0x04000389 RID: 905
		public string AvatarUrl;

		// Token: 0x0400038A RID: 906
		public DateTime Created;

		// Token: 0x0400038B RID: 907
		public string DisplayName;

		// Token: 0x0400038C RID: 908
		public EntityKey Entity;

		// Token: 0x0400038D RID: 909
		public string EntityChain;

		// Token: 0x0400038E RID: 910
		public List<string> ExperimentVariants;

		// Token: 0x0400038F RID: 911
		public Dictionary<string, EntityProfileFileMetadata> Files;

		// Token: 0x04000390 RID: 912
		public string Language;

		// Token: 0x04000391 RID: 913
		public string LeaderboardMetadata;

		// Token: 0x04000392 RID: 914
		public EntityLineage Lineage;

		// Token: 0x04000393 RID: 915
		public Dictionary<string, EntityDataObject> Objects;

		// Token: 0x04000394 RID: 916
		public List<EntityPermissionStatement> Permissions;

		// Token: 0x04000395 RID: 917
		public Dictionary<string, EntityStatisticValue> Statistics;

		// Token: 0x04000396 RID: 918
		public int VersionNumber;
	}
}
