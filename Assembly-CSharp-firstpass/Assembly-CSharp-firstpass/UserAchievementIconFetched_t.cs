using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x020000EF RID: 239
	[CallbackIdentity(1109)]
	[StructLayout(0, Pack = 8)]
	public struct UserAchievementIconFetched_t
	{
		// Token: 0x17000018 RID: 24
		// (get) Token: 0x0600086B RID: 2155 RVA: 0x0000C197 File Offset: 0x0000A397
		// (set) Token: 0x0600086C RID: 2156 RVA: 0x0000C1A4 File Offset: 0x0000A3A4
		public string m_rgchAchievementName
		{
			get
			{
				return InteropHelp.ByteArrayToStringUTF8(this.m_rgchAchievementName_);
			}
			set
			{
				InteropHelp.StringToByteArrayUTF8(value, this.m_rgchAchievementName_, 128);
			}
		}

		// Token: 0x040002DE RID: 734
		public const int k_iCallback = 1109;

		// Token: 0x040002DF RID: 735
		public CGameID m_nGameID;

		// Token: 0x040002E0 RID: 736
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 128)]
		private byte[] m_rgchAchievementName_;

		// Token: 0x040002E1 RID: 737
		[MarshalAs(UnmanagedType.I1)]
		public bool m_bAchieved;

		// Token: 0x040002E2 RID: 738
		public int m_nIconHandle;
	}
}
