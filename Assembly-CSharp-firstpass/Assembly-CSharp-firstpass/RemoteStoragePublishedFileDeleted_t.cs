using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x020000BC RID: 188
	[CallbackIdentity(1323)]
	[StructLayout(0, Pack = 8)]
	public struct RemoteStoragePublishedFileDeleted_t
	{
		// Token: 0x0400021F RID: 543
		public const int k_iCallback = 1323;

		// Token: 0x04000220 RID: 544
		public PublishedFileId_t m_nPublishedFileId;

		// Token: 0x04000221 RID: 545
		public AppId_t m_nAppID;
	}
}
