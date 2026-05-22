using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x020000F4 RID: 244
	[CallbackIdentity(702)]
	[StructLayout(0, Pack = 8)]
	public struct LowBatteryPower_t
	{
		// Token: 0x040002ED RID: 749
		public const int k_iCallback = 702;

		// Token: 0x040002EE RID: 750
		public byte m_nMinutesBatteryLeft;
	}
}
