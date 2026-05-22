using System;
using PlayFab.SharedModels;

namespace PlayFab.ProfilesModels
{
	// Token: 0x02000055 RID: 85
	[Serializable]
	public class EntityProfileFileMetadata : PlayFabBaseModel
	{
		// Token: 0x04000397 RID: 919
		public string Checksum;

		// Token: 0x04000398 RID: 920
		public string FileName;

		// Token: 0x04000399 RID: 921
		public DateTime LastModified;

		// Token: 0x0400039A RID: 922
		public int Size;
	}
}
