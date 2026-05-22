using System;
using PlayFab.SharedModels;

namespace PlayFab.GroupsModels
{
	// Token: 0x02000167 RID: 359
	[Serializable]
	public class GroupApplication : PlayFabBaseModel
	{
		// Token: 0x040007E4 RID: 2020
		public EntityWithLineage Entity;

		// Token: 0x040007E5 RID: 2021
		public DateTime Expires;

		// Token: 0x040007E6 RID: 2022
		public EntityKey Group;
	}
}
