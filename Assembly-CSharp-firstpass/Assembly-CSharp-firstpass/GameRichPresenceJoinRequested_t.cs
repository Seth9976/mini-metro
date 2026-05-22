using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x0200003B RID: 59
	[CallbackIdentity(337)]
	[StructLayout(0, Pack = 8)]
	public struct GameRichPresenceJoinRequested_t
	{
		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000843 RID: 2115 RVA: 0x0000BF1B File Offset: 0x0000A11B
		// (set) Token: 0x06000844 RID: 2116 RVA: 0x0000BF28 File Offset: 0x0000A128
		public string m_rgchConnect
		{
			get
			{
				return InteropHelp.ByteArrayToStringUTF8(this.m_rgchConnect_);
			}
			set
			{
				InteropHelp.StringToByteArrayUTF8(value, this.m_rgchConnect_, 256);
			}
		}

		// Token: 0x04000038 RID: 56
		public const int k_iCallback = 337;

		// Token: 0x04000039 RID: 57
		public CSteamID m_steamIDFriend;

		// Token: 0x0400003A RID: 58
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 256)]
		private byte[] m_rgchConnect_;
	}
}
