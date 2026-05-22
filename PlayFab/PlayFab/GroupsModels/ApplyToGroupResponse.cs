using System;
using PlayFab.SharedModels;

namespace PlayFab.GroupsModels
{
	// Token: 0x02000158 RID: 344
	[Serializable]
	public class ApplyToGroupResponse : PlayFabResultCommon
	{
		// Token: 0x040007B2 RID: 1970
		public EntityWithLineage Entity;

		// Token: 0x040007B3 RID: 1971
		public DateTime Expires;

		// Token: 0x040007B4 RID: 1972
		public EntityKey Group;
	}
}
