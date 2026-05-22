using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x020000AE RID: 174
	[CallbackIdentity(1307)]
	[StructLayout(0, Pack = 8)]
	public struct RemoteStorageFileShareResult_t
	{
		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000855 RID: 2133 RVA: 0x0000C037 File Offset: 0x0000A237
		// (set) Token: 0x06000856 RID: 2134 RVA: 0x0000C044 File Offset: 0x0000A244
		public string m_rgchFilename
		{
			get
			{
				return InteropHelp.ByteArrayToStringUTF8(this.m_rgchFilename_);
			}
			set
			{
				InteropHelp.StringToByteArrayUTF8(value, this.m_rgchFilename_, 260);
			}
		}

		// Token: 0x040001CD RID: 461
		public const int k_iCallback = 1307;

		// Token: 0x040001CE RID: 462
		public EResult m_eResult;

		// Token: 0x040001CF RID: 463
		public UGCHandle_t m_hFile;

		// Token: 0x040001D0 RID: 464
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 260)]
		private byte[] m_rgchFilename_;
	}
}
