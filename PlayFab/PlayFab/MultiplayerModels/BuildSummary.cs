using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x02000076 RID: 118
	[Serializable]
	public class BuildSummary : PlayFabBaseModel
	{
		// Token: 0x0400045B RID: 1115
		public string BuildId;

		// Token: 0x0400045C RID: 1116
		public string BuildName;

		// Token: 0x0400045D RID: 1117
		public DateTime? CreationTime;

		// Token: 0x0400045E RID: 1118
		public Dictionary<string, string> Metadata;

		// Token: 0x0400045F RID: 1119
		public List<BuildRegion> RegionConfigurations;
	}
}
