using System;
using PlayFab.SharedModels;

namespace PlayFab.DataModels
{
	// Token: 0x0200024A RID: 586
	[Serializable]
	public class InitiateFileUploadMetadata : PlayFabBaseModel
	{
		// Token: 0x04000BBB RID: 3003
		public string FileName;

		// Token: 0x04000BBC RID: 3004
		public string UploadUrl;
	}
}
