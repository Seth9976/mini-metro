using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x020000CA RID: 202
	[CallbackIdentity(3403)]
	[StructLayout(0, Pack = 8)]
	public struct CreateItemResult_t
	{
		// Token: 0x04000255 RID: 597
		public const int k_iCallback = 3403;

		// Token: 0x04000256 RID: 598
		public EResult m_eResult;

		// Token: 0x04000257 RID: 599
		public PublishedFileId_t m_nPublishedFileId;

		// Token: 0x04000258 RID: 600
		[MarshalAs(UnmanagedType.I1)]
		public bool m_bUserNeedsToAcceptWorkshopLegalAgreement;
	}
}
