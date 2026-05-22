using System;

namespace Steamworks
{
	// Token: 0x020001D4 RID: 468
	[Serializable]
	public struct SteamNetworkingMessage_t
	{
		// Token: 0x06000B0A RID: 2826 RVA: 0x0000FC26 File Offset: 0x0000DE26
		public void Release()
		{
			NativeMethods.SteamAPI_SteamNetworkingMessage_t_Release(this.m_pfnRelease);
		}

		// Token: 0x04000B79 RID: 2937
		public IntPtr m_pData;

		// Token: 0x04000B7A RID: 2938
		public int m_cbSize;

		// Token: 0x04000B7B RID: 2939
		public HSteamNetConnection m_conn;

		// Token: 0x04000B7C RID: 2940
		public SteamNetworkingIdentity m_identityPeer;

		// Token: 0x04000B7D RID: 2941
		public long m_nConnUserData;

		// Token: 0x04000B7E RID: 2942
		public SteamNetworkingMicroseconds m_usecTimeReceived;

		// Token: 0x04000B7F RID: 2943
		public long m_nMessageNumber;

		// Token: 0x04000B80 RID: 2944
		internal IntPtr m_pfnFreeData;

		// Token: 0x04000B81 RID: 2945
		internal IntPtr m_pfnRelease;

		// Token: 0x04000B82 RID: 2946
		public int m_nChannel;

		// Token: 0x04000B83 RID: 2947
		public int m_nFlags;

		// Token: 0x04000B84 RID: 2948
		public long m_nUserData;
	}
}
