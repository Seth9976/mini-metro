using System;

namespace Steamworks
{
	// Token: 0x020001C9 RID: 457
	[Serializable]
	public struct ISteamNetworkingConnectionCustomSignaling
	{
		// Token: 0x06000AC5 RID: 2757 RVA: 0x0000F86C File Offset: 0x0000DA6C
		public bool SendSignal(HSteamNetConnection hConn, ref SteamNetConnectionInfo_t info, IntPtr pMsg, int cbMsg)
		{
			return NativeMethods.SteamAPI_ISteamNetworkingConnectionCustomSignaling_SendSignal(ref this, hConn, ref info, pMsg, cbMsg);
		}

		// Token: 0x06000AC6 RID: 2758 RVA: 0x0000F879 File Offset: 0x0000DA79
		public void Release()
		{
			NativeMethods.SteamAPI_ISteamNetworkingConnectionCustomSignaling_Release(ref this);
		}
	}
}
