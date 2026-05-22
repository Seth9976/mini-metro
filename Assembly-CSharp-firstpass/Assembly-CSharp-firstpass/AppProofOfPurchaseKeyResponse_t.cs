using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x02000031 RID: 49
	[CallbackIdentity(1021)]
	[StructLayout(0, Pack = 8)]
	public struct AppProofOfPurchaseKeyResponse_t
	{
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x0600083D RID: 2109 RVA: 0x0000BEC1 File Offset: 0x0000A0C1
		// (set) Token: 0x0600083E RID: 2110 RVA: 0x0000BECE File Offset: 0x0000A0CE
		public string m_rgchKey
		{
			get
			{
				return InteropHelp.ByteArrayToStringUTF8(this.m_rgchKey_);
			}
			set
			{
				InteropHelp.StringToByteArrayUTF8(value, this.m_rgchKey_, 240);
			}
		}

		// Token: 0x04000012 RID: 18
		public const int k_iCallback = 1021;

		// Token: 0x04000013 RID: 19
		public EResult m_eResult;

		// Token: 0x04000014 RID: 20
		public uint m_nAppID;

		// Token: 0x04000015 RID: 21
		public uint m_cchKeyLength;

		// Token: 0x04000016 RID: 22
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 240)]
		private byte[] m_rgchKey_;
	}
}
