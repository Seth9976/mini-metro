using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x020000D0 RID: 208
	[CallbackIdentity(3409)]
	[StructLayout(0, Pack = 8)]
	public struct GetUserItemVoteResult_t
	{
		// Token: 0x0400026C RID: 620
		public const int k_iCallback = 3409;

		// Token: 0x0400026D RID: 621
		public PublishedFileId_t m_nPublishedFileId;

		// Token: 0x0400026E RID: 622
		public EResult m_eResult;

		// Token: 0x0400026F RID: 623
		[MarshalAs(UnmanagedType.I1)]
		public bool m_bVotedUp;

		// Token: 0x04000270 RID: 624
		[MarshalAs(UnmanagedType.I1)]
		public bool m_bVotedDown;

		// Token: 0x04000271 RID: 625
		[MarshalAs(UnmanagedType.I1)]
		public bool m_bVoteSkipped;
	}
}
