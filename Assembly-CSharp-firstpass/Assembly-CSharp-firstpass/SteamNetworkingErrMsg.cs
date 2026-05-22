using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x020001D1 RID: 465
	[Serializable]
	public struct SteamNetworkingErrMsg
	{
		// Token: 0x04000B6F RID: 2927
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 1024)]
		public byte[] m_SteamNetworkingErrMsg;
	}
}
