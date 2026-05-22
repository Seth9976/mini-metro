using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x0200016B RID: 363
	[StructLayout(0, Pack = 8)]
	public struct SteamParamStringArray_t
	{
		// Token: 0x04000A5C RID: 2652
		public IntPtr m_ppStrings;

		// Token: 0x04000A5D RID: 2653
		public int m_nNumStrings;
	}
}
