using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x020000D3 RID: 211
	[CallbackIdentity(3412)]
	[StructLayout(0, Pack = 8)]
	public struct AddUGCDependencyResult_t
	{
		// Token: 0x04000276 RID: 630
		public const int k_iCallback = 3412;

		// Token: 0x04000277 RID: 631
		public EResult m_eResult;

		// Token: 0x04000278 RID: 632
		public PublishedFileId_t m_nPublishedFileId;

		// Token: 0x04000279 RID: 633
		public PublishedFileId_t m_nChildPublishedFileId;
	}
}
