using System;
using PlayFab.SharedModels;

namespace PlayFab.GroupsModels
{
	// Token: 0x02000168 RID: 360
	[Serializable]
	public class GroupBlock : PlayFabBaseModel
	{
		// Token: 0x040007E7 RID: 2023
		public EntityWithLineage Entity;

		// Token: 0x040007E8 RID: 2024
		public EntityKey Group;
	}
}
