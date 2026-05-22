using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x020000B0 RID: 176
	[CallbackIdentity(1311)]
	[StructLayout(0, Pack = 8)]
	public struct RemoteStorageDeletePublishedFileResult_t
	{
		// Token: 0x040001D5 RID: 469
		public const int k_iCallback = 1311;

		// Token: 0x040001D6 RID: 470
		public EResult m_eResult;

		// Token: 0x040001D7 RID: 471
		public PublishedFileId_t m_nPublishedFileId;
	}
}
