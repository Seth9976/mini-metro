using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x02000047 RID: 71
	[CallbackIdentity(349)]
	[StructLayout(0, Pack = 8)]
	public struct OverlayBrowserProtocolNavigation_t
	{
		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000845 RID: 2117 RVA: 0x0000BF3B File Offset: 0x0000A13B
		// (set) Token: 0x06000846 RID: 2118 RVA: 0x0000BF48 File Offset: 0x0000A148
		public string rgchURI
		{
			get
			{
				return InteropHelp.ByteArrayToStringUTF8(this.rgchURI_);
			}
			set
			{
				InteropHelp.StringToByteArrayUTF8(value, this.rgchURI_, 1024);
			}
		}

		// Token: 0x04000061 RID: 97
		public const int k_iCallback = 349;

		// Token: 0x04000062 RID: 98
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 1024)]
		private byte[] rgchURI_;
	}
}
