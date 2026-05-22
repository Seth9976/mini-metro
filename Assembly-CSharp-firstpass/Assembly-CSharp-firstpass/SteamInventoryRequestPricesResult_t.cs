using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x02000076 RID: 118
	[CallbackIdentity(4705)]
	[StructLayout(0, Pack = 8)]
	public struct SteamInventoryRequestPricesResult_t
	{
		// Token: 0x17000008 RID: 8
		// (get) Token: 0x0600084B RID: 2123 RVA: 0x0000BF9B File Offset: 0x0000A19B
		// (set) Token: 0x0600084C RID: 2124 RVA: 0x0000BFA8 File Offset: 0x0000A1A8
		public string m_rgchCurrency
		{
			get
			{
				return InteropHelp.ByteArrayToStringUTF8(this.m_rgchCurrency_);
			}
			set
			{
				InteropHelp.StringToByteArrayUTF8(value, this.m_rgchCurrency_, 4);
			}
		}

		// Token: 0x0400011D RID: 285
		public const int k_iCallback = 4705;

		// Token: 0x0400011E RID: 286
		public EResult m_result;

		// Token: 0x0400011F RID: 287
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		private byte[] m_rgchCurrency_;
	}
}
