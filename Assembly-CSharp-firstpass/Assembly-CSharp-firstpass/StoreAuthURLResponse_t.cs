using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x020000E4 RID: 228
	[CallbackIdentity(165)]
	[StructLayout(0, Pack = 8)]
	public struct StoreAuthURLResponse_t
	{
		// Token: 0x17000016 RID: 22
		// (get) Token: 0x06000867 RID: 2151 RVA: 0x0000C157 File Offset: 0x0000A357
		// (set) Token: 0x06000868 RID: 2152 RVA: 0x0000C164 File Offset: 0x0000A364
		public string m_szURL
		{
			get
			{
				return InteropHelp.ByteArrayToStringUTF8(this.m_szURL_);
			}
			set
			{
				InteropHelp.StringToByteArrayUTF8(value, this.m_szURL_, 512);
			}
		}

		// Token: 0x040002AD RID: 685
		public const int k_iCallback = 165;

		// Token: 0x040002AE RID: 686
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 512)]
		private byte[] m_szURL_;
	}
}
