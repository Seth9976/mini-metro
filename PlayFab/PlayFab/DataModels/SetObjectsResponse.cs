using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.DataModels
{
	// Token: 0x02000252 RID: 594
	[Serializable]
	public class SetObjectsResponse : PlayFabResultCommon
	{
		// Token: 0x04000BD7 RID: 3031
		public int ProfileVersion;

		// Token: 0x04000BD8 RID: 3032
		public List<SetObjectInfo> SetResults;
	}
}
