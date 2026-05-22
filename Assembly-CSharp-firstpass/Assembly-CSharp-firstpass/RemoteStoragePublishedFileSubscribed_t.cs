using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x020000BA RID: 186
	[CallbackIdentity(1321)]
	[StructLayout(0, Pack = 8)]
	public struct RemoteStoragePublishedFileSubscribed_t
	{
		// Token: 0x04000219 RID: 537
		public const int k_iCallback = 1321;

		// Token: 0x0400021A RID: 538
		public PublishedFileId_t m_nPublishedFileId;

		// Token: 0x0400021B RID: 539
		public AppId_t m_nAppID;
	}
}
