using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x020000B5 RID: 181
	[CallbackIdentity(1316)]
	[StructLayout(0, Pack = 8)]
	public struct RemoteStorageUpdatePublishedFileResult_t
	{
		// Token: 0x040001E9 RID: 489
		public const int k_iCallback = 1316;

		// Token: 0x040001EA RID: 490
		public EResult m_eResult;

		// Token: 0x040001EB RID: 491
		public PublishedFileId_t m_nPublishedFileId;

		// Token: 0x040001EC RID: 492
		[MarshalAs(UnmanagedType.I1)]
		public bool m_bUserNeedsToAcceptWorkshopLegalAgreement;
	}
}
