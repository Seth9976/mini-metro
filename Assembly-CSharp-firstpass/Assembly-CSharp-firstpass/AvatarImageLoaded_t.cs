using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x02000038 RID: 56
	[CallbackIdentity(334)]
	[StructLayout(0, Pack = 4)]
	public struct AvatarImageLoaded_t
	{
		// Token: 0x0400002C RID: 44
		public const int k_iCallback = 334;

		// Token: 0x0400002D RID: 45
		public CSteamID m_steamID;

		// Token: 0x0400002E RID: 46
		public int m_iImage;

		// Token: 0x0400002F RID: 47
		public int m_iWide;

		// Token: 0x04000030 RID: 48
		public int m_iTall;
	}
}
