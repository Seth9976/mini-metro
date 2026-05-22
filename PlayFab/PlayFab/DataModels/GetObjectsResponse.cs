using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.DataModels
{
	// Token: 0x02000249 RID: 585
	[Serializable]
	public class GetObjectsResponse : PlayFabResultCommon
	{
		// Token: 0x04000BB8 RID: 3000
		public EntityKey Entity;

		// Token: 0x04000BB9 RID: 3001
		public Dictionary<string, ObjectResult> Objects;

		// Token: 0x04000BBA RID: 3002
		public int ProfileVersion;
	}
}
