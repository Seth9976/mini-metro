using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x020000B2 RID: 178
	[CallbackIdentity(1313)]
	[StructLayout(0, Pack = 8)]
	public struct RemoteStorageSubscribePublishedFileResult_t
	{
		// Token: 0x040001DD RID: 477
		public const int k_iCallback = 1313;

		// Token: 0x040001DE RID: 478
		public EResult m_eResult;

		// Token: 0x040001DF RID: 479
		public PublishedFileId_t m_nPublishedFileId;
	}
}
