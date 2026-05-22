using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x0200003F RID: 63
	[CallbackIdentity(341)]
	[StructLayout(0, Pack = 8)]
	public struct DownloadClanActivityCountsResult_t
	{
		// Token: 0x04000047 RID: 71
		public const int k_iCallback = 341;

		// Token: 0x04000048 RID: 72
		[MarshalAs(UnmanagedType.I1)]
		public bool m_bSuccess;
	}
}
