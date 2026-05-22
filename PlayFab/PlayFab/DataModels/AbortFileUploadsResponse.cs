using System;
using PlayFab.SharedModels;

namespace PlayFab.DataModels
{
	// Token: 0x0200023F RID: 575
	[Serializable]
	public class AbortFileUploadsResponse : PlayFabResultCommon
	{
		// Token: 0x04000B9A RID: 2970
		public EntityKey Entity;

		// Token: 0x04000B9B RID: 2971
		public int ProfileVersion;
	}
}
