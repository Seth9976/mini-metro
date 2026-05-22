using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x020000CF RID: 207
	[CallbackIdentity(3408)]
	[StructLayout(0, Pack = 8)]
	public struct SetUserItemVoteResult_t
	{
		// Token: 0x04000268 RID: 616
		public const int k_iCallback = 3408;

		// Token: 0x04000269 RID: 617
		public PublishedFileId_t m_nPublishedFileId;

		// Token: 0x0400026A RID: 618
		public EResult m_eResult;

		// Token: 0x0400026B RID: 619
		[MarshalAs(UnmanagedType.I1)]
		public bool m_bVoteUp;
	}
}
