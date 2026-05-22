using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x020000E3 RID: 227
	[CallbackIdentity(164)]
	[StructLayout(0, Pack = 8)]
	public struct GameWebCallback_t
	{
		// Token: 0x17000015 RID: 21
		// (get) Token: 0x06000865 RID: 2149 RVA: 0x0000C137 File Offset: 0x0000A337
		// (set) Token: 0x06000866 RID: 2150 RVA: 0x0000C144 File Offset: 0x0000A344
		public string m_szURL
		{
			get
			{
				return InteropHelp.ByteArrayToStringUTF8(this.m_szURL_);
			}
			set
			{
				InteropHelp.StringToByteArrayUTF8(value, this.m_szURL_, 256);
			}
		}

		// Token: 0x040002AB RID: 683
		public const int k_iCallback = 164;

		// Token: 0x040002AC RID: 684
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 256)]
		private byte[] m_szURL_;
	}
}
