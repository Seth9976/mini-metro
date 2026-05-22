using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x020000CB RID: 203
	[CallbackIdentity(3404)]
	[StructLayout(0, Pack = 8)]
	public struct SubmitItemUpdateResult_t
	{
		// Token: 0x04000259 RID: 601
		public const int k_iCallback = 3404;

		// Token: 0x0400025A RID: 602
		public EResult m_eResult;

		// Token: 0x0400025B RID: 603
		[MarshalAs(UnmanagedType.I1)]
		public bool m_bUserNeedsToAcceptWorkshopLegalAgreement;

		// Token: 0x0400025C RID: 604
		public PublishedFileId_t m_nPublishedFileId;
	}
}
