using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x020000F9 RID: 249
	[CallbackIdentity(4611)]
	[StructLayout(0, Pack = 8)]
	public struct GetVideoURLResult_t
	{
		// Token: 0x17000019 RID: 25
		// (get) Token: 0x0600086D RID: 2157 RVA: 0x0000C1B7 File Offset: 0x0000A3B7
		// (set) Token: 0x0600086E RID: 2158 RVA: 0x0000C1C4 File Offset: 0x0000A3C4
		public string m_rgchURL
		{
			get
			{
				return InteropHelp.ByteArrayToStringUTF8(this.m_rgchURL_);
			}
			set
			{
				InteropHelp.StringToByteArrayUTF8(value, this.m_rgchURL_, 256);
			}
		}

		// Token: 0x040002F9 RID: 761
		public const int k_iCallback = 4611;

		// Token: 0x040002FA RID: 762
		public EResult m_eResult;

		// Token: 0x040002FB RID: 763
		public AppId_t m_unVideoAppID;

		// Token: 0x040002FC RID: 764
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 256)]
		private byte[] m_rgchURL_;
	}
}
