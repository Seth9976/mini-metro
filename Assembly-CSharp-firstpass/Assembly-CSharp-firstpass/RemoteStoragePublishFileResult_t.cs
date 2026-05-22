using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x020000AF RID: 175
	[CallbackIdentity(1309)]
	[StructLayout(0, Pack = 8)]
	public struct RemoteStoragePublishFileResult_t
	{
		// Token: 0x040001D1 RID: 465
		public const int k_iCallback = 1309;

		// Token: 0x040001D2 RID: 466
		public EResult m_eResult;

		// Token: 0x040001D3 RID: 467
		public PublishedFileId_t m_nPublishedFileId;

		// Token: 0x040001D4 RID: 468
		[MarshalAs(UnmanagedType.I1)]
		public bool m_bUserNeedsToAcceptWorkshopLegalAgreement;
	}
}
