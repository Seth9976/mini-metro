using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x020000B4 RID: 180
	[CallbackIdentity(1315)]
	[StructLayout(0, Pack = 8)]
	public struct RemoteStorageUnsubscribePublishedFileResult_t
	{
		// Token: 0x040001E6 RID: 486
		public const int k_iCallback = 1315;

		// Token: 0x040001E7 RID: 487
		public EResult m_eResult;

		// Token: 0x040001E8 RID: 488
		public PublishedFileId_t m_nPublishedFileId;
	}
}
