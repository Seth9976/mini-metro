using System;
using PlayFab.SharedModels;

namespace PlayFab.DataModels
{
	// Token: 0x02000245 RID: 581
	[Serializable]
	public class GetFileMetadata : PlayFabBaseModel
	{
		// Token: 0x04000BAB RID: 2987
		public string Checksum;

		// Token: 0x04000BAC RID: 2988
		public string DownloadUrl;

		// Token: 0x04000BAD RID: 2989
		public string FileName;

		// Token: 0x04000BAE RID: 2990
		public DateTime LastModified;

		// Token: 0x04000BAF RID: 2991
		public int Size;
	}
}
