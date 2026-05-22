using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.GroupsModels
{
	// Token: 0x02000164 RID: 356
	[Serializable]
	public class EntityWithLineage : PlayFabBaseModel
	{
		// Token: 0x040007D8 RID: 2008
		public EntityKey Key;

		// Token: 0x040007D9 RID: 2009
		public Dictionary<string, EntityKey> Lineage;
	}
}
