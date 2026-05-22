using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x020000D8 RID: 216
	[CallbackIdentity(3417)]
	[StructLayout(0, Pack = 8)]
	public struct DeleteItemResult_t
	{
		// Token: 0x0400028C RID: 652
		public const int k_iCallback = 3417;

		// Token: 0x0400028D RID: 653
		public EResult m_eResult;

		// Token: 0x0400028E RID: 654
		public PublishedFileId_t m_nPublishedFileId;
	}
}
