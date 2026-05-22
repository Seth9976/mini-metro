using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ProfilesModels
{
	// Token: 0x02000057 RID: 87
	[Serializable]
	public class EntityStatisticValue : PlayFabBaseModel
	{
		// Token: 0x0400039E RID: 926
		public Dictionary<string, EntityStatisticChildValue> ChildStatistics;

		// Token: 0x0400039F RID: 927
		public string Metadata;

		// Token: 0x040003A0 RID: 928
		public string Name;

		// Token: 0x040003A1 RID: 929
		public int? Value;

		// Token: 0x040003A2 RID: 930
		public int Version;
	}
}
