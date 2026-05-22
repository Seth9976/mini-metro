using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x0200004B RID: 75
	[CallbackIdentity(202)]
	[StructLayout(0, Pack = 4)]
	public struct GSClientDeny_t
	{
		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000847 RID: 2119 RVA: 0x0000BF5B File Offset: 0x0000A15B
		// (set) Token: 0x06000848 RID: 2120 RVA: 0x0000BF68 File Offset: 0x0000A168
		public string m_rgchOptionalText
		{
			get
			{
				return InteropHelp.ByteArrayToStringUTF8(this.m_rgchOptionalText_);
			}
			set
			{
				InteropHelp.StringToByteArrayUTF8(value, this.m_rgchOptionalText_, 128);
			}
		}

		// Token: 0x04000069 RID: 105
		public const int k_iCallback = 202;

		// Token: 0x0400006A RID: 106
		public CSteamID m_SteamID;

		// Token: 0x0400006B RID: 107
		public EDenyReason m_eDenyReason;

		// Token: 0x0400006C RID: 108
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 128)]
		private byte[] m_rgchOptionalText_;
	}
}
