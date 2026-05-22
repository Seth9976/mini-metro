using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x020000C8 RID: 200
	[CallbackIdentity(3401)]
	[StructLayout(0, Pack = 8)]
	public struct SteamUGCQueryCompleted_t
	{
		// Token: 0x17000014 RID: 20
		// (get) Token: 0x06000863 RID: 2147 RVA: 0x0000C117 File Offset: 0x0000A317
		// (set) Token: 0x06000864 RID: 2148 RVA: 0x0000C124 File Offset: 0x0000A324
		public string m_rgchNextCursor
		{
			get
			{
				return InteropHelp.ByteArrayToStringUTF8(this.m_rgchNextCursor_);
			}
			set
			{
				InteropHelp.StringToByteArrayUTF8(value, this.m_rgchNextCursor_, 256);
			}
		}

		// Token: 0x0400024B RID: 587
		public const int k_iCallback = 3401;

		// Token: 0x0400024C RID: 588
		public UGCQueryHandle_t m_handle;

		// Token: 0x0400024D RID: 589
		public EResult m_eResult;

		// Token: 0x0400024E RID: 590
		public uint m_unNumResultsReturned;

		// Token: 0x0400024F RID: 591
		public uint m_unTotalMatchingResults;

		// Token: 0x04000250 RID: 592
		[MarshalAs(UnmanagedType.I1)]
		public bool m_bCachedData;

		// Token: 0x04000251 RID: 593
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 256)]
		private byte[] m_rgchNextCursor_;
	}
}
