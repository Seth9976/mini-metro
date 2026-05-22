using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x0200004D RID: 77
	[CallbackIdentity(206)]
	[StructLayout(0, Pack = 8)]
	public struct GSClientAchievementStatus_t
	{
		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000849 RID: 2121 RVA: 0x0000BF7B File Offset: 0x0000A17B
		// (set) Token: 0x0600084A RID: 2122 RVA: 0x0000BF88 File Offset: 0x0000A188
		public string m_pchAchievement
		{
			get
			{
				return InteropHelp.ByteArrayToStringUTF8(this.m_pchAchievement_);
			}
			set
			{
				InteropHelp.StringToByteArrayUTF8(value, this.m_pchAchievement_, 128);
			}
		}

		// Token: 0x04000070 RID: 112
		public const int k_iCallback = 206;

		// Token: 0x04000071 RID: 113
		public ulong m_SteamID;

		// Token: 0x04000072 RID: 114
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 128)]
		private byte[] m_pchAchievement_;

		// Token: 0x04000073 RID: 115
		[MarshalAs(UnmanagedType.I1)]
		public bool m_bUnlocked;
	}
}
