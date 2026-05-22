using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.DataModels
{
	// Token: 0x0200024C RID: 588
	[Serializable]
	public class InitiateFileUploadsResponse : PlayFabResultCommon
	{
		// Token: 0x04000BC1 RID: 3009
		public EntityKey Entity;

		// Token: 0x04000BC2 RID: 3010
		public int ProfileVersion;

		// Token: 0x04000BC3 RID: 3011
		public List<InitiateFileUploadMetadata> UploadDetails;
	}
}
