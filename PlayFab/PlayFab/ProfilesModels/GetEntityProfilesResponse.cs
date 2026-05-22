using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ProfilesModels
{
	// Token: 0x0200005B RID: 91
	[Serializable]
	public class GetEntityProfilesResponse : PlayFabResultCommon
	{
		// Token: 0x040003AA RID: 938
		public List<EntityProfileBody> Profiles;
	}
}
