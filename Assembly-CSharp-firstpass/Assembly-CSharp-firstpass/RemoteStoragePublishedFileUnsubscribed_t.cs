using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x020000BB RID: 187
	[CallbackIdentity(1322)]
	[StructLayout(0, Pack = 8)]
	public struct RemoteStoragePublishedFileUnsubscribed_t
	{
		// Token: 0x0400021C RID: 540
		public const int k_iCallback = 1322;

		// Token: 0x0400021D RID: 541
		public PublishedFileId_t m_nPublishedFileId;

		// Token: 0x0400021E RID: 542
		public AppId_t m_nAppID;
	}
}
