using System;

namespace Steamworks
{
	// Token: 0x020001CA RID: 458
	[Serializable]
	public struct ISteamNetworkingCustomSignalingRecvContext
	{
		// Token: 0x06000AC7 RID: 2759 RVA: 0x0000F881 File Offset: 0x0000DA81
		public IntPtr OnConnectRequest(HSteamNetConnection hConn, ref SteamNetworkingIdentity identityPeer)
		{
			return NativeMethods.SteamAPI_ISteamNetworkingCustomSignalingRecvContext_OnConnectRequest(ref this, hConn, ref identityPeer);
		}

		// Token: 0x06000AC8 RID: 2760 RVA: 0x0000F88B File Offset: 0x0000DA8B
		public void SendRejectionSignal(ref SteamNetworkingIdentity identityPeer, IntPtr pMsg, int cbMsg)
		{
			NativeMethods.SteamAPI_ISteamNetworkingCustomSignalingRecvContext_SendRejectionSignal(ref this, ref identityPeer, pMsg, cbMsg);
		}
	}
}
