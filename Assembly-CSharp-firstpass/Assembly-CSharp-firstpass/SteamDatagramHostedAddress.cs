using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x020001B4 RID: 436
	[Serializable]
	[StructLayout(0, Pack = 8)]
	public struct SteamDatagramHostedAddress
	{
		// Token: 0x06000A1B RID: 2587 RVA: 0x0000EFF8 File Offset: 0x0000D1F8
		public void Clear()
		{
			this.m_cbSize = 0;
			this.m_data = new byte[128];
		}

		// Token: 0x04000B32 RID: 2866
		public int m_cbSize;

		// Token: 0x04000B33 RID: 2867
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 128)]
		public byte[] m_data;
	}
}
