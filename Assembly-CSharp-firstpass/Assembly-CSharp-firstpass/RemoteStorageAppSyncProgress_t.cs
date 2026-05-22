using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x020000AC RID: 172
	[CallbackIdentity(1303)]
	[StructLayout(0, Pack = 8)]
	public struct RemoteStorageAppSyncProgress_t
	{
		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000853 RID: 2131 RVA: 0x0000C017 File Offset: 0x0000A217
		// (set) Token: 0x06000854 RID: 2132 RVA: 0x0000C024 File Offset: 0x0000A224
		public string m_rgchCurrentFile
		{
			get
			{
				return InteropHelp.ByteArrayToStringUTF8(this.m_rgchCurrentFile_);
			}
			set
			{
				InteropHelp.StringToByteArrayUTF8(value, this.m_rgchCurrentFile_, 260);
			}
		}

		// Token: 0x040001C4 RID: 452
		public const int k_iCallback = 1303;

		// Token: 0x040001C5 RID: 453
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 260)]
		private byte[] m_rgchCurrentFile_;

		// Token: 0x040001C6 RID: 454
		public AppId_t m_nAppID;

		// Token: 0x040001C7 RID: 455
		public uint m_uBytesTransferredThisChunk;

		// Token: 0x040001C8 RID: 456
		public double m_dAppPercentComplete;

		// Token: 0x040001C9 RID: 457
		[MarshalAs(UnmanagedType.I1)]
		public bool m_bUploading;
	}
}
