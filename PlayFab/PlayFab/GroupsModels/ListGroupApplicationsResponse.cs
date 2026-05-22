using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.GroupsModels
{
	// Token: 0x02000171 RID: 369
	[Serializable]
	public class ListGroupApplicationsResponse : PlayFabResultCommon
	{
		// Token: 0x04000805 RID: 2053
		public List<GroupApplication> Applications;
	}
}
