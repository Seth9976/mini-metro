using System;
using PlayFab.SharedModels;

namespace PlayFab.DataModels
{
	// Token: 0x02000241 RID: 577
	[Serializable]
	public class DeleteFilesResponse : PlayFabResultCommon
	{
		// Token: 0x04000BA0 RID: 2976
		public EntityKey Entity;

		// Token: 0x04000BA1 RID: 2977
		public int ProfileVersion;
	}
}
