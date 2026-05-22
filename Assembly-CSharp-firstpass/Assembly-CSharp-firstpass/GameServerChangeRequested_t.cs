using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x02000036 RID: 54
	[CallbackIdentity(332)]
	[StructLayout(0, Pack = 8)]
	public struct GameServerChangeRequested_t
	{
		// Token: 0x17000002 RID: 2
		// (get) Token: 0x0600083F RID: 2111 RVA: 0x0000BEE1 File Offset: 0x0000A0E1
		// (set) Token: 0x06000840 RID: 2112 RVA: 0x0000BEEE File Offset: 0x0000A0EE
		public string m_rgchServer
		{
			get
			{
				return InteropHelp.ByteArrayToStringUTF8(this.m_rgchServer_);
			}
			set
			{
				InteropHelp.StringToByteArrayUTF8(value, this.m_rgchServer_, 64);
			}
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000841 RID: 2113 RVA: 0x0000BEFE File Offset: 0x0000A0FE
		// (set) Token: 0x06000842 RID: 2114 RVA: 0x0000BF0B File Offset: 0x0000A10B
		public string m_rgchPassword
		{
			get
			{
				return InteropHelp.ByteArrayToStringUTF8(this.m_rgchPassword_);
			}
			set
			{
				InteropHelp.StringToByteArrayUTF8(value, this.m_rgchPassword_, 64);
			}
		}

		// Token: 0x04000026 RID: 38
		public const int k_iCallback = 332;

		// Token: 0x04000027 RID: 39
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 64)]
		private byte[] m_rgchServer_;

		// Token: 0x04000028 RID: 40
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 64)]
		private byte[] m_rgchPassword_;
	}
}
