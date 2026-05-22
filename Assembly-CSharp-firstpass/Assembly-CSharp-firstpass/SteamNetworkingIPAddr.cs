using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x020001D3 RID: 467
	[Serializable]
	[StructLayout(0, Pack = 1)]
	public struct SteamNetworkingIPAddr : IEquatable<SteamNetworkingIPAddr>
	{
		// Token: 0x06000AFF RID: 2815 RVA: 0x0000FB68 File Offset: 0x0000DD68
		public void Clear()
		{
			NativeMethods.SteamAPI_SteamNetworkingIPAddr_Clear(ref this);
		}

		// Token: 0x06000B00 RID: 2816 RVA: 0x0000FB70 File Offset: 0x0000DD70
		public bool IsIPv6AllZeros()
		{
			return NativeMethods.SteamAPI_SteamNetworkingIPAddr_IsIPv6AllZeros(ref this);
		}

		// Token: 0x06000B01 RID: 2817 RVA: 0x0000FB78 File Offset: 0x0000DD78
		public void SetIPv6(byte[] ipv6, ushort nPort)
		{
			NativeMethods.SteamAPI_SteamNetworkingIPAddr_SetIPv6(ref this, ipv6, nPort);
		}

		// Token: 0x06000B02 RID: 2818 RVA: 0x0000FB82 File Offset: 0x0000DD82
		public void SetIPv4(uint nIP, ushort nPort)
		{
			NativeMethods.SteamAPI_SteamNetworkingIPAddr_SetIPv4(ref this, nIP, nPort);
		}

		// Token: 0x06000B03 RID: 2819 RVA: 0x0000FB8C File Offset: 0x0000DD8C
		public bool IsIPv4()
		{
			return NativeMethods.SteamAPI_SteamNetworkingIPAddr_IsIPv4(ref this);
		}

		// Token: 0x06000B04 RID: 2820 RVA: 0x0000FB94 File Offset: 0x0000DD94
		public uint GetIPv4()
		{
			return NativeMethods.SteamAPI_SteamNetworkingIPAddr_GetIPv4(ref this);
		}

		// Token: 0x06000B05 RID: 2821 RVA: 0x0000FB9C File Offset: 0x0000DD9C
		public void SetIPv6LocalHost(ushort nPort = 0)
		{
			NativeMethods.SteamAPI_SteamNetworkingIPAddr_SetIPv6LocalHost(ref this, nPort);
		}

		// Token: 0x06000B06 RID: 2822 RVA: 0x0000FBA5 File Offset: 0x0000DDA5
		public bool IsLocalHost()
		{
			return NativeMethods.SteamAPI_SteamNetworkingIPAddr_IsLocalHost(ref this);
		}

		// Token: 0x06000B07 RID: 2823 RVA: 0x0000FBB0 File Offset: 0x0000DDB0
		public void ToString(out string buf, bool bWithPort)
		{
			IntPtr intPtr = Marshal.AllocHGlobal(48);
			NativeMethods.SteamNetworkingIPAddr_ToString(ref this, intPtr, 48U, bWithPort);
			buf = InteropHelp.PtrToStringUTF8(intPtr);
			Marshal.FreeHGlobal(intPtr);
		}

		// Token: 0x06000B08 RID: 2824 RVA: 0x0000FBE0 File Offset: 0x0000DDE0
		public bool ParseString(string pszStr)
		{
			bool flag;
			using (InteropHelp.UTF8StringHandle utf8StringHandle = new InteropHelp.UTF8StringHandle(pszStr))
			{
				flag = NativeMethods.SteamNetworkingIPAddr_ParseString(ref this, utf8StringHandle);
			}
			return flag;
		}

		// Token: 0x06000B09 RID: 2825 RVA: 0x0000FC1C File Offset: 0x0000DE1C
		public bool Equals(SteamNetworkingIPAddr x)
		{
			return NativeMethods.SteamAPI_SteamNetworkingIPAddr_IsEqualTo(ref this, ref x);
		}

		// Token: 0x04000B76 RID: 2934
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 16)]
		public byte[] m_ipv6;

		// Token: 0x04000B77 RID: 2935
		public ushort m_port;

		// Token: 0x04000B78 RID: 2936
		public const int k_cchMaxString = 48;
	}
}
